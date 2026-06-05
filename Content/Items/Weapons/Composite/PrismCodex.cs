using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.TomeBolts;

namespace UnboundReverie.Content.Items.Weapons.Composite
{

    public class PrismCodex : ReverieItem
    {
        public override long ReverieCost => 4375000; // 7.5m per second
        public override void SetDefaults()
        {
            // DefaultToStaff handles setting various Item values that magic staff weapons use.
            // Hover over DefaultToStaff in Visual Studio to read the documentation!
            // Shoot a black bolt, also known as the projectile shot from the onyx blaster.
            Item.DefaultToStaff(ModContent.ProjectileType<PrismCodexProjectile>(), 5f, 35, 450);
            Item.width = 32;
            Item.height = 32;
            Item.UseSound = SoundID.Item42;

            // A special method that sets the damage, knockback, and bonus critical strike chance.
            // This weapon has a crit of 405% which is added to the players default crit chance of 4%
            Item.SetWeaponValues(2840, 16, 405);
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.SetShopValues(ItemRarityColor.Purple11, 2000000);

            Item.ArmorPenetration = 65535;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.MoonLordMasterTrophy, 1);
            recipe.AddIngredient(Mod, "ThunderTome");
            recipe.AddIngredient(Mod, "SoulBindTome");
            recipe.AddIngredient(Mod, "ClusterBarrage");
            recipe.AddIngredient(Mod, "Judgement");
            recipe.AddIngredient(Mod, "BreakerTome");
            recipe.AddIngredient(Mod, "FirstPulse");
            recipe.Register();
        }

        public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
        {
            // We can use ModifyManaCost to dynamically adjust the mana cost of this item, similar to how Space Gun works with the Meteor armor set.
            // See ExampleHood to see how accessories give the reduce mana cost effect.
            if (player.statLife < player.statLifeMax2 / 3)
            {
                mult *= 0.2f; // Half the mana cost when at low health. Make sure to use multiplication with the mult parameter.
            }
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            float numberProjectiles = 7; // How many projectiles to shoot.
            float rotation = MathHelper.ToRadians(6);

            position += Vector2.Normalize(velocity) * 2f;
            // velocity *= 0.2f;  Slow the projectile down to 1/5th speed so we can see it. This is only here because this example shares ModItem.SetDefaults code with other examples. If you are making your own weapon just change Item.shootSpeed as normal.

            for (int i = 0; i < numberProjectiles; i++)
            {
                Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(-rotation, rotation, i / (numberProjectiles - 1))); // Watch out for dividing by 0 if there is only 1 projectile.
                Projectile.NewProjectile(source, position, perturbedSpeed, type, damage, knockback, player.whoAmI);
            }

            return false; // return false to stop vanilla from calling Projectile.NewProjectile.
        }
    }
}
