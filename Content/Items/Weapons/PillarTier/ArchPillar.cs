using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.Javelins;

namespace UnboundReverie.Content.Items.Weapons.PillarTier
{
    public class ArchPillar : ReverieItem
    {

        public override long ReverieCost => 2700000; // 5.4m per second

        public override void SetDefaults()
        {

            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();

            Item.SetWeaponValues(1350, 9, 280);

            Item.SetShopValues(ItemRarityColor.StrongRed10, 750000);

            Item.shoot = ModContent.ProjectileType<ArchPillarProjectile>();
            Item.shootSpeed = 12;

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.UseSound = SoundID.Item152;
            Item.noMelee = true;
            Item.noUseGraphic = true;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.FragmentVortex, 1);
            recipe.AddIngredient(ItemID.LunarBar, 1);
            recipe.AddTile(TileID.LunarCraftingStation);
            recipe.Register();
        }

        // Makes the javelin receive melee prefixes
        public override bool MeleePrefix()
        {
            return true;
        }
    }
}

