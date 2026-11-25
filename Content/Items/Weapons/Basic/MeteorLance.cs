using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.Javelins;

namespace UnboundReverie.Content.Items.Weapons.Basic
{
    public class MeteorLance : ReverieItem
    {

        public override long ReverieCost => 630; //1080

        public override void SetDefaults()
        {

            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();

            Item.SetWeaponValues(18, 4, 51);

            Item.SetShopValues(ItemRarityColor.Green2, 6000);

            Item.shoot = ModContent.ProjectileType<MeteorLanceProjectile>();
            Item.shootSpeed = 45;

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 35;
            Item.useAnimation = 35;
            Item.UseSound = SoundID.Item152;
            Item.noMelee = true;
            Item.noUseGraphic = true;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.FallenStar, 1);
            recipe.AddIngredient(ItemID.MeteoriteBar, 1);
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
