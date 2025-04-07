using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Accessories.PreSkeletron
{
    [AutoloadEquip(EquipType.Wings)]
    public class CardinalWings : ModItem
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
            ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = new WingStats(flyTime*60, flySpeed, accelerationMulti, true, -1f, accelerationMulti);
        }

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 20;
            Item.value = 30000;
            Item.rare = ItemRarityID.LightRed;
            Item.accessory = true;
            Item.masterOnly = true;
        }

        public override void VerticalWingSpeeds(Player player, ref float ascentWhenFalling, ref float ascentWhenRising,
            ref float maxCanAscendMultiplier, ref float maxAscentMultiplier, ref float constantAscend)
        {
            ascentWhenFalling = 0.97f; // Falling glide speed
            ascentWhenRising = 0.48f; // Rising speed
            maxCanAscendMultiplier = 1.12f;
            maxAscentMultiplier = 3.2f;
            constantAscend = 0.18f;
        }

        // Atributos comunes de alas
        public static readonly int flyTime = 12;
        public static readonly float flySpeed = 15f;
        public static readonly float accelerationMulti = 5.5f;
        // Atributos de mejora
        public static readonly long reverieMaxUp = 90000;
        public static readonly int reverieRegenUp = 140;
        public static readonly float gravityMulti = 2.5f;
        public static readonly float runSlowdownUp = 1.1f;
        public static readonly float runAccelerationUp = 1.4f;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(flyTime, flySpeed, accelerationMulti, reverieMaxUp, reverieRegenUp, gravityMulti, runSlowdownUp, runAccelerationUp);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.MaxReverie2 += reverieMaxUp;
            modPlayer.ReverieRegen += reverieRegenUp;
            player.gravity *= gravityMulti;
        }
        public override void HorizontalWingSpeeds(Player player, ref float speed, ref float acceleration)
        {
            player.runSlowdown += runSlowdownUp;
            player.runAcceleration *= runAccelerationUp;
        }
        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.QueenBeeTrophy);
            recipe.AddIngredient(Mod, "AuraWindWings");
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}

