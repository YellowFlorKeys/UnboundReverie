using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities.Terraria.Utilities;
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
            ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = new WingStats(flyTime*60, flySpeed, accelerationMulti, true, -1f, 1f);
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
            ascentWhenFalling = 0.66f; // Falling glide speed
            ascentWhenRising = 0.77f; // Rising speed
            maxCanAscendMultiplier = 1.4f;
            maxAscentMultiplier = 2.1f;
            constantAscend = 1.05f;
        }

        // Atributos comunes de alas
        public static readonly int flyTime = 5;
        public static readonly float flySpeed = 7.5f;
        public static readonly float accelerationMulti = 2.5f;
        // Atributos de mejora
        public static readonly long reverieMaxUp = 15000;
        public static readonly int reverieRegenUp = 15;
        public static readonly float gravityMultiPercent = 240f;
        public static readonly float runSlowdownUp = 6f;
        public static readonly float runAccelerationUp = 4f;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(flyTime, flySpeed, accelerationMulti, reverieMaxUp, reverieRegenUp, gravityMultiPercent, runSlowdownUp);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.MaxReverie2 += reverieMaxUp;
            modPlayer.ReverieRegen += reverieRegenUp;
            player.gravity *= gravityMultiPercent/ 100f;
        }
        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void HorizontalWingSpeeds(Player player, ref float speed, ref float acceleration)
        {
            player.runSlowdown += runSlowdownUp;
            acceleration += runAccelerationUp;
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
