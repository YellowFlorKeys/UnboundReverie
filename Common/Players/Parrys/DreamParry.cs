using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using UnboundReverie.Common.Systems;

namespace UnboundReverie.Common.Players.Parrys
{
    public class DreamParry : ModPlayer
    {
        public int BaseParryDuration = 120;  // ticks
        public int BaseParryCooldown = 20;

        public int ParryDurationBonus = 0;
        public int ParryCooldownBonus = 0;

        public bool QuickParryModeActive = false;

        // constantes para el modo rápido
        private const int QuickBaseParryDuration = 30; // ticks
        private const int QuickBaseParryCooldown = 5;
        private const float QuickBonusDurationMultiplier = 0.20f; // el bonus solo aporta 20% en quick mode
        private const float QuickBonusCooldownMultiplier = 0.25f; // el bonus solo aporta 25% en quick mode
        private int parryDamageSoftCap = 0; // Cap de daño reflejado para evitar que sea demasiado alto

        public int ParryDuration
        {
            get
            {
                if (QuickParryModeActive)
                {
                    int quickModeBonus = (int)Math.Round(ParryDurationBonus * QuickBonusDurationMultiplier);
                    return QuickBaseParryDuration + quickModeBonus;
                }
                return BaseParryDuration + ParryDurationBonus;
            }
        }

        public int ParryCooldownDuration
        {
            get
            {
                if (QuickParryModeActive)
                {
                    int quickModeBonus = (int)Math.Round(ParryCooldownBonus * QuickBonusCooldownMultiplier);
                    return QuickBaseParryCooldown + quickModeBonus;
                }
                return BaseParryCooldown + ParryCooldownBonus;
            }
        }

        public bool parryActive = false;
        public int parryTimer = 0;
        public int parryCooldownTimer = 0;

        public int parryCount = 0;

        public int ReflectDamageBonus = 0;
        public int ReflectDamage => Player.statDefense + ReflectDamageBonus;

        public override void PostUpdate()
        {
            // temporizadores
            if (parryActive)
            {
                parryTimer--;
                if (parryTimer <= 0)
                {
                    parryActive = false;
                    parryCooldownTimer = ParryCooldownDuration;
                }
            }
            else if (parryCooldownTimer > 0)
            {
                parryCooldownTimer--;
            }

            // detectar input local
            if (Player.whoAmI == Main.myPlayer)
            {
                HandleParryInput();
            }

            var superParryLucid = Player.GetModPlayer<SuperParryLucid>();
        }

        public virtual void HandleParryInput()
        {
            if (Keybindings.ParryHit.JustPressed && !parryActive && parryCooldownTimer <= 0)
            {
                SoundEngine.PlaySound(SoundID.Item35, Player.position);
                parryActive = true;
                parryTimer = ParryDuration;

                // notificamos que entra parry
                Player.GetModPlayer<DreamParryCharge>().OnEnterParry();
            }
        }
        public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genGore, ref PlayerDeathReason damageSource)
        {
            if (!parryActive) // Evitar muerte si se está en parry
                return true;

            parryCount += 10; // Bonus por salvarse de la muerte

            // Notificamos que entra parry
            Player.GetModPlayer<DreamParryCharge>().OnEnterParry();
            CombatText.NewText(Player.getRect(), Color.DarkGray, "Miss!");

            // Restaurar algo de vida, por ejemplo:
            Player.statLife = Player.statLifeMax2 / 4;

            playSound = false;
            genGore = false;

            // Cancelar la muerte:
            return false;
        }

        public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
        {
            if (parryActive)
            {
                // incrementar conteo
                parryCount++;

                // cancelar daño + knockback
                modifiers.Cancel();
                modifiers.Knockback *= 0f;

               int contactDamage = npc.damage;

                // reflejar, etc.
                int softCap = npc.lifeMax / 10000; // Cap de daño basado en el 0.01% de la vida máxima del NPC, o 0.6% por segundo
                int excedente = ReflectDamage/1000 - softCap;
                int excedenteRegulado = Math.Sqrt(excedente) > 0 ? (int)Math.Sqrt(excedente) : 0; // Regula el excedente para que no sea demasiado alto 
                int reflectDamage = softCap + excedenteRegulado;
                int direction = npc.Hitbox.X > Player.Hitbox.X ? 1 : -1;
                var retaliate = npc.CalculateHitInfo(reflectDamage, direction, true, 10, ModContent.GetInstance<ReverieDamageClass>(), true, 1.1f);
                Player.StrikeNPCDirect(npc, retaliate);

                CombatText.NewText(Player.getRect(), Color.DeepPink, "Counter!");

                // avisar resource gain
                Player.GetModPlayer<DreamParryCharge>().OnParrySuccess();
            }
        }

