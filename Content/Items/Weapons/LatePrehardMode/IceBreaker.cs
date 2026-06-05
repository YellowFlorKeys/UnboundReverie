using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.CustomSwings;

namespace UnboundReverie.Content.Items.Weapons.LatePrehardMode
{
    public class IceBreaker : ReverieItem
    {
        public override long ReverieCost => 13800; //27600 per s

        // ExampleCustomSwingSword is an example of a sword with a custom swing using a held projectile
        // This is great if you want to make melee weapons with complex swing behavior

        public int attackType = 0; // keeps track of which attack it is
        public int comboExpireTimer = 0; // we want the attack pattern to reset if the weapon is not used for certain period of time

        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 38;
            Item.height = 38;
            Item.scale = 5.2f;
            Item.SetShopValues(ItemRarityColor.LightRed4, 40000);

            // Use Properties
            // Note that useTime and useAnimation for this item don't actually affect the behavior because the held projectile handles that. 
            // Each attack takes a different amount of time to execute
            // Conforming to the item useTime and useAnimation makes it much harder to design
            // It does, however, affect the item tooltip, so don't leave it out.
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;

            // Weapon Properties
            Item.autoReuse = true; // This determines whether the weapon has autoswing
            Item.SetWeaponValues(108, 8, 33); //The damage, knockback and crit rate of your sword. Dynamically adjusted in the projectile code.
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>(); // Deals custom damage
            Item.noMelee = true;  // This makes sure the item does not deal damage from the swinging animation
            Item.noUseGraphic = true; // This makes sure the item does not get shown when the player swings his hand
            Item.UseSound = SoundID.Item1;

            // Projectile Properties
            Item.shoot = ModContent.ProjectileType<IceBreakerProjectile>(); // The sword as a projectile
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // Using the shoot function, we override the swing projectile to set ai[0] (which attack it is)
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, Main.myPlayer, attackType);
            attackType = (attackType + 1) % 2; // Increment attackType to make sure next swing is different
            comboExpireTimer = 0; // Every time the weapon is used, we reset this so the combo does not expire
            return false; // return false to prevent original projectile from being shot
        }

        public override void UpdateInventory(Player player)
        {
            if (comboExpireTimer++ >= 120) // after 120 ticks (== 2 seconds) in inventory, reset the attack pattern
                attackType = 0;
        }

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
        /*public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            float adjustedItemScale = player.GetAdjustedItemScale(Item); // Get the melee scale of the player and item.
            Projectile.NewProjectile(source, player.MountedCenter, new Vector2(player.direction, 0f), type, damage, knockback, player.whoAmI, player.direction * player.gravDir, player.itemAnimationMax, adjustedItemScale);
            NetMessage.SendData(MessageID.PlayerControls, -1, -1, null, player.whoAmI); // Sync the changes in multiplayer.

            return base.Shoot(player, source, position, velocity, type, damage, knockback);
        }*/

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Bone, 1);
            recipe.AddIngredient(ItemID.IceBlock, 1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}

