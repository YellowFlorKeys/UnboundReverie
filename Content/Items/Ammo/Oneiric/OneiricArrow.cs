using Microsoft.Build.Evaluation;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.Arrows;

namespace UnboundReverie.Content.Items.Ammo.Oneiric
{
    public class OneiricArrow : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 9;
        }

        public override void SetDefaults()
        {
            Item.damage = 18; // The damage for projectiles isn't actually 12, it actually is the damage combined with the projectile and the item together.
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.width = 26;
            Item.height = 75;
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true; // This marks the item as consumable, making it automatically be consumed when it's used as ammunition, or something else, if possible.
            Item.knockBack = 1.5f;
            Item.value = 3000;
            Item.rare = ItemRarityID.Pink;
            Item.shoot = ModContent.ProjectileType<OneiricArrowProjectile>(); // The projectile that weapons fire when using this item as ammunition.
            Item.shootSpeed = 15f; // The speed of the projectile. This value equivalent to Silver Bullet since ExampleBullet's Projectile.extraUpdates is 1.
            Item.ammo = AmmoID.Arrow; // The ammo class this ammo belongs to.
            Item.masterOnly = true;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe(300);
            recipe.AddIngredient(Mod, "EasternArrow", 300);
            recipe.AddIngredient(ItemID.SoulofLight, 1);
            recipe.AddIngredient(ItemID.SoulofNight, 1);
            recipe.AddIngredient(ItemID.SoulofFlight, 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}
