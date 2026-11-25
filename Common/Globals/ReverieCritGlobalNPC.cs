using System;
using Terraria;
using Terraria.ModLoader;

using UnboundReverie.Common.Items;

namespace UnboundReverie.Common.Globals
{
    public class ReverieCritGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => false;

        public static readonly float[] TierMultipliers =
        {
            1f,
            1.5f,
            2f,
            3f,
            4f,
            5f,
            6f,
            8f,
            10f,
            12f,
            14f,
            17f,
            20f,
            23f,
            26f,
            30f,
            34f,
            38f,
            42f,
            46f,
            50f,
            55f
        };

        // Corrección CS0115: usar la firma correcta según el contexto de GlobalNPC
        public override void ModifyHitByItem(Terraria.NPC npc, Terraria.Player player, Terraria.Item item, ref Terraria.NPC.HitModifiers modifiers)
        {
            ApplyReverieCrit(player, item, ref modifiers);
        }

        public override void ModifyHitByProjectile(Terraria.NPC npc, Terraria.Projectile projectile, ref Terraria.NPC.HitModifiers modifiers)
        {
            Terraria.Player player = Main.player[projectile.owner];
            Terraria.Item item = player.HeldItem;

            ApplyReverieCrit(player, item, ref modifiers);
        }

        private static void ApplyReverieCrit(Terraria.Player player, Terraria.Item item, ref Terraria.NPC.HitModifiers modifiers)
        {
            // 🔒 FILTRO: solo armas Reverie
            if (item.ModItem is not ReverieItem)
                return;

            float totalCrit = player.GetCritChance(item.DamageType);
            if (totalCrit <= 0) return;

            int guaranteed = (int)(totalCrit / 100f);
            float leftover = totalCrit % 100f / 100f;

            int tier = guaranteed;
            if (Main.rand.NextFloat() < leftover)
            { tier++; }

            // Usa los hitos de multiplicadores
            tier = Math.Min(tier, TierMultipliers.Length - 1);

            // Convertir a multiplicador
            // float scale = 0.5f; | Revisar si es necesario suavizar luego
            float multiplier = TierMultipliers[tier];

            // Modificar el daño final usando HitModifiers
            modifiers.FinalDamage *= multiplier;
        }
    }
}