using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using UnboundReverie.Common.Players.SetBonuses;

namespace UnboundReverie.Common.Players.Parrys
{
    /// <summary>
    /// ModPlayer que implementa la versión “Super Parry”: requiere colisión dentro de un hitbox reducido (o normal como fallback),
    /// multiplica el daño reflejado, cuenta SuperParryCount, y tiene prioridad al detectar parries especiales.
    /// </summary>
    public class SuperParryPlayer : ModPlayer
    {
        // Contador de cuántos super parries ha realizado
        public int superParryCount = 0;

        // Factores de reducción del hitbox
        private const float DefaultReductionFactor = 0.2f;
        private const float ArchSetReductionFactor = 0.1f;

        /// <summary>
        /// Daño reflejado especial en el super parry. Usa el ReflectDamage del parry base para calcular.
        /// </summary>
        public int SuperReflectDamage => Player.GetModPlayer<DreamParry>().ReflectDamage * 5;

        public override void ResetEffects()
        {
            // No tiene otros efectos aquí; añadir si se desea
        }

        /// <summary>
        /// Calcular el hitbox reducido, centrado en el jugador.
        /// </summary>
        protected Rectangle GetReducedHitbox()
        {
            float factor = Player.GetModPlayer<ArchSetBonus>().ArchSet ? ArchSetReductionFactor : DefaultReductionFactor;
            var orig = Player.Hitbox;
            int w = (int)(orig.Width * factor);
            int h = (int)(orig.Height * factor);
            var ctr = Player.Center.ToPoint();
            return new Rectangle(ctr.X - w / 2, ctr.Y - h / 2, w, h);
        }

        public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
        {
            var parry = Player.GetModPlayer<DreamParry>();
            if (!parry.parryActive)
                return;

            Rectangle reduced = GetReducedHitbox();

            modifiers.Knockback *= 0f;
            modifiers.Cancel();

            // Si el NPC golpea el hitbox reducido
            if (reduced.Intersects(npc.Hitbox))
            {
                modifiers.Knockback *= 0f;
                modifiers.Cancel();

                int direction = npc.Hitbox.Center.X > Player.Center.X ? 1 : -1;
                ExecuteParryCounter(npc, ref modifiers, direction);
            }
        }

        public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genGore, ref PlayerDeathReason damageSource)
        {
            var parry = Player.GetModPlayer<DreamParry>();
            if (!parry.parryActive) // Solo funciona si el parry está activo
                return true;

            superParryCount += 10; // Bonus por salvarse de la muerte

            // Notificamos que entra parry
            Player.GetModPlayer<SuperParryLucid>().RegisterSuperParry(Player.statLifeMax2);
            CombatText.NewText(Player.getRect(), Color.AliceBlue, "Extend!");

            // damage = -damage; // Invertir el daño letal || Revisar si se desea otra mecánica
            playSound = false;
            genGore = false;

            // Cancelar la muerte:
            return false;
        }

        public override void ModifyHitByProjectile(Projectile proj, ref Player.HurtModifiers modifiers)
        {
            var parry = Player.GetModPlayer<DreamParry>();
            if (!parry.parryActive)
                return;

            Rectangle reduced = GetReducedHitbox();

            modifiers.Knockback *= 0f;
            modifiers.Cancel();

            if (reduced.Intersects(proj.Hitbox))
            {
                modifiers.Knockback *= 0f;
                modifiers.Cancel();

                ExecuteParryProjectile(proj, ref modifiers);
            }
        }

        /// <summary>
        /// Ejecuta el super-parry al golpear con NPC cuando se cumple condición de hitbox.
        /// Este anula superarmadura
        /// </summary>
        /// <param name="npc">El NPC que golpea.</param>
        /// <param name="modifiers">Modificadores del golpe.</param>
        /// <param name="direction">Dirección desde la cual viene el golpe (1 = derecha, -1 = izquierda).</param>
        protected virtual void ExecuteParryCounter(NPC npc, ref Player.HurtModifiers modifiers, int direction)
        {
            superParryCount++;
            modifiers.Cancel();
            modifiers.Knockback *= 0f;

            CombatText.NewText(Player.getRect(), Color.DarkRed, "Super Counter!");

            int contactDamage = npc.damage;
            int softCap = npc.lifeMax / 333; // Cap de daño basado en el 0.3% de la vida máxima del NPC
            int excedente = SuperReflectDamage / 500 + contactDamage - softCap;
            int excedenteRegulado = Math.Sqrt(excedente) > 0 ? (int)Math.Sqrt(excedente) : 0; // Regula el excedente para que no sea demasiado alto 
            int superReflectDamage = softCap + excedenteRegulado;

            // Golpear directamente al NPC. Tier 2
            npc.SuperArmor = false; 
            // Anular Superarmadura; para obtener la BoneKey del Guardián de la Mazmorra | Cross-mod: si el NPC tiene Superarmadura, el golpe se reducirá a 1, pero al anularla, el golpe se calcula normalmente. No afecta al Guardián de la Mazmorra en modo Eternity, del Fargo's Mod

            Player.StrikeNPCDirect(npc,
            npc.CalculateHitInfo(superReflectDamage, direction, true, 0, ModContent.GetInstance<ReverieDamageClass>(), true));

            // Registrar el super parry

            Player.GetModPlayer<SuperParryLucid>().RegisterSuperParry(contactDamage);
        }

        /// <summary>
        /// Ejecuta el parry al impactar proyectil si pasa la condición de hitbox. Desvía a velocidad mayor y aplica el daño reflejado. Parry Tier 2
        /// </summary>
        /// <param name="proj">El proyectil.</param>
        /// <param name="modifiers">Modificadores del golpe.</param>
        protected virtual void ExecuteParryProjectile(Projectile proj, ref Player.HurtModifiers modifiers)
        {
            superParryCount++;
            modifiers.Cancel();
            modifiers.Knockback *= 0f;

            CombatText.NewText(Player.getRect(), Color.DarkBlue, "Super Reflect");

            int rangedDamage = proj.damage;

            if (!proj.minion && proj.hostile)
            {
                proj.owner = Player.whoAmI;
                proj.hostile = false;
                proj.friendly = true;
                proj.tileCollide = false;
                proj.velocity = -proj.velocity * 8 - Vector2.One * 8;

                NPC npc = Main.npc[proj.owner];
                int softCap = npc.lifeMax / 200; // Cap de daño basado en el 0.5% de la vida máxima del NPC
                int excedente = SuperReflectDamage*2 - softCap;
                int excedenteRegulado = Math.Sqrt(excedente) > 0 ? (int)Math.Sqrt(excedente) : 0; // Regula el excedente para que no sea demasiado alto 
                int superReflectDamage = softCap + excedenteRegulado;
                proj.damage += superReflectDamage;

                proj.netUpdate = true;
            }


            Player.GetModPlayer<SuperParryLucid>().RegisterSuperParry(rangedDamage);
        }

        public override void SaveData(TagCompound tag)
        {
            tag["superParryCount"] = superParryCount;
        }

        public override void LoadData(TagCompound tag)
        {
            if (tag.ContainsKey("superParryCount"))
                superParryCount = tag.GetInt("superParryCount");
        }

        public void NetSend(BinaryWriter writer)
        {
            writer.Write(superParryCount);
        }

        public void NetReceive(BinaryReader reader)
        {
            superParryCount = reader.ReadInt32();
        }
    }
}
