using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace UnboundReverie.Common.Players.Grazes
{
    public class LucidGraze : ModPlayer
    {
        private readonly HashSet<int> superGrazedProjectiles = [];
        private readonly HashSet<int> superGrazedNPCs = [];

        public int lucidGrazeCount = 0;
        public int currentMilestoneIndex = -1;

        public struct GrazeMilestone
        {
            public int threshold;
            public float dmgMult;
            public float critMult;
            public float speedMult;
            public int defBonus;
            public int nebulaBuffLevel;
        }

        public GrazeMilestone[] milestones;

        public float lucidDamageBonus = 0f;
        public float lucidCritBonus = 0f;
        public float lucidAttackSpeed = 0f;
        public int lucidDefenseBonus = 0;

        bool BoundedGrazeModeActive = ModContent.GetInstance<Configurations.ServerSideSettings>().BoundGrazeMode;

        public override void Initialize()
        {
            milestones = new GrazeMilestone[]
            {
                new GrazeMilestone { threshold = 10,   dmgMult = 0.12f, critMult = 2f, speedMult = 0.05f, defBonus = 4,  nebulaBuffLevel = 1 },
                new GrazeMilestone { threshold = 50,   dmgMult = 0.25f, critMult = 5f,   speedMult = 0.075f, defBonus = 6, nebulaBuffLevel = 2 },
                new GrazeMilestone { threshold = 100,  dmgMult = 0.4f, critMult = 11f, speedMult = 0.1f, defBonus = 9, nebulaBuffLevel = 3 },
                new GrazeMilestone { threshold = 250,  dmgMult = 0.5f, critMult = 16f,   speedMult = 0.125f, defBonus = 13, nebulaBuffLevel = 4 },
                new GrazeMilestone { threshold = 500, dmgMult = 0.7f, critMult = 24f, speedMult = 0.20f, defBonus = 30, nebulaBuffLevel = 5 },
                new GrazeMilestone { threshold = 1000, dmgMult = 0.9f, critMult = 32f,   speedMult = 0.25f, defBonus = 45, nebulaBuffLevel = 6 }, // 5
                new GrazeMilestone { threshold = 2500, dmgMult = 1.1f,  critMult = 40f,   speedMult = 0.30f, defBonus = 65, nebulaBuffLevel = 7 },
                new GrazeMilestone { threshold = 5000, dmgMult = 1.5f, critMult = 60f, speedMult = 0.375f, defBonus = 100, nebulaBuffLevel = 8 },
                new GrazeMilestone { threshold = 7500, dmgMult = 2.0f, critMult = 79f, speedMult = 0.44f, defBonus = 135, nebulaBuffLevel = 9 },
                new GrazeMilestone { threshold = 12000, dmgMult = 3.0f, critMult = 99f, speedMult = 0.51f, defBonus = 180, nebulaBuffLevel = 10 },
                new GrazeMilestone { threshold = 17000, dmgMult = 4.0f, critMult = 129f, speedMult = 0.60f, defBonus = 225, nebulaBuffLevel = 11 }, //10: El roce pasa por el HitBox no reducido (el Sprite del Terrarian). Tier 2: el suavizado no es tan evidente, pero en este punto ronda la cifra 4 de daño
                new GrazeMilestone { threshold = 25000, dmgMult = 4.5f, critMult = 170f, speedMult = 0.75f, defBonus = 280, nebulaBuffLevel = 12 },
                new GrazeMilestone { threshold = 35000, dmgMult = 5.0f, critMult = 230f, speedMult = 0.90f, defBonus = 350, nebulaBuffLevel = 13 },
                new GrazeMilestone { threshold = 50000, dmgMult = 5.5f, critMult = 300f, speedMult = 1.0f, defBonus = 420, nebulaBuffLevel = 14 },
                new GrazeMilestone { threshold = 75000, dmgMult = 6.0f, critMult = 390f, speedMult = 1.2f, defBonus = 500, nebulaBuffLevel = 15 }, //14
                new GrazeMilestone { threshold = 100000, dmgMult = 7.5f, critMult = 500f, speedMult = 1.5f, defBonus = 800, nebulaBuffLevel = 16 }, //15: Algunos Mods de RPG escalan a números de daño muy altos, así que el roce se vuelve una herramienta para potenciar el daño a niveles absurdos. El suavizado es casi imperceptible, pero en este punto ronda la cifra 5 de daño
                new GrazeMilestone { threshold = 150000, dmgMult = 9f, critMult = 600f, speedMult = 1.8f, defBonus = 1200, nebulaBuffLevel = 17 },
                new GrazeMilestone { threshold = 180000, dmgMult = 10.5f, critMult = 700f, speedMult = 2.0f, defBonus = 1700, nebulaBuffLevel = 18 },
                new GrazeMilestone { threshold = 200000, dmgMult = 12.0f, critMult = 800f, speedMult = 2.5f, defBonus = 2300, nebulaBuffLevel = 19 },
                new GrazeMilestone { threshold = 300000, dmgMult = 15.0f, critMult = 900f, speedMult = 3.0f, defBonus = 3000, nebulaBuffLevel = 20 },
                new GrazeMilestone { threshold = 500000, dmgMult = 20.0f, critMult = 1200f, speedMult = 4.0f, defBonus = 5000, nebulaBuffLevel = 21 } //20
            };
        }

        public override void PostUpdate()
        {
            Rectangle spriteBox = Player.getRect();
            Rectangle inflatedHitbox = Player.Hitbox;
            inflatedHitbox.Inflate(8, 8);

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile proj = Main.projectile[i];
                if (!proj.active || !proj.hostile || proj.friendly || proj.damage <= 0) continue;
                if (superGrazedProjectiles.Contains(i)) continue;

                if (inflatedHitbox.Intersects(proj.Hitbox) && !Player.Hitbox.Intersects(proj.Hitbox))
                {
                    RegisterLucidGraze();
                    superGrazedProjectiles.Add(i);

                    if (proj.damage > 99)
                    {
                        lucidGrazeCount++; // Da extra si el daño es del umbral de 3 cifras
                    }

                    if (proj.damage > 999)
                    {
                        lucidGrazeCount += 3; // Da más si el daño es del umbral de 4 cifras
                    }

                    if (proj.damage > 9999)
                    {
                        lucidGrazeCount += 7; // Da mucho más tras el umbral de 5 cifras
                    }
                }
            }
            superGrazedProjectiles.RemoveWhere(id => !Main.projectile[id].active);

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.active || npc.friendly || npc.dontTakeDamage || npc.damage <= 0) continue;
                if (superGrazedNPCs.Contains(i)) continue;

                if (inflatedHitbox.Intersects(npc.Hitbox) && !Player.Hitbox.Intersects(npc.Hitbox))
                {
                    RegisterLucidGraze();
                    superGrazedNPCs.Add(i);

                    if (npc.damage > 99)
                    {
                        lucidGrazeCount++; // Da extra si el daño es del umbral de 3 cifras
                    }

                    if (npc.damage > 999)
                    {
                        lucidGrazeCount += 3; // Da más si el daño es del umbral de 4 cifras
                    }

                    if (npc.damage > 9999)
                    {
                        lucidGrazeCount += 7; // Da mucho más tras el umbral de 5 cifras
                    }
                }
            }
            superGrazedNPCs.RemoveWhere(id => !Main.npc[id].active);

            RecalculateMilestoneBonuses();
        }

        public void RegisterLucidGraze()
        {
            lucidGrazeCount++;
            CombatText.NewText(Player.getRect(), new Color(127, 0, 255), $"Super Graze!");

            /*for (int i = 0; i < 2; i++)
            {
                Vector2 pos = Player.Center + new Vector2(Main.rand.NextFloat(-20, 20), Main.rand.NextFloat(-20, 20));
                Dust.NewDustPerfect(pos, DustID.MartianSaucerSpark, Vector2.Zero, 100, Color.DarkBlue, 1.2f);
            }*/

            // SoundEngine.PlaySound(SoundID.Unlock with { Volume = 0.6f, Pitch = 0.4f }, Player.position);

            CheckMilestone();
        }

        public void CheckMilestone()
        {
            for (int i = milestones.Length - 1; i >= 0; i--)
            {
                if (lucidGrazeCount >= milestones[i].threshold && currentMilestoneIndex < i)
                {
                    ApplyMilestone(i);
                    break;
                }
            }
        }

        /// <summary> <para>
        /// Controla el índice del hito actual. Aplica mejoras si no están desactivadas en Configuración con BoundedGrazeModeActive.
        /// Muestra mensajes de combate y en el chat. También aplica el buff de Nebula correspondiente al hito alcanzado.</para>
        /// </summary>
        /// <param name="index">El índice del hito alcanzado.</param>
        public void ApplyMilestone(int index)
        {
            currentMilestoneIndex = index;
            var m = milestones[index];
            

            if (m.nebulaBuffLevel > 0)
            { Player.AddBuff(BuffID.NebulaUpLife1, 120 * m.nebulaBuffLevel); }

            CombatText.NewText(Player.getRect(), Color.MediumPurple, $"Lucid Graze Milestone {index + 1}!");
            //Main.NewTextMultiline($"Lucid Graze Milestone {index + 1} reached! Damage increased by {m.dmgMult * 100f:0.0}%, Crit Chance increased by {m.critMult:0.0}%, Attack Speed increased by {m.speedMult * 100f:0.0}%, Defense increased by {m.defBonus}.", default, Color.MediumPurple, default);
            Main.NewText("Super Grazes to next milestone! " + m.threshold.ToString(), default);
        }

        /// <summary>
        /// Actualiza las bonificaciones de daño, crítico, velocidad de ataque y defensa según el hito actual. Las mejoras pueden anularse con la opción BoundGrazeMode de ServerSideSettings
        /// </summary>

        public void RecalculateMilestoneBonuses()
        {
            if (BoundedGrazeModeActive || currentMilestoneIndex < 0)
                return;

            var m = milestones[currentMilestoneIndex];

            lucidDamageBonus = m.dmgMult;
            lucidCritBonus = m.critMult;
            lucidDefenseBonus = m.defBonus;
            lucidAttackSpeed = m.speedMult;
        }

        public override void ModifyWeaponCrit(Terraria.Item item, ref float crit)
        {
            if (BoundedGrazeModeActive)
                return;
            crit += lucidCritBonus;
        }

        public override void ModifyWeaponDamage(Terraria.Item item, ref StatModifier damage)
        {
            if (BoundedGrazeModeActive)
                return;
            damage += lucidDamageBonus;
        }

        public override void PostUpdateMiscEffects()
        {
            if (BoundedGrazeModeActive)
                return;
            Player.GetAttackSpeed<GenericDamageClass>() += lucidAttackSpeed;
            Player.GetAttackSpeed<DefaultDamageClass>() += lucidAttackSpeed;
            Player.GetDamage<DefaultDamageClass>() += lucidDamageBonus;
            
        }

        public override void PostUpdateEquips()
        {
            if (BoundedGrazeModeActive)
                return;
            //debug: revisar que las bonificaciones de defensa se aplican correctamente al alcanzar un nuevo hito
            Player.statDefense += lucidDefenseBonus;

        }

        public override void ResetEffects()
        {
            lucidDamageBonus = 0;
            lucidCritBonus = 0;
            lucidAttackSpeed = 0;
            lucidDefenseBonus = 0;

        }
        public override void SaveData(TagCompound tag)
        {
            tag["lucidGrazeCount"] = lucidGrazeCount;
            tag["currentMilestoneIndex"] = currentMilestoneIndex;
        }

        public override void LoadData(TagCompound tag)
        {
            if (tag.ContainsKey("lucidGrazeCount")) { lucidGrazeCount = tag.GetInt("lucidGrazeCount"); }
            if (tag.ContainsKey("currentMilestoneIndex")) { currentMilestoneIndex = tag.GetInt("currentMilestoneIndex"); }
            CheckMilestone();
        }
    }
}
