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
using Terraria.Localization;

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
            ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = new WingStats(flyTime*60, flySpeed, accelerationMulti, true, accelerationMulti);
        }

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 20;
            Item.value = 60000000;
            Item.rare = ItemRarityID.Red;
            Item.accessory = true;
            Item.masterOnly = true;
            Item.defense = 102;
        }
        // Atributos comunes de alas
        public static readonly int flyTime = 2100000;
        public static readonly float flySpeed = 14.4f;
        public static readonly float accelerationMulti = 5.2f;
        // Atributos de mejora
        public static readonly long reverieMaxUp = 2000000;
        public static readonly int reverieRegenUp = 15000;
        public static readonly float gravityMulti = 4.2f;
        public static readonly float runSlowdownMulti = 18f;
        public static readonly float runAccelerationMulti = 12f;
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
            ascentWhenFalling = 0.06f; // Falling glide speed
            ascentWhenRising = 4.2f; // Rising speed
            maxCanAscendMultiplier = 4.5f;
            maxAscentMultiplier = 4.2f;
            constantAscend = 4.5f;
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
            recipe.AddIngredient(ItemID.LunarBar);
            recipe.AddIngredient(Mod, "CardinalDreamWings");
            recipe.AddTile(TileID.LunarCraftingStation);
            recipe.Register();
        }
    }
}
