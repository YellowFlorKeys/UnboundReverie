using Microsoft.Xna.Framework;
using System;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using UnboundReverie.Content.Buffs.FromHealingPotions;

namespace UnboundReverie.Common.Players.Parrys
{
    /// <summary>
    /// Maneja el recurso “Lucid” que se gana con super parries,
    /// permite Osmosis / Overdrive especial, salvaciones, milestones, etc.
    /// </summary>
    public class SuperParryLucid : ModPlayer
    {
        #region Variables

        public int superParryCount = 0;
        public int LucidResource = 0;
        public int MaxLucidResource = DefaultMaxLucidResource;
        public int LucidResourceBonus = 0;

        public int GainPerSuperBase = DefaultGainPerSuperBase;
        public int LucidGainPerSuper => GainPerSuperBase + LucidResourceBonus;

        public float damageBuffLucid = 1f;

        public int BaseOverdriveDuration = 180; // ticks (3s)
        public int OverdriveDurationBonusPerTier = 0;

        public float ReflectLucidBonus = DefaultReflectLucidBonus;

        public int osmosisLucidCount = 0;
        public int overdriveLucidCount = 0;

        private int overdriveTimerLucid = 0;
        private bool hasUsedLucidEffect = false;
        private bool inOverdriveLucid = false;

        private const int LucidOsmosisCostFinal = 250;
        private const int LucidOverdriveCostFinal = 1000;

        public struct LucidMilestone
        {
            public int threshold;
            public int maxResourceBonus;
            public int gainBonus;
            public int overdriveDurBonus;
            public float reflectBonus;
            public int OsmoticForceLucid;
            public int OverdrivenForceLucid;
        }

        public LucidMilestone[] lucidMilestones;
        public int currentLucidMilestone = -1;

        public int OsmoticForceLucid = DefaultOsmoticForceLucid;
        public int OverdrivenForceLucid = DefaultOverdrivenForceLucid;

        private const int DefaultMaxLucidResource = 1000;
        private const int DefaultGainPerSuperBase = 5;
        private const float DefaultReflectLucidBonus = 1f;
        private const int DefaultOsmoticForceLucid = 100;
        private const int DefaultOverdrivenForceLucid = 100;

        private int OverdriveDurationBonusFlat = 0;
        private int currentDefense = 0;
        private float currentDefenseFactor = 0;
        private float damageNegation = 0;
        #endregion

        #region Milestones helpers

        public override void OnEnterWorld()
        {
            base.OnEnterWorld();

            EnsureLucidMilestones();
            RecalculateLucidMilestoneBonuses();

            if (LucidResource > MaxLucidResource)
                LucidResource = MaxLucidResource;

            hasUsedLucidEffect = false;
            inOverdriveLucid = false;

        }