        public override void ModifyHitByProjectile(Projectile proj, ref Player.HurtModifiers modifiers)
        {
            if (parryActive)
            {
                parryCount++;

                modifiers.Cancel();
                modifiers.Knockback *= 0f;

                if (!proj.minion && proj.hostile)
                {
                    CombatText.NewText(Player.getRect(), Color.Blue, "Deflect");

                    proj.owner = Player.whoAmI;
                    proj.netUpdate = true;

                    proj.velocity = -proj.velocity * 4 - Vector2.One * 4;
                    proj.hostile = false;
                    proj.friendly = true;
                    proj.tileCollide = false;

                    NPC npc = Main.npc[proj.owner];
                    int softCap = npc.lifeMax / 1000; // Cap de daño basado en el 0.1% de la vida máxima del NPC
                    int excedente = ReflectDamage - softCap;
                    int excedenteRegulado = Math.Sqrt(excedente) > 0 ? (int)Math.Sqrt(excedente) : 0; // Regula el excedente para que no sea demasiado alto 
                    int reflectDamage = softCap + excedenteRegulado;
                    proj.damage += reflectDamage;
                }

                // avisar resource gain
                Player.GetModPlayer<DreamParryCharge>().OnParrySuccess();
            }
        }



        public override void OnHurt(Player.HurtInfo info)
        {
        switch (parryActive)

               {
                case true when Player.statLife <= 0:
                    // evitar muerte
                    info.Damage *= 0; // anular daño letal
                    parryCount += 10; // Bonus por salvarse de la muerte
                    // Notificamos que entra parry
                    Player.GetModPlayer<DreamParryCharge>().OnEnterParry();
                    CombatText.NewText(Player.getRect(), Color.DarkGray, "Miss!");
                    Player.statLife += Player.statLifeMax2 / 10;
                    Player.HealEffect(Player.statLifeMax2 / 10);
                    break;

                case true:
                    // evitar efectos de estado negativos
                    Player.ClearBuff(BuffID.Poisoned);
                    Player.ClearBuff(BuffID.OnFire);
                    Player.ClearBuff(BuffID.OnFire3);
                    Player.ClearBuff(BuffID.Starving);
                    Player.ClearBuff(BuffID.CursedInferno);
                    Player.ClearBuff(BuffID.Frostburn);
                    Player.ClearBuff(BuffID.Frostburn2);
                    Player.ClearBuff(BuffID.Venom);
                    Player.ClearBuff(BuffID.Burning);
                    Player.ClearBuff(BuffID.Electrified);
                    Player.ClearBuff(BuffID.ShadowFlame);
                    Player.ClearBuff(BuffID.Suffocation);
                    break;

                case false when parryCooldownTimer > 0:
                    info.Damage *= 3; // Balance: aumentar daño si se recibe durante la recarga
                    break;

                case false:
                    break;
            }
        }

        public override void ResetEffects()
        {
            ParryDurationBonus = 0;
            ParryCooldownBonus = 0;
            ReflectDamageBonus = 0;
        }


        public override void PostUpdateMiscEffects()
        {
            if (Main.dedServ) return;
            { 
                if (parryActive && Main.rand.NextBool(3))

                {
                     Vector2 pos = Player.Center;             // 2 Dusts rosas
                     Dust.NewDustPerfect(pos,
                     DustID.UltraBrightTorch,
                     Main.rand.NextVector2Circular(5f, 5f),
                     90,
                     Color.HotPink,
                     3f);
                }
                else if (parryCooldownTimer > 0)
                {
                    Vector2 pos = Player.Center;             // 2 Dusts morados
                    Dust.NewDustPerfect(pos,
                    DustID.RedTorch,
                    Main.rand.NextVector2Circular(5f, 5f),
                    90,
                    Color.Purple,
                    4f);
                }
            }
        }

        
        public override void SaveData(TagCompound tag)
        {
          //  tag["ParryResource"] = ParryResource;
          //  tag["ReflectDamageBonus"] = ReflectDamageBonus;
            tag["ParryCooldownBonus"] = ParryCooldownBonus;
            tag["ParryDurationBonus"] = ParryDurationBonus;
            tag["parryCount"] = parryCount;
            tag["parryCooldownTimer"] = parryCooldownTimer;
            tag["parryActive"] = parryActive;
            tag["parryTimer"] = parryTimer;
        }

        public override void LoadData(TagCompound tag)
        {
           // ParryResource = tag.GetByte("ParryResource");
          //  ReflectDamageBonus = tag.GetInt("ReflectDamageBonus");
            ParryCooldownBonus = tag.GetInt("ParryCooldownBonus");
            ParryDurationBonus = tag.GetInt("ParryDurationBonus");
            parryCount = tag.GetInt("parryCount");
            parryCooldownTimer = tag.GetInt("parryCooldownTimer");
            parryActive = tag.GetBool("parryActive");
            parryTimer = tag.GetInt("parryTimer");
        }
        public void NetSend(BinaryWriter writer)
        {
            writer.Write(ParryCooldownDuration);
            writer.Write(ParryDuration);
            writer.Write(parryCount);
            writer.Write(parryCooldownTimer);
            writer.Write(parryActive);
            writer.Write(parryTimer);
        }

        public void NetReceive(BinaryReader reader)
        {
            int parryCooldownDuration = reader.ReadInt32();
            ParryCooldownBonus = parryCooldownDuration - BaseParryCooldown;

            int parryDuration = reader.ReadInt32();
            ParryDurationBonus = parryDuration - BaseParryDuration;

            parryCount = reader.ReadInt32();
            parryCooldownTimer = reader.ReadInt32();
            parryActive = reader.ReadBoolean();
            parryTimer = reader.ReadInt32();
        }
    }
}
