using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using UnboundReverie.Common.Players;
using Terraria.Localization;

namespace UnboundReverie.Content.Items.Accessories.Midgame
{
    [AutoloadEquip(EquipType.Wings)]
    public class OneiricWings : ModItem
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
            Item.value = 400000;
            Item.rare = ItemRarityID.LightPurple;
            Item.accessory = true;
            Item.masterOnly = true;
        }

        public override void VerticalWingSpeeds(Player player, ref float ascentWhenFalling, ref float ascentWhenRising,
            ref float maxCanAscendMultiplier, ref float maxAscentMultiplier, ref float constantAscend)
        {
            ascentWhenFalling = 0.33f; // Falling glide speed
            ascentWhenRising = 3f; // Rising speed
            maxCanAscendMultiplier = 2.4f;
            maxAscentMultiplier = 6.4f;
            constantAscend = 3f;
        }

        // Atributos comunes de alas
        public static readonly int flyTime = 900000;
        public static readonly float flySpeed = 10.8f;
        public static readonly float accelerationMulti = 4.4f;
        // Atributos de mejora
        public static readonly long reverieMaxUp = 300000;
        public static readonly int reverieRegenUp = 600;
        public static readonly float gravityMulti = 3f;
        public static readonly float runSlowdownUp = 12f;
        public static readonly float runAccelerationUp = 8f;
        public static readonly float horizontalMoveUp = 1f;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(flySpeed, accelerationMulti, reverieMaxUp, reverieRegenUp, gravityMulti, runSlowdownUp, runAccelerationUp);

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
            player.runSlowdown *= runSlowdownUp;
            acceleration += horizontalMoveUp;
            acceleration *= runAccelerationUp;
        }
        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.QueenSlimeMasterTrophy);
            recipe.AddIngredient(Mod, "CardinalWings");
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}
