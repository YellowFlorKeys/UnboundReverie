using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Armor.MidGame
{
    // The AutoloadEquip attribute automatically attaches an equip texture to this item.
    // Providing the EquipType.Legs value here will result in TML expecting a X_Legs.png file to be placed next to the item's main texture.
    [AutoloadEquip(EquipType.Legs)]
    public class DreamLeggings : ModItem
    {
        public static readonly float moveSpeedMulti = 1.8f;
        public static readonly float runAccelerationUp = 4f;
        public static readonly float runSlowdownUp = 4f;
        public static readonly int maxReverieUp = 200000;

        public static readonly object[] TooltipValues =
            {
            moveSpeedMulti, runAccelerationUp,
            runSlowdownUp, maxReverieUp
        };

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(TooltipValues);
        public override void SetDefaults()
        {
            Item.width = 18; // Width of the item
            Item.height = 18; // Height of the item
            Item.value = Item.sellPrice(gold: 9); // How many coins the item is worth
            Item.rare = ItemRarityID.Pink; // The rarity of the item
            Item.defense = 20; // The amount of defense the item will give when equipped
            Item.masterOnly = true;
        }

        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += moveSpeedMulti; // Increase the movement speed of the player
            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.MaxReverie2 += maxReverieUp;

            //Immunity to slowing debuffs
            player.buffImmune[BuffID.Slow] = true;
            player.buffImmune[BuffID.Chilled] = true;
            player.buffImmune[BuffID.Stoned] = true;
            player.buffImmune[BuffID.Burning] = true;
            player.buffImmune[BuffID.Frozen] = true;
            player.buffImmune[BuffID.Shimmer] = true;
            player.buffImmune[BuffID.OgreSpit] = true;
            player.buffImmune[BuffID.Dazed] = true;
            player.buffImmune[BuffID.WindPushed] = true;
            player.buffImmune[BuffID.Weak] = true;
            player.buffImmune[BuffID.Webbed] = true;
            player.buffImmune[BuffID.Slimed] = true;
            player.buffImmune[BuffID.VortexDebuff] = true;
        }
        public static void PostUpdateRunSpeeds(Player player)
        {
            player.runSlowdown += runSlowdownUp;
            player.runAcceleration += runAccelerationUp;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.SoulofLight, 1);
            recipe.AddIngredient(ItemID.SoulofNight, 1);
            recipe.AddIngredient(ItemID.OrichalcumBar, 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}
