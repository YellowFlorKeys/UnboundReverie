using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.Javelins;

namespace UnboundReverie.Content.Items.Weapons.Composite
{
    public class SynthesisLance : ReverieItem
    {

        public override long ReverieCost => 3600000; //7.48m per second

        public override void SetDefaults()
        {

            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();

            Item.SetWeaponValues(11000, 10, 350);

            Item.SetShopValues(ItemRarityColor.Purple11, 2000000);

            Item.shoot = ModContent.ProjectileType<SynthesisLanceProjectile>();
            Item.shootSpeed = 13;

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 29;
            Item.useAnimation = 29;
            Item.UseSound = SoundID.Item152;
            Item.noMelee = true;
            Item.noUseGraphic = true;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.MoonLordMasterTrophy, 1);
            recipe.AddIngredient(Mod, "AuraPike");
            recipe.AddIngredient(Mod, "MeteorLance");
            recipe.AddIngredient(Mod, "NukeHalberd");
            recipe.AddIngredient(Mod, "WesternLance");
            recipe.AddIngredient(Mod, "DreamPoon");
            recipe.AddIngredient(Mod, "NightHopeBastion");
            recipe.AddIngredient(Mod, "ArchPillar");
            recipe.Register();
        }

        // Makes the javelin receive melee prefixes
        public override bool MeleePrefix()
        {
            return true;
        }
    }
}

