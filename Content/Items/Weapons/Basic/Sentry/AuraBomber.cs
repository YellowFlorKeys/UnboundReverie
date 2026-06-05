using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Projectiles.MagicBolts;

namespace UnboundReverie.Content.Items.Weapons.Basic.Sentry
{
    #region Buff de Sentry
    /// <summary>
    /// Buff que mantiene viva la sentry AuraWisp; se actualiza para reiniciar su duración mientras la sentry existe,
    /// o se elimina si no.
    /// </summary>
    public class AuraSentryBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;          // No se guarda al salir del mundo.
            Main.buffNoTimeDisplay[Type] = true;     // No se muestra el tiempo restante.
        }

        public override void Update(Player player, ref int buffIndex)
        {
            int sentryType = ModContent.ProjectileType<AuraMissile>();
            if (player.ownedProjectileCounts[sentryType] > 0)
            {
                player.buffTime[buffIndex] = 96000; // Reinicia la duración.
            }
            else
            {
                player.DelBuff(buffIndex); // Elimina el buff si no hay sentry.
                buffIndex--;
            }
        }
        public override string Texture => "UnboundReverie/Content/Projectiles/MagicBolts/WaterDrop";
    }
    #endregion

    #region Ítem de Invocación de Sentry
    /// <summary>
    /// Ítem de invocación que convoca la sentry AuraWisp.
    /// Basado en el arma de invocación original, pero en vez de invocar una torreta estacionaria,
    /// invoca una sentry que orbita alrededor del jugador y ataca a enemigos cercanos.
    /// </summary>
    public class AuraBomber : ReverieItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.GamepadWholeScreenUseRange[Item.type] = true; // Permite apuntar en pantalla completa con gamepad.
            ItemID.Sets.LockOnIgnoresCollision[Item.type] = true;
        }

        public override long ReverieCost => 550;

        public override void SetDefaults()
        {
            // Valores básicos del arma.
            Item.SetWeaponValues(6, 1, 20);
            Item.mana = 40;
            Item.width = 32;
            Item.height = 32;
            Item.useTime = 12;
            Item.useAnimation = 12;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.SetShopValues(ItemRarityColor.Blue1, 2000);
            Item.UseSound = SoundID.Item44;

            // Configuración para invocación.
            Item.noMelee = true;
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.buffType = ModContent.BuffType<AuraSentryBuff>(); // Buff que mantiene viva la sentry.
            // No se asigna buffTime para evitar mostrar una duración en el tooltip.
            Item.shoot = ModContent.ProjectileType<AuraMissile>(); // Proyectil que representa la sentry.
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

        // Receta básica del arma.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Cloud, 1);
            recipe.AddIngredient(ItemID.SilverBar, 1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
    #endregion

    #region Proyectil de la Sentry (Orbital)
    /// <summary>
    /// Lógica del proyectil que representa la sentry.
    /// Ahora, en lugar de ser estacionaria, orbita alrededor del jugador y ataca a enemigos cercanos.
    /// </summary>
    public class AuraMissile : ModProjectile
    {
        // Parámetros de órbita
        private const float RotationSpeed = 0.05f;      // Velocidad angular de rotación (radianes por tick)
        private const float OrbitRadius = 100f;         // Distancia desde el jugador para la órbita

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
            Projectile.timeLeft = Projectile.SentryLifeTime; // Tiempo de vida estándar de las sentries.
            Projectile.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Projectile.penetrate = -1;
            Projectile.light = 0.4f;
            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;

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

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            // Verificar que el jugador mantenga el buff correspondiente; de lo contrario, se elimina la sentry.
            if (!player.HasBuff(ModContent.BuffType<AuraSentryBuff>()))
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

            // --- Lógica de ataque ---
            // Se buscan enemigos dentro de un rango definido.
            const float detectionRange = 900f;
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

            // Si se detecta un enemigo, se ataca cada 40 ticks.
            if (target != null && Main.myPlayer == Projectile.owner)
            {
                if (Projectile.ai[0] % 40 == 0)
                {
                    // Calcula la dirección hacia el objetivo y dispara un proyectil auxiliar.
                    Vector2 direction = (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero);
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, direction * 11f, ModContent.ProjectileType<WaterDrop>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                }
                Projectile.ai[0]++; // Incrementa el temporizador de ataque.
            }
            else
            {
                // Sin objetivo, se incrementa el temporizador sin realizar ataques.
                Projectile.ai[0]++;
            }
        }

        // Las sentries generalmente no cortan tiles.
        public override bool? CanCutTiles() => false;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            // Calcula el centro de la textura para centrar el sprite.
            Vector2 origin = new Vector2(texture.Width * 0.5f, texture.Height * 0.5f);
            // Dibuja la sentry en su posición, aplicando rotación, escala y transparencia.
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, null, lightColor * Projectile.Opacity, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            // Se retorna false para evitar el dibujo automático.
            return false;
        }
    }
    #endregion
}
