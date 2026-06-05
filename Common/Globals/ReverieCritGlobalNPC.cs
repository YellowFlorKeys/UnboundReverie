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
            2f,
            3f,
            4f,
            5f,
            6f,
            8f,
            10f,
            12f,
            14f,
            16f,
            18f,
            20f,
            22f,
            25f,
            27.5f,
            30f,
            33f,
            36f,
            40f,
            45f,
            50f
        };

        // Corrección CS0115: usar la firma correcta según el contexto de GlobalNPC
        public override void ModifyHitByItem(Terraria.NPC npc, Terraria.Player player, Terraria.Item item, ref Terraria.NPC.HitModifiers modifiers)
        {
            ApplyReverieCrit(player, item, ref modifiers);
        }

        public override void ModifyHitByProjectile(Terraria.NPC npc, Terraria.Projectile projectile, ref Terraria.NPC.HitModifiers modifiers)
        {
            Player player = Main.player[projectile.owner];
            Item item = player.HeldItem;

            ApplyReverieCrit(player, item, ref modifiers);
        }

        private static void ApplyReverieCrit(Player player, Item item, ref Terraria.NPC.HitModifiers modifiers)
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

            // 🧠 Usa los hitos de multiplicadores
            tier = Math.Min(tier, TierMultipliers.Length - 1);

            // 🔢 Convertir a multiplicador
            // float scale = 0.5f; | Revisar si es necesario suavizar luego
            float multiplier = TierMultipliers[tier];

            // Modificar el daño final usando HitModifiers
            modifiers.FinalDamage *= multiplier;
        }
    }
}