        public void EnsureLucidMilestones()
        {
            if (lucidMilestones != null && lucidMilestones.Length > 0)
                return;
            lucidMilestones = new LucidMilestone[] {
                new LucidMilestone{ threshold=10,   maxResourceBonus=200, gainBonus=5,  overdriveDurBonus=60,  reflectBonus=1f, OsmoticForceLucid=120, OverdrivenForceLucid=120 },
                new LucidMilestone{ threshold=50,   maxResourceBonus=300, gainBonus=10, overdriveDurBonus=120, reflectBonus=2f, OsmoticForceLucid=150, OverdrivenForceLucid=150 },
                new LucidMilestone{ threshold=100,  maxResourceBonus=500, gainBonus=15, overdriveDurBonus=240, reflectBonus=4f, OsmoticForceLucid=200, OverdrivenForceLucid=200 },
                new LucidMilestone{ threshold=250,  maxResourceBonus=700, gainBonus=20, overdriveDurBonus=360, reflectBonus=6.0f, OsmoticForceLucid=250, OverdrivenForceLucid=250 },
                new LucidMilestone{ threshold=500, maxResourceBonus=900, gainBonus=25, overdriveDurBonus=480, reflectBonus=9f, OsmoticForceLucid=300, OverdrivenForceLucid=300 }, // 5
                new LucidMilestone{ threshold=1000, maxResourceBonus=1200, gainBonus=30, overdriveDurBonus=600, reflectBonus=12f, OsmoticForceLucid=400, OverdrivenForceLucid=400 },
                new LucidMilestone{ threshold=2500, maxResourceBonus=2000, gainBonus=35, overdriveDurBonus=720, reflectBonus=15f, OsmoticForceLucid=600, OverdrivenForceLucid=600 },
                new LucidMilestone{ threshold=5000, maxResourceBonus=3000, gainBonus=40, overdriveDurBonus=840, reflectBonus=20f, OsmoticForceLucid=800, OverdrivenForceLucid=800 },
                new LucidMilestone{ threshold=7500, maxResourceBonus=4500, gainBonus=45, overdriveDurBonus=960, reflectBonus=25f, OsmoticForceLucid=1000, OverdrivenForceLucid=1000 },
                new LucidMilestone{ threshold=11250, maxResourceBonus=6000, gainBonus=50, overdriveDurBonus=1080, reflectBonus=30f, OsmoticForceLucid=1200, OverdrivenForceLucid=1200 }, // 10: se toman más en serio estos superroces, tras el Moon Lord en modo Legendario + Calamity
                new LucidMilestone{ threshold=17500, maxResourceBonus=8000, gainBonus=55, overdriveDurBonus=1200, reflectBonus=40f, OsmoticForceLucid=1500, OverdrivenForceLucid=1500 }, // 11-14: aquí ya el jugador debe predecir el tamaño del Hitbox a píxel para aumentar más hitos, o tener una gran cantidad de super parries para llegar a ellos
                new LucidMilestone{ threshold=25000, maxResourceBonus=10000, gainBonus=65, overdriveDurBonus=1320, reflectBonus=50f, OsmoticForceLucid=2000, OverdrivenForceLucid=2000 },
                new LucidMilestone{ threshold=37500, maxResourceBonus=15000, gainBonus=75, overdriveDurBonus=1440, reflectBonus=60f, OsmoticForceLucid=2500, OverdrivenForceLucid=2500 },
                new LucidMilestone{ threshold=50000, maxResourceBonus=20000, gainBonus=85, overdriveDurBonus=1560, reflectBonus=75f, OsmoticForceLucid=3000, OverdrivenForceLucid=3000 },
                new LucidMilestone{ threshold=75000, maxResourceBonus=30000, gainBonus=95, overdriveDurBonus=1680, reflectBonus=90f, OsmoticForceLucid=4000, OverdrivenForceLucid=4000 }, // 15: se suaviza un poco la curva de milestones. La mecánica empieza a ser una herramienta çomún ante instakills o jefes con ataques muy fuertes, pero se sigue premiando el dominio total de la mecánica para llegar a los hitos más altos
                new LucidMilestone{ threshold=112500, maxResourceBonus=40000, gainBonus=110, overdriveDurBonus=1800, reflectBonus=110f, OsmoticForceLucid=5000, OverdrivenForceLucid=5000 },
                new LucidMilestone{ threshold=120000, maxResourceBonus=50000, gainBonus=125, overdriveDurBonus=1920, reflectBonus=130f, OsmoticForceLucid=6000, OverdrivenForceLucid=6000 },
                new LucidMilestone{ threshold=130000, maxResourceBonus=70000, gainBonus=140, overdriveDurBonus=2040, reflectBonus=160f, OsmoticForceLucid=8000, OverdrivenForceLucid=8000 },
                new LucidMilestone{ threshold=150000, maxResourceBonus=90000, gainBonus=155, overdriveDurBonus=2160, reflectBonus=200f, OsmoticForceLucid=10000, OverdrivenForceLucid=10000 },
                new LucidMilestone{ threshold=200000, maxResourceBonus=120000, gainBonus=170, overdriveDurBonus=2280, reflectBonus=250f, OsmoticForceLucid=12000, OverdrivenForceLucid=12000 } // 20
            };
        }

        #endregion

        #region Registro de super parries

