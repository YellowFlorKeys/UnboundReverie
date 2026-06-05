using UnboundReverie.Content.Dusts;
//using ExampleMod.Content.EmoteBubbles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;
using System.Collections.Generic;
using Terraria.Localization;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Globals;

namespace UnboundReverie.Content.Items.Tools.PickaxesAxes
{
    public class OneiricFirePickaxe : ReverieItem
    {
        public static LocalizedText UsesXReverieText { get; private set; }

        public override void SetStaticDefaults()
        {
            UsesXReverieText = this.GetLocalization("UsesXReverie");
        }
        public override long ReverieCost => 150; // Add our custom resource cost
        public override void SetDefaults()
        {
            Item.damage = 69;
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.width = 40;
            Item.height = 40;
            Item.useTime = 2;
            Item.useAnimation = 2;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 8;
            Item.value = Item.buyPrice(gold: 70); // Buy this item for one gold - change gold to any coin and change the value to any number <= 100
            Item.rare = ItemRarityID.Yellow;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.scale = 1.1f;

            Item.pick = 209; // How strong the pickaxe is, see https://terraria.wiki.gg/wiki/Pickaxe_power for a list of common values
            Item.axe = 120;
            Item.attackSpeedOnlyAffectsWeaponAnimation = true; // Melee speed affects how fast the tool swings for damage purposes, but not how fast it can dig

            Item.GetGlobalItem<RadialPick>().MiningRadius = 4;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            tooltips.Add(new TooltipLine(Mod, "ReverieCost", UsesXReverieText.Format(ReverieCost)));
        }

        // Make sure you can't use the item if you don't have enough resource
        public override bool CanUseItem(Player player)
        {
            var ReveriePlayer = player.GetModPlayer<ReveriePlayer>();

            return ReveriePlayer.Reverie >= ReverieCost;
        }

        // Reduce resource on use
        public override bool? UseItem(Player player)
        {
            var ReveriePlayer = player.GetModPlayer<ReveriePlayer>();

            ReveriePlayer.Reverie -= ReverieCost;

            return true;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(10))
            {
                Dust.NewDust(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height, ModContent.DustType<CustomDust>());
            }
        }
        public override bool MeleePrefix()
        {
            return true;
        }

        /*public override void UseAnimation(Player player)
        {
            // Randomly causes the player to use Example Pickaxe Emote when using the item
            if (Main.myPlayer == player.whoAmI && player.ItemTimeIsZero && Main.rand.NextBool(60))
            {
                EmoteBubble.MakePlayerEmote(player, ---());
            }
        }*/

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.ChlorophyteBar, 1);
            recipe.AddIngredient(ItemID.HallowedBar, 1);
            recipe.AddIngredient(ItemID.CursedFlame, 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}

