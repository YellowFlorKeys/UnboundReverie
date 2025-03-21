using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Mounts.WesternPogoStickMount
{
    public class WesternPogoStick : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 30;
            Item.useTime = 9;
            Item.useAnimation = 9;
            Item.useStyle = ItemUseStyleID.Swing; // how the player's arm moves when using the item
            Item.value = Item.sellPrice(gold: 10);
            Item.rare = ItemRarityID.Pink;
            Item.UseSound = SoundID.Item79; // What sound should play when using the item
            Item.noMelee = false; // does this item do contact damage?
            Item.mountType = ModContent.MountType<WesternPogoStickMount>();

            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.SetWeaponValues(125, 33, 67);
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.SoulofFlight, 1);
            recipe.AddIngredient(ItemID.MythrilBar, 1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
