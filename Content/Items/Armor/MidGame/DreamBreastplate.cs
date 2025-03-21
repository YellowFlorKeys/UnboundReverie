using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Armor.MidGame
{
    // The AutoloadEquip attribute automatically attaches an equip texture to this item.
    // Providing the EquipType.Body value here will result in TML expecting X_Arms.png, X_Body.png and X_FemaleBody.png sprite-sheet files to be placed next to the item's main texture.
    [AutoloadEquip(EquipType.Body)]
    public class DreamBreastplate : ModItem
    {
        public static readonly int MaxManaIncrease = 200;
        public static readonly int MaxMinionIncrease = 4;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(MaxManaIncrease, MaxMinionIncrease);

        public override void SetDefaults()
        {
            Item.width = 18; // Width of the item
            Item.height = 18; // Height of the item
            Item.value = Item.sellPrice(gold: 10); // How many coins the item is worth
            Item.rare = ItemRarityID.Pink; // The rarity of the item
            Item.defense = 21; // The amount of defense the item will give when equipped
            Item.masterOnly = true;
        }

        public override void UpdateEquip(Player player)
        {
            //Immunities to damage and defense debuffs | tier Hardmode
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
            player.buffImmune[BuffID.OnFire3] = true;
            player.buffImmune[BuffID.Frostburn2] = true;
            player.buffImmune[BuffID.TentacleSpike] = true;
            player.buffImmune[BuffID.Hunger] = true;
            player.buffImmune[BuffID.Rabies] = true;
            player.buffImmune[BuffID.WitheredWeapon] = true;

            player.statManaMax2 += MaxManaIncrease; // Increase how many mana points the player can have
            player.maxMinions += MaxMinionIncrease; // Increase how many minions the player can have

            player.GetDamage<GenericDamageClass>() += 0.22f;
            var modPlayer = player.GetModPlayer<ReveriePlayer>();
            player.GetDamage<ReverieDamageClass>() += 0.22f;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.SoulofLight, 1);
            recipe.AddIngredient(ItemID.SoulofNight, 1);
            recipe.AddIngredient(ItemID.OrichalcumBar, 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}
