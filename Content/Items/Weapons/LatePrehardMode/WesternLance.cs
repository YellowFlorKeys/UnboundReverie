using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.Javelins;

namespace UnboundReverie.Content.Items.Weapons.LatePrehardMode
{
    public class WesternLance : ReverieItem
    {

        public override long ReverieCost => 14850; //27000 per s

        public override void SetDefaults()
        {

            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();

            Item.SetWeaponValues(213, 5, 75); // Set damage, knockback, and bonus critical strike chance

            Item.SetShopValues(ItemRarityColor.LightRed4, 40000);

            Item.shoot = ModContent.ProjectileType<WesternLanceProjectile>();
            Item.shootSpeed = 51;

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 33; //20/11 uses per s
            Item.useAnimation = 33;
            Item.UseSound = SoundID.Item152;
            Item.noMelee = true;
            Item.noUseGraphic = true;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Bone, 1);
            recipe.AddIngredient(ItemID.FallenStar, 1);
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