        /// <summary>
        /// Llamar desde la lógica de super parry, pasando el daño que se hubiera recibido si no parry.
        /// </summary>
        /// <param name="preventedDamage">Daño en bruto prevenido por hacer super parry.</param>
        public void RegisterSuperParry(int preventedDamage)
        {
            EnsureLucidMilestones();
            superParryCount++;
            int gain = LucidGainPerSuper;
            LucidResource = Math.Min(LucidResource + gain, MaxLucidResource);
            // CombatText.NewText(Player.getRect(), Color.Gold, $"+{gain} Lucid Charge");

            // Calcular el daño neto después de defensa y reducción de daño para determinar si se activa salvación
            float effectiveDefense = currentDefense * currentDefenseFactor;
            int finalDamage = (int)((preventedDamage - effectiveDefense) * damageNegation);
            if (finalDamage >= Player.statLife)
            {
                osmosisLucidCount++;

                int bonusRes = (int)(MaxLucidResource * 0.5f);
                LucidResource = Math.Min(MaxLucidResource, LucidResource + bonusRes);
                CombatText.NewText(Player.getRect(), Color.HotPink, $" +{bonusRes}");


                Player.AddBuff(ModContent.BuffType<MellowAuraBuff>(), 120);

                ForceActivateLucidOverdriveBySalvation(finalDamage);
                return;
            }

            CheckLucidMilestone();
        }

        #endregion

        #region Activaciones / PostUpdate

        public override void PostUpdate()
        {

            // Gestionar temporizador de overdrive
            if (inOverdriveLucid)
            {
                overdriveTimerLucid--;
                if (overdriveTimerLucid <= 0)
                {
                    inOverdriveLucid = false;
                    damageBuffLucid = 1f;
                    hasUsedLucidEffect = false;

                    Main.NewText("Lucid Overdrive ended", Color.YellowGreen);
                }
            }

            // Osmosis si vida baja y hay recurso suficiente
            if (!hasUsedLucidEffect && LucidResource >= LucidOsmosisCostFinal && Player.statLife <= Player.statLifeMax2 / 2)
            {
                ActivateLucidOsmosis();
            }
            // Overdrive si no estamos ya en overdrive y no usamos efecto recientemente
            else if (!inOverdriveLucid && !hasUsedLucidEffect && LucidResource >= LucidOverdriveCostFinal)
            {
                ActivateLucidOverdrive();
            }

            // reset del flag si bajó el recurso por debajo del coste de overdrive
            if (hasUsedLucidEffect && LucidResource < LucidOverdriveCostFinal)
            {
                hasUsedLucidEffect = false;
                inOverdriveLucid = false;
            }

            if (hasUsedLucidEffect && LucidResource < LucidOsmosisCostFinal)
            {
                hasUsedLucidEffect = false;
            }

            currentDefense = Player.statDefense;
            currentDefenseFactor = Player.DefenseEffectiveness.Value;
            damageNegation = Player.endurance;
        }

        public void CheckLucidMilestone()
        {
            EnsureLucidMilestones();
            int idx = Array.FindLastIndex(lucidMilestones, m => superParryCount >= m.threshold);
            if (idx > currentLucidMilestone)
            {
                ApplyLucidMilestone(idx);
            }
        }

        private void ApplyLucidMilestone(int idx)
        {
            EnsureLucidMilestones();
            if (idx < 0 || idx >= lucidMilestones.Length) return;

            currentLucidMilestone = idx;
            // Acumulativo: reconstruir todo los valores base + bonuses
            RecalculateLucidMilestoneBonuses();

            CombatText.NewText(Player.getRect(), Color.Goldenrod, $"Lucid Parry Milestone {idx + 1}!");
            Main.NewText($"Lucid Parry Milestone {idx + 1} reached!", Color.Goldenrod);
        }

        private void RecalculateLucidMilestoneBonuses()
        {
            EnsureLucidMilestones();

            // Reset a valores predeterminados
            MaxLucidResource = DefaultMaxLucidResource;
            GainPerSuperBase = DefaultGainPerSuperBase;
            OverdriveDurationBonusFlat = 0;
            ReflectLucidBonus = DefaultReflectLucidBonus;
            OsmoticForceLucid = DefaultOsmoticForceLucid;
            OverdrivenForceLucid = DefaultOverdrivenForceLucid;

            for (int i = 0; i <= currentLucidMilestone && i < lucidMilestones.Length; i++)
            {
                var m = lucidMilestones[i];
                // En este diseño, los milestones reemplazan ciertos valores
                MaxLucidResource = m.maxResourceBonus;
                LucidResourceBonus = m.gainBonus;
                OverdriveDurationBonusFlat = m.overdriveDurBonus;
                ReflectLucidBonus *= 1f + m.reflectBonus;
                OsmoticForceLucid = m.OsmoticForceLucid;
                OverdrivenForceLucid = m.OverdrivenForceLucid;
            }

            // Clampear recurso
            if (LucidResource > MaxLucidResource)
                LucidResource = MaxLucidResource;
        }

