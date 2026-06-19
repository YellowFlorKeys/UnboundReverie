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

namespace UnboundReverie.Content.Items.Weapons.LatePrehardMode.Sentry3
{
    #region Buff de Sentry
    /// <summary>
    /// Buff que mantiene viva la sentry OrbitalWrecker; se actualiza para reiniciar su duración mientras la sentry exista,
    /// o se elimina si no.
    /// </summary>
    public class EasternGuardBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;          // No se guarda al salir del mundo.
            Main.buffNoTimeDisplay[Type] = true;     // No se muestra el tiempo restante.

        }

        public override void Update(Player player, ref int buffIndex)
        {
            int sentryType = ModContent.ProjectileType<EasternBolt>();
            if (player.ownedProjectileCounts[sentryType] > 0)
            {
                player.buffTime[buffIndex] = 112000; // Reinicia la duración.
            }
            else
            {
                player.DelBuff(buffIndex); // Elimina el buff si no hay sentry.
                buffIndex--;
            }
        }
        public override string Texture => "UnboundReverie/Content/Projectiles/MagicBolts/FlareBolt";
    }
    #endregion

    #region Ítem de Invocación de Sentry
    /// <summary>
    /// Ítem de invocación que convoca la sentry AuraWisp.
    /// En lugar de invocar una torreta estática, invoca una sentry que orbita alrededor del jugador y ataca a enemigos cercanos.
    /// </summary>
    public class EasternGuard : ReverieItem
    {
        public override void SetStaticDefaults()
        {
            // Permite apuntar en pantalla completa con gamepad y omite colisiones en el lock-on.
            ItemID.Sets.GamepadWholeScreenUseRange[Item.type] = true;
            ItemID.Sets.LockOnIgnoresCollision[Item.type] = true;

            ItemID.Sets.StaffMinionSlotsRequired[Type] = 2f; // Ocupa n slot de invocación.

        }

        // Estadísticas mejoradas:
        public override long ReverieCost => 9600; // Exige más Ensueño
        public override void SetDefaults()
        {
            // Aumento de poder en general.
            Item.SetWeaponValues(8, 5, 54);
            Item.mana = 80;
            Item.width = 32;
            Item.height = 32;
            Item.useTime = 10;
            Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.SetShopValues(ItemRarityColor.LightRed4, 40000); // Mayor costo y rareza.
            Item.UseSound = SoundID.Item44;

            // Configuración para invocación.
            Item.noMelee = true;
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.buffType = ModContent.BuffType<EasternGuardBuff>(); // Buff que mantiene viva la sentry.
            // No se asigna buffTime para evitar mostrar una duración en el tooltip.
            Item.shoot = ModContent.ProjectileType<EasternBolt>(); // Proyectil que representa la sentry.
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
            if (player.ownedProjectileCounts[ModContent.ProjectileType<EasternBolt>()] >= player.maxMinions / 2)
                return false; // Consume 2 ranuras de invocación, así que limita a la mitad del máximo permitido.

            return base.CanUseItem(player);
        }

        // Receta: requiere derrotar a Esqueletrón (por el uso del Hueso) y HellstoneBar.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Bone, 1);
            recipe.AddIngredient(ItemID.HellstoneBar, 1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
    #endregion

    #region Proyectil de la Sentry (Orbital Mejorada)
    /// <summary>
    /// Lógica del proyectil que representa la sentry.
    /// Orbita alrededor del jugador y ataca a enemigos con mayor rango y frecuencia
    /// </summary>
    public class EasternBolt : ModProjectile
    {
        // Parámetros de órbita
        private const float RotationSpeed = 0.08f;      // Velocidad angular de rotación (radianes por tick)
        private const float OrbitRadius = 120f;         // Distancia desde el jugador para la órbita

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
            Projectile.timeLeft = Projectile.SentryLifeTime*3; // Triple del tiempo de vida estándar de las sentries.
            Projectile.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Projectile.penetrate = -1;
            Projectile.light = 1f;
            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 8; // Menor cooldown local para mayor fluidez de ataque.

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

            // Si el jugador no está activo, se destruye el proyectil, excepto en caso de "último acto".
            if (!player.active)
            {
                Projectile.Kill();
                return;
            }
            // Permite que la sentry persista unos segundos tras la muerte del jugador (último acto heroico).
            if (player.dead)
            {
                if (Projectile.timeLeft < 300)
                    Projectile.timeLeft = 300; // Permanece 5 segundos extra
                // En estado de "último acto", se omite la búsqueda de objetivos y ataque.
            }
            else if (!player.HasBuff(ModContent.BuffType<EasternGuardBuff>()))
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
                const float detectionRange = 1560f;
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

                // Si se detecta un enemigo, ataca cada 33 ticks.
                if (target != null && Main.myPlayer == Projectile.owner)
                {
                    if (Projectile.ai[0] % 33 == 0)
                    {
                        // Calcula la dirección hacia el objetivo y dispara el proyectil WreckingBall.
                        Vector2 direction = (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero);
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, direction * 13f, ModContent.ProjectileType<FlareBolt>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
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
