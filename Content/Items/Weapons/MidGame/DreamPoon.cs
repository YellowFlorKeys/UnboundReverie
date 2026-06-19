using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.Javelins;

namespace UnboundReverie.Content.Items.Weapons.MidGame
{
    public class DreamPoon : ReverieItem
    {

        public override long ReverieCost => 50000; //93750 per second

        public override void SetDefaults()
        {

            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();

            Item.SetWeaponValues(154, 6, 111); // damage, knockback, crit chance

            Item.SetShopValues(ItemRarityColor.Pink5, 90000);

            Item.shoot = ModContent.ProjectileType<DreamPoonProjectile>();
            Item.shootSpeed = 54;

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 32;
            Item.useAnimation = 32;
            Item.UseSound = SoundID.Item152;
            Item.noMelee = true;
            Item.noUseGraphic = true;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.OrichalcumBar, 1);
            recipe.AddIngredient(ItemID.SoulofFlight, 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }

        // Makes the javelin receive melee prefixes
        public override bool MeleePrefix()
        {
            return true;
        }
    }
}