        private void ActivateLucidOverdrive()
        {
            // Consumir recurso
            LucidResource -= LucidOverdriveCostFinal;
            if (LucidResource < 0) LucidResource = 0;

            inOverdriveLucid = true;
            overdriveLucidCount++;

            float baseMulti = OverdrivenForceLucid / 100f;
            int tierMul = currentLucidMilestone + 1;
            float durationPerSuperCount = OverdriveDurationBonusPerTier * (superParryCount / 100);

            overdriveTimerLucid = BaseOverdriveDuration + (int)durationPerSuperCount + OverdriveDurationBonusFlat;

            // multiplicador de daño basado en recurso y ReflectLucidBonus si deseas usarlo
            damageBuffLucid = 1f * baseMulti; //El milestone ya aplica su bonus por tier


            CombatText.NewText(Player.getRect(), Color.Yellow, $"Lucid Overdrive T{tierMul}");
            Main.NewText($"Lucid Overdrive! Damage increased by {damageBuffLucid * 10f:0.00}% for {overdriveTimerLucid / 60f:0.00} seconds.", Color.Yellow);

            hasUsedLucidEffect = true;
        }

        private void ActivateLucidOsmosis()
        {
            hasUsedLucidEffect = true;

            LucidResource -= LucidOsmosisCostFinal;
            if (LucidResource < 0) LucidResource = 0;

            CombatText.NewText(Player.getRect(), Color.Cyan, "Lucid Osmosis!");
            Player.AddBuff(BuffID.Regeneration, 96000);
            Player.AddBuff(BuffID.RapidHealing, 96000);

            var modPlayer = Player.GetModPlayer<ReveriePlayer>();
            int healLife2 = (int)(0.5f * Player.statLifeMax2 * OsmoticForceLucid / 100f * (1f + LucidResource / (float)MaxLucidResource * 0.5f));
            int healMana2 = (int)(0.8f * Player.statManaMax2 * OsmoticForceLucid / 100f);
            long healReverie2 = (long)(0.6f * (modPlayer?.MaxReverie2 ?? 0) * OsmoticForceLucid / 100f);

            Player.immune = true;
            Player.immuneTime += 30 + 1*(OsmoticForceLucid / 100);

            if (healLife2 > 0)
            {
                Player.statLife += healLife2;
                if (Player.statLife > Player.statLifeMax2) Player.statLife = Player.statLifeMax2;
                Player.HealEffect(healLife2, true);
            }

            if (healMana2 > 0)
            {
                Player.statMana += healMana2;
                if (Player.statMana > Player.statManaMax2) Player.statMana = Player.statManaMax2;
                CombatText.NewText(Player.getRect(), Color.LightBlue, $"+{healMana2} Mana");
            }

            if (modPlayer != null && healReverie2 > 0)
            {
                modPlayer.HealReverie((int)healReverie2);
                CombatText.NewText(Player.getRect(), Color.LightPink, $"+{healReverie2} Reverie");
            }

            // Main.NewText($"Lucid Osmosis: +{healLife2} Life, +{healMana2} Mana, +{healReverie2} Reverie", Color.LightPink); Debug: not for players to see; causes a little of bloating
        }

        #endregion

        #region Método Salvación

        /// <summary> <para>
        /// Este método se llama cuando el jugador hace un super parry que previene una muerte (daño prevenido >= vida actual). 
        /// En caso de Instakill, int es igual a .StatMaxLife2, por lo que se activa en ese caso también
        /// </para></summary>
        /// <param name="preventedDamage">El daño recibido durante el Parry</param>

        private void ForceActivateLucidOverdriveBySalvation(int preventedDamage)
        {
            inOverdriveLucid = true;
            overdriveLucidCount++;

            int bonusSalvation = 60; // ticks extra (+1s) por salvación

            int tierMul = Math.Max(1, currentLucidMilestone + 1);
            
            float preventedScale = preventedDamage / (float)Math.Max(1, Player.statLifeMax2);

            overdriveTimerLucid = BaseOverdriveDuration + OverdriveDurationBonusPerTier * (superParryCount / 100) + OverdriveDurationBonusFlat + bonusSalvation + (int)preventedScale + tierMul;

            float baseMulti = OverdrivenForceLucid / 100f;

            damageBuffLucid = 1f * baseMulti;


            
           Main.NewText($"Extend! Damage buff: +{damageBuffLucid*10:0.00}% for {overdriveTimerLucid / 60f:0.00}s", Color.DarkGray);
            ActivateLucidOsmosis();
            hasUsedLucidEffect = true;
        }
       public override void ModifyWeaponDamage(Terraria.Item item, ref StatModifier damage)
        {
            if (!inOverdriveLucid)
                return;

            damage += damageBuffLucid/10f;
 
        }
        #endregion

