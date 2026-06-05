using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using UnboundReverie.Common.Players;
using Terraria.Localization;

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
            ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = new WingStats(flyTime*60, flySpeed, accelerationMulti, true, accelerationMulti);
        }

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 20;
            Item.value = 1000000;
            Item.rare = ItemRarityID.Cyan;
            Item.accessory = true;
            Item.masterOnly = true;
        }

        // Atributos comunes de alas
        public static readonly int flyTime = 1500000;
        public static readonly float flySpeed = 12.5f;
        public static readonly float accelerationMulti = 4.8f;
        // Atributos de mejora
        public static readonly long reverieMaxUp = 1000000;
        public static readonly int reverieRegenUp = 2500;

        // Velocidades horizontales
        public static readonly float gravityMulti = 3.9f;
        public static readonly float runSlowdownMulti = 15f;
        public static readonly float runAccelerationMulti = 10f;
        public static readonly float horizontalMoveUp = 1f;

        public static readonly object[] TooltipValues =
        {
            flySpeed, accelerationMulti,
            reverieMaxUp, reverieRegenUp, gravityMulti, 
            runSlowdownMulti, runAccelerationMulti
        };
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(TooltipValues);
        public override void VerticalWingSpeeds(Player player, ref float ascentWhenFalling, ref float ascentWhenRising,
            ref float maxCanAscendMultiplier, ref float maxAscentMultiplier, ref float constantAscend)
        {
            ascentWhenFalling = 0.2f; // Falling glide speed
            ascentWhenRising = 3.9f; // Rising speed
            maxCanAscendMultiplier = 4f;
            maxAscentMultiplier = 3.6f;
            constantAscend = 4f;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.MaxReverie2 += reverieMaxUp;
            modPlayer.ReverieRegen += reverieRegenUp;
            player.gravity *= gravityMulti;
        }
        public override void HorizontalWingSpeeds(Player player, ref float speed, ref float acceleration)
        {

            player.runSlowdown += horizontalMoveUp;
            player.runSlowdown *= runSlowdownMulti;
            acceleration += horizontalMoveUp;
            acceleration *= runAccelerationMulti;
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
