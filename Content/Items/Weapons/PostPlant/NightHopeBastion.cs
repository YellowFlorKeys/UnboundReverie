using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.Javelins;

namespace UnboundReverie.Content.Items.Weapons.PostPlant
{
    public class NightHopeBastion : ReverieItem
    {

        public override long ReverieCost => 248000; // 480000 per second

        public override void SetDefaults()
        {

            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();

            Item.SetWeaponValues(125, 7, 192); // Sets the damage, knockback, and bonus critical strike chance.

            Item.SetShopValues(ItemRarityColor.Yellow8, 250000);

            Item.shoot = ModContent.ProjectileType<NightHopeBastionProjectile>();
            Item.shootSpeed = 11;

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 31;
            Item.useAnimation = 31;
            Item.UseSound = SoundID.Item152;
            Item.noMelee = true;
            Item.noUseGraphic = true;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.HallowedBar, 1);
            recipe.AddIngredient(ItemID.BeetleHusk, 1);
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