        #region Reset, guardado y carga

        public override void ResetEffects()
        {
            // Si no estás en overdrive, reset del buff de daño
            if (!inOverdriveLucid)
            {
                damageBuffLucid = 1f;
                hasUsedLucidEffect = false;
            }
            // Reiniciamos los bonos planos si hay alguno
            LucidResourceBonus = 0;
            OverdriveDurationBonusPerTier = 0;
        }

        public override void SaveData(TagCompound tag)
        {
            tag["superParryCount"] = superParryCount;
            tag["LucidResource"] = LucidResource;
            tag["MaxLucidResource"] = MaxLucidResource;
            tag["currentLucidMilestone"] = currentLucidMilestone;
            tag["damageBuffLucid"] = damageBuffLucid;
            tag["osmosisLucidCount"] = osmosisLucidCount;
            tag["overdriveLucidCount"] = overdriveLucidCount;
            tag["inOverdriveLucid"] = inOverdriveLucid;
            tag["overdriveTimerLucid"] = overdriveTimerLucid;
        }

        public override void LoadData(TagCompound tag)
        {
            EnsureLucidMilestones();

            superParryCount = tag.ContainsKey("superParryCount") ? tag.GetInt("superParryCount") : 0;
            currentLucidMilestone = tag.ContainsKey("currentLucidMilestone") ? tag.GetInt("currentLucidMilestone") : -1;
            osmosisLucidCount = tag.ContainsKey("osmosisLucidCount") ? tag.GetInt("osmosisLucidCount") : 0;
            overdriveLucidCount = tag.ContainsKey("overdriveLucidCount") ? tag.GetInt("overdriveLucidCount") : 0;
            damageBuffLucid = tag.ContainsKey("damageBuffLucid") ? tag.GetFloat("damageBuffLucid") : 1f;
            inOverdriveLucid = tag.ContainsKey("inOverdriveLucid") && tag.GetBool("inOverdriveLucid");
            overdriveTimerLucid = tag.ContainsKey("overdriveTimerLucid") ? tag.GetInt("overdriveTimerLucid") : 0;

            OverdriveDurationBonusFlat = 0;

            if (tag.ContainsKey("LucidResource"))
                LucidResource = Math.Min(tag.GetInt("LucidResource"), MaxLucidResource);
            else
                LucidResource = 0;

            // Aplicar milestones
            CheckLucidMilestone();
        }

        public void OnRespawn(Player player)
        {
            // Opcional: reset parcial al morir
            // Por ejemplo, perder recurso o resetear overdrive
            LucidResource = 0;
            inOverdriveLucid = false;
            damageBuffLucid = 1f;
            hasUsedLucidEffect = false;
        }

        public void NetSend(BinaryWriter writer)
        {
            writer.Write(superParryCount);
            writer.Write(LucidResource);
            writer.Write(MaxLucidResource);
            writer.Write(currentLucidMilestone);
            writer.Write(damageBuffLucid);
            writer.Write(osmosisLucidCount);
            writer.Write(overdriveLucidCount);
            writer.Write(inOverdriveLucid);
            writer.Write(overdriveTimerLucid);
        }

        public void NetReceive(BinaryReader reader)
        {
            EnsureLucidMilestones();
            superParryCount = reader.ReadInt32();
            currentLucidMilestone = reader.ReadInt32();
            osmosisLucidCount = reader.ReadInt32();
            overdriveLucidCount = reader.ReadInt32();
            damageBuffLucid = reader.ReadSingle();
            inOverdriveLucid = reader.ReadBoolean();
            overdriveTimerLucid = reader.ReadInt32();
            OverdriveDurationBonusFlat = 0;
            LucidResource = Math.Min(reader.ReadInt32(), MaxLucidResource);
            // Aplicar milestones
            CheckLucidMilestone();
        }
        #endregion
    }
}
