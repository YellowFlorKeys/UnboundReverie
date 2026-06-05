using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using UnboundReverie.Common.Players;
using Terraria.Localization;

namespace UnboundReverie.Content.Items.Accessories.Composite
{
    [AutoloadEquip(EquipType.Wings)]
    public class CompositeWings : ModItem
    {
        public override void SetStaticDefaults()
        {
            // These wings use the same values as the solar wings
            // Fly time: 180 ticks = 3 seconds
            // Fly speed: 9
            // Acceleration multiplier: 2.5
            ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = new WingStats(flyTime * 60, flySpeed, accelerationMulti, true, accelerationMulti);
        }

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 20;
            Item.value = 150000000;
            Item.rare = ItemRarityID.Purple;
            Item.accessory = true;
            Item.masterOnly = true;
            Item.defense = 252;
        }
        // Atributos comunes de alas
        public static readonly int flyTime = 2250000;
        public static readonly float flySpeed = 18f;
        public static readonly float accelerationMulti = 5.6f;
        // Atributos de mejora
        public static readonly long reverieMaxUp = 22000000;
        public static readonly int reverieRegenUp = 40000;
        public static readonly float gravityMulti = 5f;
        public static readonly float runSlowdownMulti = 22.5f;
        public static readonly float runAccelerationMulti = 15f;
        public static readonly float runSlowdownUp = 1f;

        public static readonly object[] TooltipValues =
        {
            flySpeed, accelerationMulti,
            reverieMaxUp, reverieRegenUp, gravityMulti,
            runSlowdownUp, runSlowdownMulti, runAccelerationMulti
        };

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(TooltipValues);
        public override void VerticalWingSpeeds(Player player, ref float ascentWhenFalling, ref float ascentWhenRising,
            ref float maxCanAscendMultiplier, ref float maxAscentMultiplier, ref float constantAscend)
        {
            ascentWhenFalling = 0.03f; // Falling glide speed
            ascentWhenRising = 6f; // Rising speed
            maxCanAscendMultiplier = 5.4f;
            maxAscentMultiplier = 8.1f;
            constantAscend = 6f;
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

            player.runSlowdown += runSlowdownUp;
            player.runSlowdown *= runSlowdownMulti;
            acceleration += runSlowdownUp;
            acceleration *= runAccelerationMulti;
        }
        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.MoonLordMasterTrophy);
            recipe.AddIngredient(ItemID.BoneKey);
            recipe.AddIngredient(Mod, "AuraWindWings");
            recipe.AddIngredient(Mod, "CardinalWings");
            recipe.AddIngredient(Mod, "OneiricWings");
            recipe.AddIngredient(Mod, "CardinalDreamWings");
            recipe.AddIngredient(Mod, "ArchetypalWings");
            recipe.Register();
        }
    }
}
