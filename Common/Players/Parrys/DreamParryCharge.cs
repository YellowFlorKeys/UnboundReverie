using Microsoft.Xna.Framework;
using System;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace UnboundReverie.Common.Players.Parrys
{
    // Clase que maneja recursos, milestones, overdrive / osmosis, bonuses
    public class DreamParryCharge : ModPlayer
    {
        public int ParryResource = 0;
        public int MaxParryResource = 200;
        public int ParryResourceBonus = 0;

        public int DreamOsmosisCostBase = 100;
        public int DreamOsmosisDiscount = 0;

        public int DreamOverdriveCostBase = 200;
        public int DreamOverdriveDiscount = 0;

        public float damageBuff = 1f;

        public int ResourceGainOnParryBase = 10;

        public int ResourceGainOnParryBonus = 0;
        public int ResourceGainOnParry => ResourceGainOnParryBase + ResourceGainOnParryBonus;

        public int OsmoticForce = 100;
        public int OverdrivenForce = 100;
        public int DreamOsmoticForce = 100;
        public int DreamOverdrivenForce = 100;

        public int parryCount = 0;
        public int osmosisCount = 0;
        public int overdriveCount = 0;

        public int BaseOverdriveDuration = 180;  // ticks
        public int OverdriveDurationBonus = 0;
        public int OverdriveDurationBonusPerTier = 5;  // ticks por cada cierta cantidad de parries

        private int overdriveTimer = 0;
        private bool hasUsedEffectThisParry = false;
        private bool inOverdrive = false;

        // milestones
        public struct ParryMilestone
        {
            public int threshold;
            public int maxResourceBonus;
            public int gainBonus;
            public int overdriveDurBonus;
            public float reflectBonus;
            public int DreamOsmoticForce;
            public int DreamOverdrivenForce;
        }
        public ParryMilestone[] parryMilestones;
        public int currentParryMilestone = -1;

        private const int DefaultMaxParryResource = 200;
        private const int DefaultResourceGainOnParryBase = 10;
        private const int DefaultOverdriveDurationBonus = 0;
        private const float DefaultReflectDamageBonusMultiplier = 1f;
        private const int DefaultOsmoticForce = 100;
        private const int DefaultOverdrivenForce = 100;

        public override void OnEnterWorld()
        {
            base.OnEnterWorld();
            EnsureParryMilestones();
            RecalculateMilestoneBonuses();
            if (ParryResource > MaxParryResource)
                ParryResource = MaxParryResource;
        }

        public void EnsureParryMilestones()
        {
            if (parryMilestones != null && parryMilestones.Length > 0) return;
            parryMilestones = new ParryMilestone[] {
                new ParryMilestone{ threshold=50,  maxResourceBonus=50, gainBonus=5,  overdriveDurBonus=30,  reflectBonus=0.50f, DreamOsmoticForce=150, DreamOverdrivenForce=150 },
                new ParryMilestone{ threshold=100, maxResourceBonus=100, gainBonus=10,  overdriveDurBonus=60,  reflectBonus=1.00f, DreamOsmoticForce=200, DreamOverdrivenForce = 200 },
                new ParryMilestone{ threshold=250, maxResourceBonus=150, gainBonus=15, overdriveDurBonus=120, reflectBonus=1.50f, DreamOsmoticForce= 300, DreamOverdrivenForce =300 },
                new ParryMilestone{ threshold=500, maxResourceBonus=200, gainBonus=20, overdriveDurBonus=180, reflectBonus=2.50f, DreamOsmoticForce=400, DreamOverdrivenForce = 400 },
                new ParryMilestone{ threshold=1000, maxResourceBonus=250, gainBonus=25, overdriveDurBonus=240, reflectBonus=3.50f, DreamOsmoticForce=500, DreamOverdrivenForce = 500 }, // 5
                new ParryMilestone{ threshold=1600, maxResourceBonus=500, gainBonus=30, overdriveDurBonus=300, reflectBonus=4.50f, DreamOsmoticForce=600, DreamOverdrivenForce = 600 },
                new ParryMilestone{ threshold=2500, maxResourceBonus=1000, gainBonus=35, overdriveDurBonus=360, reflectBonus=6.00f, DreamOsmoticForce=800, DreamOverdrivenForce = 800 },
                new ParryMilestone{ threshold=4000, maxResourceBonus=2000, gainBonus=40, overdriveDurBonus=420, reflectBonus=8.00f, DreamOsmoticForce=1000, DreamOverdrivenForce = 1000 },
                new ParryMilestone{ threshold=6000, maxResourceBonus=3000, gainBonus=45, overdriveDurBonus=450, reflectBonus=8.75f, DreamOsmoticForce=1100, DreamOverdrivenForce = 1100 },
                new ParryMilestone{ threshold=8000, maxResourceBonus=5000, gainBonus=55, overdriveDurBonus=480, reflectBonus=10.0f, DreamOsmoticForce=1200, DreamOverdrivenForce = 1200 }, //10
                new ParryMilestone{ threshold=11000, maxResourceBonus=7500, gainBonus=65, overdriveDurBonus=510, reflectBonus=12.5f, DreamOsmoticForce=1400, DreamOverdrivenForce = 1400 },
                new ParryMilestone{ threshold=16000, maxResourceBonus=10000, gainBonus=75, overdriveDurBonus=540, reflectBonus=15.0f, DreamOsmoticForce=1600, DreamOverdrivenForce = 1600 },
                new ParryMilestone{ threshold=22500, maxResourceBonus=15000, gainBonus=90, overdriveDurBonus=600, reflectBonus=18.0f, DreamOsmoticForce=1900, DreamOverdrivenForce = 1900 },
                new ParryMilestone{ threshold=35000, maxResourceBonus=20000, gainBonus=105, overdriveDurBonus=660, reflectBonus=22.0f, DreamOsmoticForce=2200, DreamOverdrivenForce = 2200 },
                new ParryMilestone{ threshold=55000, maxResourceBonus=30000, gainBonus=120, overdriveDurBonus=720, reflectBonus=25.0f, DreamOsmoticForce=2500, DreamOverdrivenForce = 2500 }, //15
                new ParryMilestone{ threshold=80000, maxResourceBonus=40000, gainBonus=135, overdriveDurBonus=780, reflectBonus=30.0f, DreamOsmoticForce=3000, DreamOverdrivenForce = 3000 },
                new ParryMilestone{ threshold=125000, maxResourceBonus=50000, gainBonus=150, overdriveDurBonus=840, reflectBonus=35.0f, DreamOsmoticForce=3500, DreamOverdrivenForce = 3500 },
                new ParryMilestone{ threshold=175000, maxResourceBonus=75000, gainBonus=170, overdriveDurBonus=900, reflectBonus=40.0f, DreamOsmoticForce=4000, DreamOverdrivenForce = 4000 },
                new ParryMilestone{ threshold=300000, maxResourceBonus=100000, gainBonus=190, overdriveDurBonus=960, reflectBonus=50.0f, DreamOsmoticForce=5000, DreamOverdrivenForce = 5000 },
                new ParryMilestone{ threshold=400000, maxResourceBonus=150000, gainBonus=210, overdriveDurBonus=1020, reflectBonus=60.0f, DreamOsmoticForce=6000, DreamOverdrivenForce = 6000 } //20
            };
        }

        public int GetReflectDamageBonus()
        {
            // Este valor se suma al statDefense en el DreamParry
            return (int)((ReflectMultiplierFromMilestone()));
        }

        private float ReflectMultiplierFromMilestone()
        {
            EnsureParryMilestones();
            if (currentParryMilestone < 0)
                return DefaultReflectDamageBonusMultiplier;
            // Ejemplo: toma reflectBonus de milestone actual
            return DefaultReflectDamageBonusMultiplier + parryMilestones[currentParryMilestone].reflectBonus;
        }

        public void OnEnterParry()
        {
            hasUsedEffectThisParry = false;
        }

        public void OnParrySuccess()
        {
            if (!hasUsedEffectThisParry)
            {
                // aumentar recurso
                GainParryResource();
                hasUsedEffectThisParry = true;
            }
        }

        public void GainParryResource()
        {
            EnsureParryMilestones();
            ParryResource = Math.Min(ParryResource + ResourceGainOnParry, MaxParryResource);
           // CombatText.NewText(Player.getRect(), Color.Purple, $"+{ResourceGainOnParry} Charge");
        }

        public override void PostUpdate()
        {
            EnsureParryMilestones();

            // Activar Osmosis / Overdrive solo si parry activo
            if (Player.GetModPlayer<DreamParry>().parryActive && !hasUsedEffectThisParry)
            {
                // Osmosis si vida <= mitad
                if (ParryResource >= (DreamOsmosisCostBase - DreamOsmosisDiscount) && Player.statLife <= Player.statLifeMax2 / 2)
                {
                    osmosisCount++;
                    ActivateOsmosis();
                }
                else if (ParryResource >= (DreamOverdriveCostBase - DreamOverdriveDiscount) && Player.statLife >= Player.statLifeMax2 / 2)
                {
                    overdriveCount++;
                    ActivateOverdrive();
                }
            }

            // Mantener Overdrive
            if (inOverdrive)
            {

                overdriveTimer--;
                if (overdriveTimer <= 0)
                {
                    inOverdrive = false;
                    damageBuff = 1f;
                }
            }

            // Revisar si alcanzó nuevo milestone
            CheckParryMilestones();

            OverdriveDurationBonus = 0;
        }

        private void CheckParryMilestones()
        {
            EnsureParryMilestones();
            parryCount = Player.GetModPlayer<DreamParry>().parryCount;
            int idx = Array.FindLastIndex(parryMilestones, m => parryCount >= m.threshold);
            if (idx > currentParryMilestone)
            {
                currentParryMilestone = idx;
                RecalculateMilestoneBonuses();
                CombatText.NewText(Player.getRect(), Color.LightBlue, $"Parry Milestone {idx + 1}!");
                Main.NewText($"Parry milestone {idx + 1} reached!", Color.LightBlue);
            }
        }

        private void RecalculateMilestoneBonuses()
        {
            EnsureParryMilestones();

            MaxParryResource = DefaultMaxParryResource;
            ResourceGainOnParryBase = DefaultResourceGainOnParryBase;
            OverdriveDurationBonus = DefaultOverdriveDurationBonus;
            OsmoticForce = DefaultOsmoticForce;
            OverdrivenForce = DefaultOverdrivenForce;

            for (int i = 0; i <= currentParryMilestone && i < parryMilestones.Length; i++)
            {
                var m = parryMilestones[i];
                MaxParryResource += m.maxResourceBonus;
                ResourceGainOnParryBonus += m.gainBonus;
                OverdriveDurationBonus += m.overdriveDurBonus;
                // actualizar fuerzas
                DreamOsmoticForce = m.DreamOsmoticForce;
                DreamOverdrivenForce = m.DreamOverdrivenForce;
            }

            // clamping del recurso
            if (ParryResource > MaxParryResource)
                ParryResource = MaxParryResource;
        }

        private void ActivateOsmosis()
        {
            hasUsedEffectThisParry = true;

            int cost = DreamOsmosisCostBase - DreamOsmosisDiscount;
            if (cost < 0) cost = 0;

            ParryResource -= cost;
            if (ParryResource < 0) ParryResource = 0;

            CombatText.NewText(Player.getRect(), Color.SkyBlue, "Dream Osmosis!");

            Player.AddBuff(BuffID.Regeneration, 72000);
            Player.AddBuff(BuffID.RapidHealing, 72000);

            int healLife = (int)(0.3f * Player.statLifeMax2 * OsmoticForce / 100f);
            int healMana = (int)(0.5f * Player.statManaMax2 * OsmoticForce / 100f);

            if (healLife > 0)
            {
                Player.statLife += healLife;
                if (Player.statLife > Player.statLifeMax2) Player.statLife = Player.statLifeMax2;
               // Player.HealEffect(healLife);
            }
            if (healMana > 0)
            {
                Player.statMana += healMana;
                if (Player.statMana > Player.statManaMax2) Player.statMana = Player.statManaMax2;
              //  CombatText.NewText(Player.getRect(), Color.LightBlue, $"+{healMana} Mana");
            }
        }

        private void ActivateOverdrive()
        {
            hasUsedEffectThisParry = true;

            int cost = DreamOverdriveCostBase - DreamOverdriveDiscount;
            if (cost < 0) cost = 0;

            int resourceBefore = ParryResource;
            ParryResource -= cost;
            if (ParryResource < 0) ParryResource = 0;

            inOverdrive = true;
            int bonusFromMilestone = parryMilestones?[currentParryMilestone].overdriveDurBonus ?? 0;
            parryCount = Player.GetModPlayer<DreamParry>().parryCount;
            float durationBonusPerCount = (parryCount / 100) * OverdriveDurationBonusPerTier;

            overdriveTimer = BaseOverdriveDuration + (int)durationBonusPerCount + OverdriveDurationBonus + bonusFromMilestone;

            
            Player.AddBuff(BuffID.MagicPower, 36000);
            Player.AddBuff(BuffID.ManaRegeneration, 36000);
            Player.AddBuff(BuffID.Rage, 36000);
            Player.AddBuff(BuffID.Wrath, 36000);

            // calcular multiplicador
            float baseMult = OverdrivenForce / 100f;
            int tierMul = currentParryMilestone + 1;
            damageBuff = baseMult; // El milestone ya incluye aumentos

            // Notificar
            CombatText.NewText(Player.getRect(), Color.OrangeRed, $"Dream Overdrive! T{tierMul}");
            Main.NewText($"Overdrive! Damage increased by {damageBuff * 4f:0.00}% for {overdriveTimer / 60f:0.0} seconds!", Color.OrangeRed);
        }

        public override void ModifyWeaponDamage(Terraria.Item item, ref StatModifier damage)
        {
            if (inOverdrive && damageBuff > 1f)
            {
                damage += damageBuff/25f;
            }
        }

        public override void ResetEffects()
        {
            ResourceGainOnParryBonus = 0;
            // Podrías resetear otros bonuses

            MaxParryResource = DefaultMaxParryResource;

            if (!inOverdrive)
            {
                damageBuff = 1f; // resetear si no está en overdrive
            }

            OverdriveDurationBonus = 0;
            OverdriveDurationBonusPerTier = 5;
        }

        public override void SaveData(TagCompound tag)
        {
            tag["ParryResource"] = ParryResource;
            tag["currentParryMilestone"] = currentParryMilestone;
            tag["osmosisCount"] = osmosisCount;
            tag["overdriveCount"] = overdriveCount;
            tag["damageBuff"] = damageBuff;
            tag["overdriveTimer"] = overdriveTimer;
            tag["inOverdrive"] = inOverdrive;
        }

        public override void LoadData(TagCompound tag)
        {
            EnsureParryMilestones();

            if (tag.ContainsKey("ParryResource"))
                ParryResource = Math.Min(tag.GetInt("ParryResource"), MaxParryResource);
            if (tag.ContainsKey("currentParryMilestone"))
                currentParryMilestone = tag.GetInt("currentParryMilestone");
            if (tag.ContainsKey("osmosisCount"))
                osmosisCount = tag.GetInt("osmosisCount");
            if (tag.ContainsKey("overdriveCount"))
                overdriveCount = tag.GetInt("overdriveCount");
            if (tag.ContainsKey("damageBuff"))
                damageBuff = tag.GetFloat("damageBuff");
            if (tag.ContainsKey("overdriveTimer"))
                overdriveTimer = tag.GetInt("overdriveTimer");
            if (tag.ContainsKey("inOverdrive"))
                inOverdrive = tag.GetBool("inOverdrive");

            RecalculateMilestoneBonuses();
        }
    }
}