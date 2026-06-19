using Steamworks;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Armor.PreSkeletron
{
    // The AutoloadEquip attribute automatically attaches an equip texture to this item.
    // Providing the EquipType.Body value here will result in TML expecting X_Arms.png, X_Body.png and X_FemaleBody.png sprite-sheet files to be placed next to the item's main texture.
    [AutoloadEquip(EquipType.Body)]
    public class AuraPlate : ModItem
    {
        public static readonly float genericPercentDamageUp = 10f;
        public static readonly float reveriePercentDamageUp = 20f;
        public static readonly int maxMinionsUp = 1;
        public static readonly int maxTurrentsUp = 1;
        public static readonly int maxManaUp = 50;

        public static readonly object[] TooltipValues =
            {
            genericPercentDamageUp, reveriePercentDamageUp,
            maxMinionsUp, maxTurrentsUp, maxManaUp
        };

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(TooltipValues);

        public override void SetDefaults()
        {
            Item.width = 18; // Width of the item
            Item.height = 18; // Height of the item
            Item.value = Item.sellPrice(gold: 2); // How many coins the item is worth
            Item.rare = ItemRarityID.Green; // The rarity of the item
            Item.defense = 11; // The amount of defense the item will give when equipped
            Item.masterOnly = true;
        }

        public override void UpdateEquip(Player player)
        {
            //Immunities to damage and defense debuffs | tier preHard
            player.buffImmune[BuffID.OnFire] = true;
            player.buffImmune[BuffID.BrokenArmor] = true;
            player.buffImmune[BuffID.Suffocation] = true;
            player.buffImmune[BuffID.Poisoned] = true;
            player.buffImmune[BuffID.Rabies] = true;



            player.statManaMax2 += maxManaUp; // Increase how many mana points the player can have
            player.maxTurrets += maxTurrentsUp; // Increase how many turrets the player can have
            player.maxMinions += maxMinionsUp; // Increase how many minions the player can have

            player.GetDamage<GenericDamageClass>() += genericPercentDamageUp / 100f;
            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            player.GetDamage<ReverieDamageClass>() += reveriePercentDamageUp / 100f;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.ShadowScale, 1);
            recipe.AddIngredient(ItemID.HellstoneBar, 1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
