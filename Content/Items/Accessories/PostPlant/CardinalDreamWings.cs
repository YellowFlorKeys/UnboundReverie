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

namespace UnboundReverie.Content.Items.Accessories.PostPlant
{
    [AutoloadEquip(EquipType.Wings)]
    public class CardinalDreamWings : ModItem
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
            ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = new WingStats(90000000, 21f, 4.5f);
        }

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 20;
            Item.value = 1000000;
            Item.rare = ItemRarityID.Yellow;
            Item.accessory = true;
            Item.masterOnly = true;
        }

        public override void VerticalWingSpeeds(Player player, ref float ascentWhenFalling, ref float ascentWhenRising,
            ref float maxCanAscendMultiplier, ref float maxAscentMultiplier, ref float constantAscend)
        {
            ascentWhenFalling = 0.99f; // Falling glide speed
            ascentWhenRising = 0.6f; // Rising speed
            maxCanAscendMultiplier = 1.5f;
            maxAscentMultiplier = 5.4f;
            constantAscend = 0.27f;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.MaxReverie2 += 1000000;
            modPlayer.ReverieRegen += 2000;
            player.gravity *= 2.8f;
        }
        public override void HorizontalWingSpeeds(Player player, ref float speed, ref float acceleration)
        {
            player.runSlowdown += 3;
            player.runAcceleration *= 1.5f;
        }
        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.BeetleHusk);
            recipe.AddIngredient(Mod, "OneiricWings");
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}
