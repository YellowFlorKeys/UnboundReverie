using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Accessories.Basic
{
    public class AuraSparkRuby : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 32;
            Item.value = 1000;
            Item.rare = ItemRarityID.Blue;
            Item.accessory = true;

            Item.defense = 2;
            Item.lifeRegen = 1;
            Item.masterOnly = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            Player.jumpSpeed += 3;
            player.runSlowdown += 0.2f;
            player.moveSpeed += 2f;
            player.pickSpeed -= 0.75f;

            player.lifeRegen += 1;
            player.manaRegen += 1;
            player.tileSpeed *= 10;

            player.autoReuseAllWeapons = true;

            player.GetDamage<ReverieDamageClass>() += 0.1f;
            player.GetAttackSpeed<ReverieDamageClass>() += 0.05f;
            player.GetCritChance<ReverieDamageClass>() += 0.09f;
            player.GetAttackSpeed<GenericDamageClass>() += 0.33f;

            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            modPlayer.MaxReverie2 += 1000;
            modPlayer.ReverieRegen += 2;

            player.buffImmune[BuffID.Confused] = true;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.DirtBlock, 9);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}
