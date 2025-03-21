using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Accessories.PillarTier
{
    [AutoloadEquip(EquipType.Wings)]
    public class ArchetypalWings : ModItem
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
            ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = new WingStats(225000000, 30f, 6.3f);
        }

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 20;
            Item.value = 60000000;
            Item.rare = ItemRarityID.Red;
            Item.accessory = true;
            Item.masterOnly = true;
        }

        public override void VerticalWingSpeeds(Player player, ref float ascentWhenFalling, ref float ascentWhenRising,
            ref float maxCanAscendMultiplier, ref float maxAscentMultiplier, ref float constantAscend)
        {
            ascentWhenFalling = 1f; // Falling glide speed
            ascentWhenRising = 0.81f; // Rising speed
            maxCanAscendMultiplier = 1.8f;
            maxAscentMultiplier = 6.3f;
            constantAscend = 0.33f;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.MaxReverie2 += 6000000;
            modPlayer.ReverieRegen += 15000;
            player.gravity *= 3;
        }

        public override void HorizontalWingSpeeds(Player player, ref float speed, ref float acceleration)
        {
            player.runSlowdown += 12;
            player.runAcceleration *= 2;
        }
        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.LunarBar);
            recipe.AddIngredient(Mod, "CardinalDreamWings");
            recipe.AddTile(TileID.LunarCraftingStation);
            recipe.Register();
        }
    }
}
