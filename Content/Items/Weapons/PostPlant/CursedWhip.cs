using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Item;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Buffs.TagDamages;
using UnboundReverie.Content.Projectiles.Whips;

namespace UnboundReverie.Content.Items.Weapons.PostPlant
{
    public class CursedWhip : ReverieItem
    {

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(AuraTagDamage.TagDamagePercent);

        public override long ReverieCost => 70000;

        public override void SetDefaults()
        {
            // Call this method to quickly set some of the properties below.
            //Item.DefaultToWhip(ModContent.ProjectileType<AuraWhipProjectile>(), 20, 2, 4);

            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();

            Item.SetWeaponValues(180, 12, 150);

            Item.SetShopValues(ItemRarityColor.Yellow8, 250000);

            Item.shoot = ModContent.ProjectileType<CursedWhipProjectile>();
            Item.shootSpeed = 1;

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 45;
            Item.useAnimation = 45;
            Item.UseSound = SoundID.Item152;
            Item.channel = true; // This is used for the charging functionality. Remove it if your whip shouldn't be chargeable.
            Item.noMelee = true;
            Item.noUseGraphic = true;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.SpookyWood, 1);
            recipe.AddIngredient(ItemID.BeetleHusk, 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }

        // Makes the whip receive melee prefixes
        public override bool MeleePrefix()
        {
            return true;
        }
    }
}
