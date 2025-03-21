using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Accessories.Basic
{
    [AutoloadEquip(EquipType.Wings)]
    public class AuraWindWings : ModItem
    {
        // To see how this config option was added, see ExampleModConfig.cs
        /*public override bool IsLoadingEnabled(Mod mod)
        {
            return ModContent.GetInstance<ExampleModConfig>().ExampleWingsToggle;
        }
            */
        public override void SetStaticDefaults()
        {
            // These wings use the same values as the solar wings
            // Fly time: 180 ticks = 3 seconds
            // Fly speed: 9
            // Acceleration multiplier: 2.5
            ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = new WingStats(210, 9.6f, 2.7f);
        }

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 20;
            Item.value = 9000;
            Item.rare = ItemRarityID.Green;
            Item.accessory = true;
            Item.masterOnly = true;
        }

        public override void VerticalWingSpeeds(Player player, ref float ascentWhenFalling, ref float ascentWhenRising,
            ref float maxCanAscendMultiplier, ref float maxAscentMultiplier, ref float constantAscend)
        {
            ascentWhenFalling = 0.95f; // Falling glide speed
            ascentWhenRising = 0.24f; // Rising speed
            maxCanAscendMultiplier = 1.08f;
            maxAscentMultiplier = 3f;
            constantAscend = 0.14f;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.MaxReverie2 += 15000;
            modPlayer.ReverieRegen += 12;
            player.gravity *= 2.4f;
        }
        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void HorizontalWingSpeeds(Player player, ref float speed, ref float acceleration)
        {
            player.runSlowdown += 1;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.EyeofCthulhuMasterTrophy);
            recipe.AddIngredient(ItemID.Cloud, 1);
            recipe.AddIngredient(ItemID.RainCloud, 1);
            recipe.AddIngredient(ItemID.Feather, 1);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}
