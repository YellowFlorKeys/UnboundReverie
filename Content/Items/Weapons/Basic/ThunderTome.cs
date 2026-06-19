using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Weapons.Basic
{

    public class ThunderTome : ReverieItem
    {
        public override long ReverieCost => 320; //1280
        public override void SetDefaults()
        {
            // DefaultToStaff handles setting various Item values that magic staff weapons use.
            // Hover over DefaultToStaff in Visual Studio to read the documentation!
            // Shoot a black bolt, also known as the projectile shot from the onyx blaster.
            Item.DefaultToStaff(ProjectileID.ThunderStaffShot, 54f, 15, 12);
            Item.width = 34;
            Item.height = 40;
            Item.UseSound = SoundID.Item71;
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();

            // A special method that sets the damage, knockback, and bonus critical strike chance.
            // e.g This weapon has a crit of 32% which is added to the players default crit chance of 4%
            Item.SetWeaponValues(19, 9, 69); // Sets the damage, knockback, and bonus critical strike chance of the weapon.

            Item.SetShopValues(ItemRarityColor.Green2, 6000);
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.FallenStar, 1);
            recipe.AddIngredient(ItemID.DemoniteBar, 1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }

        public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
        {
            // We can use ModifyManaCost to dynamically adjust the mana cost of this item, similar to how Space Gun works with the Meteor armor set.
            // See ExampleHood to see how accessories give the reduce mana cost effect.
            if (player.statLife < player.statLifeMax2 / 2)
            {
                mult *= 0.5f; // Half the mana cost when at low health. Make sure to use multiplication with the mult parameter.
            }
        }
    }
}
