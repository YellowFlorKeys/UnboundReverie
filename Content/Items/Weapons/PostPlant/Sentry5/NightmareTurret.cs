using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Items.Weapons.PreSkeletron.Summon2;
using UnboundReverie.Content.Projectiles.MagicBolts;

namespace UnboundReverie.Content.Items.Weapons.PostPlant.Sentry5
{
    #region Buff de Sentry
    /// <summary>
    /// Buff que mantiene viva la sentry; se actualiza para reiniciar su duración mientras la sentry exista,
    /// o se elimina si no.
    /// </summary>
    public class NightmareTurretBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;          // No se guarda al salir del mundo.
            Main.buffNoTimeDisplay[Type] = true;     // No se muestra el tiempo restante.
        }

        public override void Update(Player player, ref int buffIndex)
        {
            int sentryType = ModContent.ProjectileType<NightmareRetaliation>();
            if (player.ownedProjectileCounts[sentryType] > 0)
            {
                player.buffTime[buffIndex] = 135000; // Reinicia la duración.
            }
            else
            {
                player.DelBuff(buffIndex); // Elimina el buff si no hay sentry.
                buffIndex--;
            }
        }
        public override string Texture => "UnboundReverie/Content/Projectiles/MagicBolts/AuraCounter";
    }
    #endregion

    #region Ítem de Invocación de Sentry
    /// <summary>
    /// Ítem de invocación que convoca la sentry AuraWisp.
    /// En lugar de invocar una torreta estática, invoca una sentry que orbita alrededor del jugador y ataca a enemigos cercanos.
    /// </summary>
    public class NightmareTurret : ReverieItem
    {
        public override void SetStaticDefaults()
        {
            // Permite apuntar en pantalla completa con gamepad y omite colisiones en el lock-on.
            ItemID.Sets.GamepadWholeScreenUseRange[Item.type] = true;
            ItemID.Sets.LockOnIgnoresCollision[Item.type] = true;

            ItemID.Sets.StaffMinionSlotsRequired[Item.type] = 2;
            // Ocupa n slot de invocación.
        }

        // Estadísticas mejoradas:
        public override long ReverieCost => 63000; // Exige más Ensueño
        public override void SetDefaults()
        {
            // Aumento de poder en general.
            Item.SetWeaponValues(16, 15, 125); // Daño, retroceso y tasa crítica
            Item.mana = 105;
            Item.width = 32;
            Item.height = 32;
            Item.useTime = 5;
            Item.useAnimation = 5;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.SetShopValues(ItemRarityColor.Yellow8, 50000); // Mayor costo y rareza.
            Item.UseSound = SoundID.Item44;

            // Configuración para invocación.
            Item.noMelee = true;
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.buffType = ModContent.BuffType<NightmareTurretBuff>(); // Buff que mantiene viva la sentry.
            // No se asigna buffTime para evitar mostrar una duración en el tooltip.
            Item.shoot = ModContent.ProjectileType<NightmareRetaliation>(); // Proyectil que representa la sentry.
        }

        // Posiciona la sentry en la posición del cursor al invocarla.
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            position = Main.MouseWorld;
        }

        // Invoca la sentry aplicando el buff y asignando el daño original.
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.AddBuff(Item.buffType, 2); // Aplica el buff para mantener viva la sentry.
            Projectile proj = Projectile.NewProjectileDirect(source, position, Vector2.Zero, type, damage, knockback, Main.myPlayer);
            proj.originalDamage = Item.damage;
            return false;
        }

        public override bool CanUseItem(Player player)
        {
            if (player.ownedProjectileCounts[ModContent.ProjectileType<NightmareRetaliation>()] >= player.maxTurrets / 2)
                return false; // Consume 2 ranuras de invocación, así que limita a la mitad del máximo permitido.

            return base.CanUseItem(player);
        }

        // Receta: requiere derrotar a la Reina de Hielo y a al Árbol de Luto (por el uso de la reliquia y la madera tétrica)
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.IceQueenMasterTrophy, 1);
            recipe.AddIngredient(ItemID.SpookyWood, 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
    #endregion

    #region Proyectil de la Sentry (Orbital Mejorada)
    /// <summary>
    /// Lógica del proyectil que representa la sentry.
    /// Orbita alrededor del jugador y ataca a enemigos con mayor rango y frecuencia
    /// </summary>
    public class NightmareRetaliation : ModProjectile
    {
        // Parámetros de órbita
        private const float RotationSpeed = 0.15f;      // Velocidad angular de rotación (radianes por tick)
        private const float OrbitRadius = 150f;         // Distancia desde el jugador para la órbita

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4; // Cantidad de frames en la hoja de sprites.
            // Se marca este proyectil como sentry (y su sacrificio no afecta los slots de minion).
            ProjectileID.Sets.MinionSacrificable[Projectile.type] = false;
        }

        public sealed override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 28;
            Projectile.tileCollide = false; // La sentry no colisiona con tiles.
            Projectile.friendly = true;
            Projectile.sentry = true; // Marca el proyectil como sentry.
            Projectile.timeLeft = Projectile.SentryLifeTime*5; // Tiempo de vida de las sentries.
            Projectile.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Projectile.penetrate = -1;
            Projectile.light = 2f;
            Projectile.ignoreWater = true;
            Projectile.alpha = 222;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 2; // Menor cooldown local para mayor fluidez de ataque.
            Lighting.AddLight(Projectile.Center, Color.Purple.ToVector3() * 1.5f);

            // Inicializa el ángulo de órbita (se almacena en ai[1])
            if (Projectile.ai[1] == 0)
                Projectile.ai[1] = 0f;
        }

        public override void OnSpawn(IEntitySource source)
        {
            // Actualiza el contador de torretas del jugador al invocar la sentry.
            Player owner = Main.player[Projectile.owner];
            owner.UpdateMaxTurrets();
        }

        // Many projectiles fade in so that when they spawn they don't overlap the gun muzzle they appear from
        public void FadeInAndOut()
        {
            // If last less than 50 ticks — fade in, than more — fade out
            if (Projectile.ai[1] <= 50f)
            {
                // Fade in
                Projectile.alpha -= 100;
                // Cap alpha before timer reaches 50 ticks
                if (Projectile.alpha < 100)
                    Projectile.alpha = 100;

                return;
            }

            // Fade out
            Projectile.alpha += 100;
            // Cal alpha to the maximum 255(complete transparent)
            if (Projectile.alpha > 255)
                Projectile.alpha = 255;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            FadeInAndOut();

            // Si el jugador no está activo, se destruye el proyectil, excepto en caso de "último acto".
            if (!player.active)
            {
                Projectile.Kill();
                return;
            }
            // Permite que la sentry persista unos segundos tras la muerte del jugador (último acto vengativo).
            if (player.dead)
            {
                const float detectionRange = 1500f; // Más rango
                NPC target = null;
                float minDist = detectionRange;
                foreach (NPC npc in Main.npc)
                {
                    if (target.CanBeChasedBy() && (target.damage > 0 || target.lifeMax > 9) && Vector2.Distance(npc.Center, Projectile.Center) < minDist) // Añadir opción de descarte o eliminar característica | Debug: Feb. 3, 2026: soft crash/lock al morir vs Yharon confundido con Party Girl.
                                                                                                                                                          // Cambio hecho: reducir duración de proyectil y mantenerlo más igual a las Represalias de Sentry que no cuelgan el juego
                    {
                        minDist = Vector2.Distance(npc.Center, Projectile.Center);
                        target = npc;
                    }
                }
                if (Projectile.timeLeft < 300)
                    Projectile.timeLeft = 300; // Permanece 1 minuto extra
                // En estado de "último acto": venganza
                Projectile.localNPCHitCooldown = 1; // Golpea 60 veces por segundo o una por tick
                Projectile.velocity *= 1.1f; // Aumenta el movimiento.
                Projectile.extraUpdates = 5; // Aumenta actualizaciones adicionales.
                // Si se detecta un enemigo, ataca por cada tick.
                if (target != null && Main.myPlayer == Projectile.owner)
                {
                    if (Projectile.ai[0] % 2 == 0)
                    {
                        // Calcula la dirección hacia el objetivo y dispara el proyectil.
                        Vector2 direction = (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero);
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, direction * 75f, ModContent.ProjectileType<AuraCounter>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                    }
                }
                else
                {
                    Projectile.timeLeft -=1; // Reduce el tiempo de vida sin objetivo.
                }
            }
            else if (!player.HasBuff(ModContent.BuffType<NightmareTurretBuff>()))
            {
                Projectile.Kill();
                return;
            }

            // --- Movimiento orbital ---
            // Incrementa el ángulo de órbita almacenado en ai[1] para lograr una rotación continua.
            Projectile.ai[1] += RotationSpeed;
            float currentAngle = Projectile.ai[1];

            // Calcula el offset de la órbita usando coseno y seno, multiplicado por el radio definido.
            Vector2 orbitOffset = new Vector2((float)Math.Cos(currentAngle), (float)Math.Sin(currentAngle)) * OrbitRadius;

            // Posiciona el proyectil en la órbita alrededor del centro del jugador, centrando el sprite.
            Projectile.position = player.Center + orbitOffset - new Vector2(Projectile.width / 2f, Projectile.height / 2f);

            // Ajusta la rotación visual del sprite para que apunte en la dirección de la órbita.
            Projectile.rotation = currentAngle + MathHelper.PiOver2;

            // --- Lógica de ataque (solo si el jugador está vivo) ---
            if (!player.dead)
            {
                // Aumenta el rango de detección
                const float detectionRange = 1800f;
                NPC target = null;
                float minDist = detectionRange;
                foreach (NPC npc in Main.npc)
                {
                    if (npc.CanBeChasedBy() && (npc.damage > 0 || npc.lifeMax > 9) && Vector2.Distance(npc.Center, Projectile.Center) < minDist)
                    {
                        minDist = Vector2.Distance(npc.Center, Projectile.Center);
                        target = npc;
                    }
                }

                // Si se detecta un enemigo, ataca cada 30 ticks.
                if (target != null && Main.myPlayer == Projectile.owner)
                {
                    if (Projectile.ai[0] % 30 == 0)
                    {
                        // Calcula la dirección hacia el objetivo y dispara el proyectil WreckingBall.
                        Vector2 direction = (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero);
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, direction * 15f, ModContent.ProjectileType<AuraCounter>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                    }
                    Projectile.ai[0]++; // Incrementa el temporizador de ataque.
                }
                else
                {
                    // Sin objetivo, se incrementa el temporizador sin realizar ataques.
                    Projectile.ai[0]++;
                }
            }
        }

        // Las sentries generalmente no cortan tiles.
        public override bool? CanCutTiles() => false;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            // Calcula el centro de la textura para centrar el sprite.
            Vector2 origin = new (texture.Width * 0.5f, texture.Height * 0.5f);
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, null, lightColor * Projectile.Opacity, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            // Se retorna false para evitar el dibujo automático.
            return false;
        }
    }

    #endregion
}
