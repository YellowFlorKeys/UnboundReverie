using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace UnboundReverie.Common.Players.Grazes
{
    public class GrazingPlayer : ModPlayer
    {
        private readonly HashSet<int> grazedProjectiles = new();
        private readonly HashSet<int> grazedNPCs = new();

        private const int BaseGrazeRadius = 49;
        public float grazeRadius = BaseGrazeRadius;
        public float grazeRadiusBonus = 0;
        public float GrazeRadiusFinal => grazeRadius + grazeRadiusBonus;

        public int grazeCount = 0;
        public int grazeTrueCount = 0;
        private int aliveTicks = 0;

        public float grazeDamageBonus = 0f;
        public float grazeCritBonus = 0f;
        public int grazeDefenseBonus = 0;
        public float grazeSpeedBonus = 0f;
        public GrazeMilestone[] milestones;
        public int currentMilestoneIndex = -1;

        bool BoundedGrazeModeActive = ModContent.GetInstance<Configurations.ServerSideSettings>().BoundGrazeMode;
        public override void Initialize()
        {
            grazeCount = grazeTrueCount = aliveTicks = 0;
            currentMilestoneIndex = -1;

            milestones = new[]
            {
        new GrazeMilestone{ threshold = 100,  dmgBonus = 0.05f, critBonus = 5f, speedBonus = 0.01f, defenseBonus = 4 },
        new GrazeMilestone{ threshold = 250,  dmgBonus = 0.10f, critBonus = 10f,   speedBonus = 0.02f, defenseBonus = 9 },
        new GrazeMilestone{ threshold = 1000, dmgBonus = 0.20f, critBonus = 15f, speedBonus = 0.04f, defenseBonus = 18 },
        new GrazeMilestone{ threshold = 2500, dmgBonus = 0.30f, critBonus = 20f,   speedBonus = 0.06f, defenseBonus = 27 },
        new GrazeMilestone{ threshold = 5000, dmgBonus = 0.45f, critBonus = 30f,   speedBonus = 0.08f, defenseBonus = 40 }, //5
        new GrazeMilestone{ threshold = 10000, dmgBonus = 0.60f, critBonus = 40f, speedBonus = 0.10f, defenseBonus = 53 },
        new GrazeMilestone{ threshold = 17500, dmgBonus = 0.75f, critBonus = 50f, speedBonus = 0.12f, defenseBonus = 67 },
        new GrazeMilestone{ threshold = 22500, dmgBonus = 1f, critBonus = 60f, speedBonus = 0.15f, defenseBonus = 80 },
        new GrazeMilestone{ threshold = 32500, dmgBonus = 1.4f, critBonus = 70f, speedBonus = 0.18f, defenseBonus = 93 },
        new GrazeMilestone{ threshold = 45000, dmgBonus = 1.8f, critBonus = 80f, speedBonus = 0.21f, defenseBonus = 108 }, //10
        new GrazeMilestone{ threshold = 60000, dmgBonus = 2.55f, critBonus = 90f, speedBonus = 0.3f, defenseBonus = 135 }, 
        new GrazeMilestone{ threshold = 80000, dmgBonus = 3.3f, critBonus = 100f, speedBonus = 0.4f, defenseBonus = 160 }, // Testing: el jugador suele llegar hasta aquí en el modo Legendario + Calamity, sin grinding. Hitos superiores a este deberían ser para jugadores que se enfoquen mucho en el graze, o que estén en dificultades superiores a Legendario, como el complemento de Satanist mod para Fargo's Soul Mod que añade algo de dificultad aumentada algo artificial, solo para jugadores que busquen un desafío extremo.
        new GrazeMilestone{ threshold = 100000, dmgBonus = 3.7f, critBonus = 120f, speedBonus = 0.5f, defenseBonus = 200 }, // 13, reducir cantidad de hitos, hay limites prácticos al número de hitos que un jugador puede alcanzar, y el beneficio de cada hito debería ser significativo para justificar su existencia. Además, el último hito a 650k es extremadamente difícil de alcanzar, incluso para jugadores dedicados, por lo que reducir la cantidad de hitos hace que cada uno sea más valioso y alcanzable.
        new GrazeMilestone{ threshold = 110000, dmgBonus = 4.1f, critBonus = 150f, speedBonus = 0.7f, defenseBonus = 250 },
        new GrazeMilestone{ threshold = 120000, dmgBonus = 4.5f, critBonus = 200f, speedBonus = 0.9f, defenseBonus = 320 }, // 15: a partir de aquí, los hitos requieren un esfuerzo significativo para ser alcanzados, por lo que los beneficios aumentan de manera más pronunciada para recompensar ese esfuerzo.
        new GrazeMilestone{ threshold = 145000, dmgBonus = 5f, critBonus = 250f, speedBonus = 1.1f, defenseBonus = 400 },
        new GrazeMilestone{ threshold = 170000, dmgBonus = 6f, critBonus = 300f, speedBonus = 1.4f, defenseBonus = 490 },
        new GrazeMilestone{ threshold = 190000, dmgBonus = 7.5f, critBonus = 400f, speedBonus = 1.7f, defenseBonus = 600  },
        new GrazeMilestone{ threshold = 200000, dmgBonus = 8.7f, critBonus = 500f, speedBonus = 2.0f, defenseBonus = 800 },
        new GrazeMilestone{ threshold = 250000, dmgBonus = 10f, critBonus = 600f, speedBonus = 2.5f, defenseBonus = 1000 } // 20: límite práctico para el graze, alcanzar 250k grazes es un logro enorme que requeriría un enfoque casi exclusivo en el graze durante toda la partida, por lo que los beneficios de este hito son extremadamente altos para recompensar ese nivel de dedicación y habilidad.

            };
        }

        public override void PostUpdate()
        {
            if (!Player.active || Player.dead) return;
            aliveTicks++;

            if (aliveTicks < 30) return; // espera 30 ticks (~0.5 s)

            float r2 = GrazeRadiusFinal * GrazeRadiusFinal;
            Vector2 center = Player.Center;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {

                Projectile p = Main.projectile[i];
                if (p?.active == true && p.hostile && !p.friendly && p.damage > 0 && !grazedProjectiles.Contains(i))
                {
                    if (SquaredDist(center, p.Hitbox) <= r2)
                    {
                        TryRegisterGraze();
                        grazedProjectiles.Add(i);

                        if (p.damage > 99)
                        {
                            grazeCount++; // Da extra si el daño es del umbral de 3 cifras
                        }

                        if (p.damage > 999)
                        {
                            grazeCount += 3; // Da más si el daño es del umbral de 4 cifras
                        }

                        if (p.damage > 9999)
                        {
                            grazeCount += 7; // Da mucho más tras el umbral de 5 cifras
                        }
                    }
                }
            }
            grazedProjectiles.RemoveWhere(id => id < 0 || id >= Main.maxProjectiles || !Main.projectile[id]?.active == true);

            for (int i = 0; i < Main.maxNPCs; i++)
            {

                NPC n = Main.npc[i];
                if (n?.active == true && !n.friendly && !n.dontTakeDamage && n.damage > 0 && !grazedNPCs.Contains(i))
                {
                    if (SquaredDist(center, n.Hitbox) <= r2)
                    {
                        TryRegisterGraze();
                        grazedNPCs.Add(i);

                        if (n.damage > 99)
                        {
                            grazeCount++; // Da extra si el daño es del umbral de 3 cifras
                        }

                        if (n.damage > 999)
                        {
                            grazeCount += 3; // Da más si el daño es del umbral de 4 cifras
                        }

                        if (n.damage > 9999)
                        {
                            grazeCount += 7; // Da mucho más tras el umbral de 5 cifras
                        }
                    }
                }
            }
            grazedNPCs.RemoveWhere(id => id < 0 || id >= Main.maxNPCs || !Main.npc[id]?.active == true);

            RecalculateMilestoneBonuses();
        }
        public struct GrazeMilestone
        {
            public int threshold;
            public float dmgBonus;
            public float critBonus;
            public int defenseBonus;
            public float speedBonus;
        }

        public void TryRegisterGraze()
        {
            grazeCount++;
            grazeTrueCount++;
            CheckMilestone();

            CombatText.NewText(Player.getRect(), Color.Pink, "Graze!");
        }

        public void CheckMilestone()
        {
            for (int i = milestones.Length - 1; i > currentMilestoneIndex; i--)
            {
                if (grazeTrueCount >= milestones[i].threshold)
                {
                    ApplyMilestone(i);
                    break;
                }
            }
        }

        /// <summary>
        /// Controla el índice del sistema de hitos de graze.
        /// Muestra un mensaje cada vez que se alcanza un nuevo hito y los necesarios para el siguiente 
        /// </summary>
        /// <param name="idx"></param>
        public void ApplyMilestone(int idx)
        {
            currentMilestoneIndex = idx;
            var m = milestones[idx];
            CombatText.NewText(Player.getRect(), Color.MediumPurple, $"Graze Milestone {idx + 1}!");
            Main.NewText($"Graze Milestone {idx + 1}! Grazes for next threshold " + m.threshold.ToString(), default);
        }

        public void RecalculateMilestoneBonuses()
        {
            if (BoundedGrazeModeActive || currentMilestoneIndex < 0)
                return;

            var m = milestones[currentMilestoneIndex];

            grazeDamageBonus = m.dmgBonus;
            grazeCritBonus = m.critBonus;
            grazeDefenseBonus = m.defenseBonus;
            grazeSpeedBonus = m.speedBonus;
        }

        public override void ModifyWeaponCrit(Terraria.Item item, ref float crit)
        {
            if (BoundedGrazeModeActive)
                return;
            crit += grazeCritBonus;
        }

        public override void ModifyWeaponDamage(Terraria.Item item, ref StatModifier damage)
        {
            if (BoundedGrazeModeActive)
                return;
            damage += grazeDamageBonus;
        }

        public override void PostUpdateMiscEffects()
        { 
            if (BoundedGrazeModeActive)
                return;

            Player.GetAttackSpeed<GenericDamageClass>() += grazeSpeedBonus;
            Player.GetAttackSpeed<DefaultDamageClass>() += grazeSpeedBonus;
            Player.GetDamage<DefaultDamageClass>() += grazeDamageBonus; // Asegura que el bono de daño se aplique a todas las clases de daño predeterminadas, incluso las que no suelen estar afectadas por ModifyWeaponDamage
        }

        public override void UpdateEquips()
        {
            if (BoundedGrazeModeActive)
                return;
            //debug: revisar que las bonificaciones de defensa se aplican correctamente al alcanzar un nuevo hito
            Player.statDefense += grazeDefenseBonus;
        }


        public static float SquaredDist(Vector2 p, Rectangle rect)
        {
            float dx = Math.Max(rect.Left, Math.Min(p.X, rect.Right)) - p.X;
            float dy = Math.Max(rect.Top, Math.Min(p.Y, rect.Bottom)) - p.Y;
            return dx * dx + dy * dy;
        }
        public override void ResetEffects()
        {
            grazeRadiusBonus = 0;
            // GrazeRadiusFinal es una propiedad de solo lectura, no se puede asignar.
            // La línea siguiente es innecesaria y debe eliminarse:
            // GrazeRadiusFinal = grazeRadius + grazeRadiusBonus;
            grazeDamageBonus = 0f;
            grazeCritBonus = 0f;
            grazeDefenseBonus = 0;
            grazeSpeedBonus = 0f;
        }

        public override void SaveData(TagCompound tag)
        {
            if (grazeTrueCount > 0) { tag["grazeTrueCount"] = grazeTrueCount; }
            if (currentMilestoneIndex >= 0) { tag["currentMilestone"] = currentMilestoneIndex; }
        }

        public override void LoadData(TagCompound tag)
        {
            if (tag.ContainsKey("grazeTrueCount")) grazeTrueCount = tag.GetInt("grazeTrueCount");
            if (tag.ContainsKey("currentMilestone")) currentMilestoneIndex = tag.GetInt("currentMilestone");
            CheckMilestone();
        }


    }
}
