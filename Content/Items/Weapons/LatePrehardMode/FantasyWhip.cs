using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Buffs.TagDamages;
using UnboundReverie.Content.Projectiles.Whips;

namespace UnboundReverie.Content.Items.Weapons.LatePrehardMode
{
    public class FantasyWhip : ReverieItem
    {

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(FantasyTagDamage.TagDamagePercent);

        public override long ReverieCost => 11400; //28100 per s

        public override void SetDefaults()
        {
            // Call this method to quickly set some of the properties below.
            //Item.DefaultToWhip(ModContent.ProjectileType<AuraWhipProjectile>(), 20, 2, 4);

            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();

            Item.SetWeaponValues(112, 12, 46); // Sets the damage, knockback, and bonus critical strike chance of the weapon.

            Item.SetShopValues(ItemRarityColor.LightRed4, 40000);

            Item.shoot = ModContent.ProjectileType<FantasyWhipProjectile>();
            Item.shootSpeed = 1;

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 24; // 5/2 uses per s
            Item.useAnimation = 24;
            Item.UseSound = SoundID.Item152;
            Item.channel = true; // This is used for the charging functionality. Remove it if your whip shouldn't be chargeable.
            Item.noMelee = true;
            Item.noUseGraphic = true;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Bone, 1);
            recipe.AddIngredient(ItemID.RainCloud, 1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }

        // Makes the whip receive melee prefixes
        public override bool MeleePrefix()
        {
            return true;
        }
    }
}
