using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Armor.PostPlant
{
    // The AutoloadEquip attribute automatically attaches an equip texture to this item.
    // Providing the EquipType.Body value here will result in TML expecting X_Arms.png, X_Body.png and X_FemaleBody.png sprite-sheet files to be placed next to the item's main texture.
    [AutoloadEquip(EquipType.Body)]
    public class NightmarePlate : ModItem
    {
        public static readonly float genericDamageMulti = 1.3f;
        public static readonly float reverieDamageMulti = 2.2f;
        public static readonly int maxMinionsUp = 3;
        public static readonly int maxTurrentsUp = 4;
        public static readonly int maxManaUp = 300;

        public static readonly object[] TooltipValues =
            {
            genericDamageMulti, reverieDamageMulti,
            maxMinionsUp, maxTurrentsUp, maxManaUp
        };

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(TooltipValues);

        public override void SetDefaults()
        {
            Item.width = 18; // Width of the item
            Item.height = 18; // Height of the item
            Item.value = Item.sellPrice(gold: 25); // How many coins the item is worth
            Item.rare = ItemRarityID.Yellow; // The rarity of the item
            Item.defense = 35; // The amount of defense the item will give when equipped
            Item.masterOnly = true;
        }

        public override void UpdateEquip(Player player)
        {
            //Immunities to damage and defense debuffs | tier Late Hardmode
            player.buffImmune[BuffID.OnFire] = true;
            player.buffImmune[BuffID.BrokenArmor] = true;
            player.buffImmune[BuffID.Suffocation] = true;
            player.buffImmune[BuffID.Poisoned] = true;
            player.buffImmune[BuffID.BloodButcherer] = true;
            player.buffImmune[BuffID.Starving] = true;
            player.buffImmune[BuffID.BoneJavelin] = true;
            player.buffImmune[BuffID.Cursed] = true;
            player.buffImmune[BuffID.TheTongue] = true;
            player.buffImmune[BuffID.CursedInferno] = true;
            player.buffImmune[BuffID.Ichor] = true;
            player.buffImmune[BuffID.Venom] = true;
            player.buffImmune[BuffID.Midas] = true;
            player.buffImmune[BuffID.Stinky] = true;
            player.buffImmune[BuffID.ShadowFlame] = true;
            player.buffImmune[BuffID.WitheredArmor] = true;

            player.buffImmune[BuffID.WitheredWeapon] = true;
            player.buffImmune[BuffID.Rabies] = true;
            player.buffImmune[BuffID.MoonLeech] = true;
            player.buffImmune[BuffID.Electrified] = true;

            player.buffImmune[BuffID.OnFire3] = true;
            player.buffImmune[BuffID.Frostburn2] = true;
            player.buffImmune[BuffID.TentacleSpike] = true;
            player.buffImmune[BuffID.Hunger] = true;

            player.statManaMax2 += maxManaUp; // Increase how many mana points the player can have
            player.maxMinions += maxMinionsUp; // Increase how many minions the player can have
            player.maxTurrets += maxTurrentsUp; // Increase how many turrets the player can have

            player.GetDamage<GenericDamageClass>() *= genericDamageMulti;
            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            player.GetDamage<ReverieDamageClass>() *= reverieDamageMulti;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.BeetleHusk, 1);
            recipe.AddIngredient(ItemID.ChlorophyteBar, 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}
