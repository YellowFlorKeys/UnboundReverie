using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.MagicBolts;

namespace UnboundReverie.Content.Items.Weapons.PostPlant
{
    // ExampleStaff is a typical staff. Staffs and other shooting weapons are very similar, this example serves mainly to show what makes staffs unique from other items.
    // Staff sprites, by convention, are angled to point up and to the right. "Item.staff[Type] = true;" is essential for correctly drawing staffs.
    // Staffs use mana and shoot a specific projectile instead of using ammo. Item.DefaultToStaff takes care of that.
    public class AuraCounterSpelling : ReverieItem
    {
        public override long ReverieCost => 125000; // 500000 per second
        public override void SetStaticDefaults()
        {
            Item.staff[Type] = true; // This makes the useStyle animate as a staff instead of as a gun.
        }

        public override void SetDefaults()
        {
            // DefaultToStaff handles setting various Item values that magic staff weapons use.
            // Hover over DefaultToStaff in Visual Studio to read the documentation!
            Item.DefaultToStaff(ModContent.ProjectileType<AuraCounter>(), 4, 15, 52);
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.scale = 1f;
            Item.width = 33;
            Item.height = 33;

            // Customize the UseSound. DefaultToStaff sets UseSound to SoundID.Item43, but we want SoundID.Item20
            Item.UseSound = SoundID.Item20;

            // Set damage and knockBack
            Item.SetWeaponValues(108, 10, 234);

            // Set rarity and value
            Item.SetShopValues(ItemRarityColor.Yellow8, 250000);
            Item.masterOnly = true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.SpectreBar, 1);
            recipe.AddIngredient(ItemID.ShadowbeamStaff, 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}