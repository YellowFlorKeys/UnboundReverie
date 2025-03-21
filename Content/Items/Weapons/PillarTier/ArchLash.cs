using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Item;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Buffs.TagDamages;
using UnboundReverie.Content.Projectiles.Whips;

namespace UnboundReverie.Content.Items.Weapons.PillarTier
{
    public class ArchLash : ReverieItem
    {

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ArchTagDamage.TagDamagePercent);

        public override long ReverieCost => 600000;

        public override void SetDefaults()
        {
            // Call this method to quickly set some of the properties below.
            //Item.DefaultToWhip(ModContent.ProjectileType<AuraWhipProjectile>(), 20, 2, 4);

            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();

            Item.SetWeaponValues(1200, 9, 225);

            Item.SetShopValues(ItemRarityColor.StrongRed10, 750000);

            Item.shoot = ModContent.ProjectileType<ArchLashProjectile>();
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
            recipe.AddIngredient(ItemID.FragmentStardust, 1);
            recipe.AddIngredient(ItemID.LunarBar, 1);
            recipe.AddTile(TileID.LunarCraftingStation);
            recipe.Register();
        }

        // Makes the whip receive melee prefixes
        public override bool MeleePrefix()
        {
            return true;
        }
    }
}
