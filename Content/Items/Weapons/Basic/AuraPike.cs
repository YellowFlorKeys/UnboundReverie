using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.Javelins;

namespace UnboundReverie.Content.Items.Weapons.Basic
{
    public class AuraPike : ReverieItem
    {

        public override long ReverieCost => 105;

        public override void SetDefaults()
        {

            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();

            Item.SetWeaponValues(25, 3, 30);

            Item.SetShopValues(ItemRarityColor.Blue1, 2000);

            Item.shoot = ModContent.ProjectileType<AuraPikeProjectile>();
            Item.shootSpeed = 42;

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 36;
            Item.useAnimation = 36;
            Item.UseSound = SoundID.Item152;
            Item.noMelee = true;
            Item.noUseGraphic = true;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.StoneBlock, 1);
            recipe.AddIngredient(ItemID.GoldBar, 1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }

        // Makes the javelin receive melee prefixes
        public override bool MeleePrefix()
        {
            return true;
        }
    }
}
