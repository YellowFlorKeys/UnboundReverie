using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.CurtainRounds;

namespace UnboundReverie.Content.Items.Weapons.MidGame
{
    /// <summary>
    /// Bullet Heaven-like line of staves
    /// </summary>
    public class DreamCloud : ReverieItem
    {
        public override long ReverieCost => 60000; //90000 per s
        public override void SetStaticDefaults()
        {
            Item.staff[Type] = true; // This makes the useStyle animate as a staff instead of as a gun.
        }

        public override void SetDefaults()
        {
            // Regular item properties
            Item.width = 31;
            Item.height = 31;

            Item.shoot = ModContent.ProjectileType<DreamRaindrop>(); // This is the projectile
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;

            Item.autoReuse = true;
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.scale = 1f;

            // Customize the UseSound.
            Item.UseSound = SoundID.Item20;

            // Set damage and knockBack, crit, and other weapon properties
            Item.SetWeaponValues(19, 4, 130);
            Item.shootSpeed = 2;
            Item.useAnimation = 40;
            Item.useTime = 40;
            Item.mana = 60;

            // Set rarity and value
            Item.SetShopValues(ItemRarityColor.Pink5, 60000);
            Item.masterOnly = true;
        }

        /// <summary>
        /// Genera proyectiles alrededor del origen. El patrón rota progresivamente alrededor de su eje,
        /// mientras cada proyectil puede curvar su trayectoria individualmente.
        /// </summary>
        /// <param name="player"></param>
        /// <param name="source"></param>
        /// <param name="position"></param>
        /// <param name="velocity"></param>
        /// <param name="type"></param>
        /// <param name="damage"></param>
        /// <param name="knockback"></param>
        /// <returns></returns>

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            float numberProjectiles = 12 + Main.rand.Next(4)*2; // 12 to 18 shots
            // float rotation = (player.miscCounter % 50) * (MathHelper.Pi / 49); // Acumula rotación tras disparado el arma para un efecto espiral, va desde 0pi hasta pi y luego se reinicia a 0pi
            float mainPatternSpeed = velocity.Length();
            float sndPatternSpeed = mainPatternSpeed * 0.5f;
            /*position = Vector2.Lerp(
                        player.Center,
                        Main.MouseWorld,
                        0.333f
                        );*/

            Vector2 direction = (Main.MouseWorld - position).SafeNormalize(Vector2.UnitY);
            Vector2 perpDirection = new Vector2(-direction.Y, direction.X); // Perpendicular direction
            float spacing = 75f;

            /*perpDirection = perpDirection.RotatedBy(rotation);
            direction = direction.RotatedBy(rotation);*/

            int patternCount = (int)(numberProjectiles / 2); // Número de proyectiles por patrón
            for (int i = 0; i < patternCount; i++)
            {
                float offset = i - (patternCount - 1) / 2f;
                Vector2 spawnPosition = position + perpDirection * spacing * offset;
                Vector2 spawnVelocity = direction * mainPatternSpeed;

                //Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.TwoPi * i / numberProjectiles).RotatedBy(rotation, position); // Watch out for dividing by 0 if there is only 1 projectile. Añade la dirección perpendicular
                Projectile.NewProjectile(source, spawnPosition, spawnVelocity, type, damage, knockback, player.whoAmI);
            }

            for (int i = 0; i < patternCount; i++) // patrón secundario, con velocidad reducida y desplazamiento hacia el lado opuesto con i+1 para que no se superponga con el patrón principal
            {
                float offset = i - (patternCount - 1) / 2f;
                Vector2 spawnPosition = position + perpDirection * spacing * (offset + 0.5f);
                Vector2 spawnVelocity = direction * sndPatternSpeed;
                //Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.TwoPi * i / numberProjectiles).RotatedBy(rotation, position);
                Projectile.NewProjectile(source, spawnPosition, spawnVelocity, type, damage, knockback, player.whoAmI);
            }

           

            return false; // return false to stop vanilla from calling Projectile.NewProjectile.
        }

        // Cambiar la posición y velocidad del disparo para que salga desde arriba del jugador y hacia el mouse
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            
            position = Main.MouseWorld + new Vector2(0, -Main.screenHeight/2);
            velocity = Vector2.Normalize(Main.MouseWorld - position) * Item.shootSpeed;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.SoulofFlight, 1);
            recipe.AddIngredient(ItemID.SoulofLight, 1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}