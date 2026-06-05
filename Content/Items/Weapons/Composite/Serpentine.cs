using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Buffs.TagDamages;
using UnboundReverie.Content.Projectiles.Whips;

namespace UnboundReverie.Content.Items.Weapons.Composite
{
    public class Serpentine : ReverieItem
    {

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ArchTagDamage.TagDamagePercent);

        public override long ReverieCost => 5000000; //7.5m

        public override void SetDefaults()
        {
            // Call this method to quickly set some of the properties below.
            //Item.DefaultToWhip(ModContent.ProjectileType<AuraWhipProjectile>(), 20, 2, 4);

            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();

            Item.SetWeaponValues(10800, 9, 369);

            Item.SetShopValues(ItemRarityColor.Purple11, 2000000);

            Item.shoot = ModContent.ProjectileType<SerpentineProjectile>();
            Item.shootSpeed = 1;

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 40;
            Item.useAnimation = 40;
            Item.UseSound = SoundID.Item152;
            Item.channel = true; // This is used for the charging functionality. Remove it if your whip shouldn't be chargeable.
            Item.noMelee = true;
            Item.noUseGraphic = true;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.MoonLordMasterTrophy, 1);
            recipe.AddIngredient(Mod, "AuraWhip");
            recipe.AddIngredient(Mod, "PlasmaWhip");
            recipe.AddIngredient(Mod, "FantasyWhip");
            recipe.AddIngredient(Mod, "DreamPsychicWhip");
            recipe.AddIngredient(Mod, "CursedWhip");
            recipe.AddIngredient(Mod, "ArchLash");
            recipe.Register();
        }

        // Makes the whip receive melee prefixes
        public override bool MeleePrefix()
        {
            return true;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            float numberProjectiles = 3;
            float rotation = MathHelper.ToRadians(4);

            position += Vector2.Normalize(velocity) * 45f;

            for (int i = 0; i < numberProjectiles; i++)
            {
                Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(-rotation, rotation, i / (numberProjectiles - 1))); // Watch out for dividing by 0 if there is only 1 projectile.
                Projectile.NewProjectile(source, position, perturbedSpeed, type, damage, knockback, player.whoAmI);
            }

            return false; // return false to stop vanilla from calling Projectile.NewProjectile.
        }
    }
}
