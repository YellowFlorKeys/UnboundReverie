using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.TomeBolts;

namespace UnboundReverie.Content.Items.Weapons.PostPlant
{

    public class BreakerTome : ReverieItem
    {
        public override long ReverieCost => 110000; // 550000 per second
        public override void SetDefaults()
        {
            // DefaultToStaff handles setting various Item values that magic staff weapons use.
            // Hover over DefaultToStaff in Visual Studio to read the documentation!
            // Shoot a black bolt, also known as the projectile shot from the onyx blaster.
            Item.DefaultToStaff(ModContent.ProjectileType<BreakerTomeProjectile>(), 1.5f, 12, 38);
            Item.width = 34;
            Item.height = 40;
            Item.UseSound = SoundID.Item9;

            // A special method that sets the damage, knockback, and bonus critical strike chance.
            // This weapon has a crit of 32% which is added to the players default crit chance of 4%
            Item.SetWeaponValues(112, 15, 251);
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.SetShopValues(ItemRarityColor.Yellow8, 250000);

            Item.ArmorPenetration = 255;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.SpectreBar, 1);
            recipe.AddIngredient(ItemID.SpellTome, 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }

        public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
        {
            // We can use ModifyManaCost to dynamically adjust the mana cost of this item, similar to how Space Gun works with the Meteor armor set.
            // See ExampleHood to see how accessories give the reduce mana cost effect.
            if (player.statLife < player.statLifeMax2 / 2)
            {
                mult *= 0.75f; // Half the mana cost when at low health. Make sure to use multiplication with the mult parameter.
            }
        }
    }
}
