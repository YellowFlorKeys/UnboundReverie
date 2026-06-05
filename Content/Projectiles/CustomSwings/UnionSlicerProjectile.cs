using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Projectiles.CustomSwings
{
    /// <summary>
    /// UnionSlicerProjectile es un ejemplo de espada con un tajo personalizado usando un proyectil sostenido.
    /// Es útil para crear armas cuerpo a cuerpo con comportamientos de tajo complejos.
    /// Nota: Este proyectil cubre solo dos tajes relativamente simples; el resto queda a tu criterio.
    /// Además de la animación personalizada, el código de colisión en Colliding es muy importante para esta arma.
    /// </summary>
    public class UnionSlicerProjectile : ModProjectile
    {
        #region Constantes de Configuración del Tajo

        // Definimos algunas constantes que determinan el rango angular del tajo de la espada.
        // Se usan multiplicadores para facilitar ajustes visuales.
        private const float SWINGRANGE = 0.75f * (float)Math.PI; // Ángulo que cubre un tajo normal (540°)
        private const float FIRSTHALFSWING = 0.1f; // Porcentaje del tajo que ocurre antes de alcanzar el ángulo objetivo (en relación a swingRange)
        private const float SPINRANGE = 1.65f * (float)Math.PI; // Ángulo que cubre un tajo giratorio (1080°)
        private const float WINDUP = 0.8f; // Cuánto retrocede la mano del jugador al iniciar el tajo (en relación a swingRange)
        private const float UNWIND = 0.16f; // Punto en el que la espada empieza a desaparecer
        private const float SPINTIME = 1.8f; // Factor de duración extra para el tajo giratorio respecto a un tajo normal

        #endregion

        #region Enumerados de Ataque y Fase

        // Enumerado que indica qué tipo de ataque se está realizando.
        private enum AttackType
        {
            // Swing: tajo normal que puede apuntarse ligeramente; recorre el ciclo completo de animación.
            Swing,
            // Spin: tajo que gira completamente; es más lento y aplica más retroceso.
            Spin,
        }

        // Enumerado que indica la etapa del ataque en ejecución.
        private enum AttackStage
        {
            Prepare,   // Preparación del tajo (windup)
            Execute,   // Ejecución del tajo
            Unwind     // Desenrollado: fase en la que la espada desaparece
        }

        #endregion

        #region Propiedades y Variables de Estado

        // Propiedad para el tipo de ataque actual (envuelta en Projectile.ai[0])
        private AttackType CurrentAttack
        {
            get => (AttackType)Projectile.ai[0];
            set => Projectile.ai[0] = (float)value;
        }

        // Propiedad para la etapa actual del ataque (envuelta en Projectile.localAI[0])
        private AttackStage CurrentStage
        {
            get => (AttackStage)Projectile.localAI[0];
            set
            {
                Projectile.localAI[0] = (float)value;
                Timer = 0; // Reinicia el temporizador al cambiar de etapa
            }
        }

        // Variables de seguimiento durante la ejecución (almacenadas en ai y localAI)
        private ref float InitialAngle => ref Projectile.ai[1]; // Ángulo inicial apuntado (con restricciones)
        private ref float Timer => ref Projectile.ai[2];          // Temporizador para controlar el progreso en cada etapa
        private ref float Progress => ref Projectile.localAI[1];    // Posición de la espada relativa al ángulo inicial
        private ref float Size => ref Projectile.localAI[2];        // Tamaño (escala) de la espada

        // Funciones de tiempo para cada etapa, considerando la velocidad de ataque cuerpo a cuerpo.
        // Puedes modificarlas según las necesidades de tu proyectil.
        private float prepTime => 0.4f / Owner.GetTotalAttackSpeed(Projectile.DamageType);
        private float execTime => 60f / Owner.GetTotalAttackSpeed(Projectile.DamageType);
        private float hideTime => 0.8f / Owner.GetTotalAttackSpeed(Projectile.DamageType);

        // Se usará la textura del item como textura del proyectil.
        public override string Texture => "UnboundReverie/Content/Items/Weapons/Composite/UnionSlicer";

        // Propiedad para obtener al jugador propietario del proyectil.
        private Player Owner => Main.player[Projectile.owner];

        #endregion

        #region Configuración Inicial

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 12; // La longitud de los dibujos anteriores a ser guardados
            ProjectileID.Sets.TrailingMode[Projectile.type] = 4; // El modo de guardado para las imágenes residuales
            // Indica que el proyectil sostenido no usa el offset vertical de la imagen del jugador.
            ProjectileID.Sets.HeldProjDoesNotUsePlayerGfxOffY[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 47;  // Ancho del hitbox del proyectil
            Projectile.height = 47; // Alto del hitbox del proyectil
            Projectile.friendly = true; // El proyectil golpea a los enemigos
            Projectile.timeLeft = 10000; // Tiempo de vida del proyectil
            Projectile.penetrate = -1; // El proyectil penetra infinitamente
            Projectile.tileCollide = false; // El proyectil no colisiona con tiles


            Projectile.ownerHitCheck = false; // Verifica que el propietario tenga línea de vista al objetivo. Hito Pesadilla: ignora línea de visión
            Projectile.DamageType = ModContent.GetInstance<ReverieDamageClass>(); // El proyectil se considera daño de tipo Ensueño
            //Projectile.scale = 9f; // Multiplicador de tamaño del proyectil

            // Tier compuesto
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 1;
            Projectile.alpha = 235;
            Projectile.scale = 1.3f; // Multiplicador del tamaño del proyectil

        }

        // Al aparecer, se determina la dirección y el ángulo inicial según la posición del mouse.
        public override void OnSpawn(IEntitySource source)
        {
            Projectile.spriteDirection = Main.MouseWorld.X > Owner.MountedCenter.X ? 1 : -1;
            float targetAngle = (Main.MouseWorld - Owner.MountedCenter).ToRotation();

            if (CurrentAttack == AttackType.Spin)
            {
                // Para el tajo giratorio, el ángulo inicial se designa según la dirección del golpe.
                InitialAngle = (float)(-Math.PI / 2 - Math.PI * 1 / 3 * Projectile.spriteDirection);
            }
            else
            {
                if (Projectile.spriteDirection == 1)
                {
                    // Limitamos el rango de ángulos posibles para evitar que se vea ridículo.
                    targetAngle = MathHelper.Clamp(targetAngle, (float)-Math.PI / 3, (float)Math.PI / 6);
                }
                else
                {
                    if (targetAngle < 0)
                    {
                        // Se suma 2π para que el rango sea continuo y facilitar cálculos.
                        targetAngle += 2 * (float)Math.PI;
                    }
                    targetAngle = MathHelper.Clamp(targetAngle, (float)Math.PI * 5 / 6, (float)Math.PI * 4 / 3);
                }
                // Calcula el ángulo inicial restándole una fracción del rango de tajo.
                InitialAngle = targetAngle - FIRSTHALFSWING * SWINGRANGE * Projectile.spriteDirection;
            }
        }

        // Se sincroniza manualmente Projectile.spriteDirection ya que no se sincroniza automáticamente.
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((sbyte)Projectile.spriteDirection);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Projectile.spriteDirection = reader.ReadSByte();
        }

        #endregion

        #region Lógica del AI y Fases del Ataque
        public override void AI()
        {
            // Extiende la animación de uso hasta que se termine el proyectil.
            Owner.itemAnimation = 7;
            Owner.itemTime = 7;

            // Si el jugador muere, pierde items o queda incapacitado, se elimina el proyectil.
            if (!Owner.active || Owner.dead || Owner.noItems || Owner.CCed)
            {
                Projectile.Kill();
                return;
            }

            // Selecciona la función de AI según la etapa actual del ataque.
            switch (CurrentStage)
            {
                case AttackStage.Prepare:
                    PrepareStrike();
                    break;
                case AttackStage.Execute:
                    ExecuteStrike();
                    break;
                default:
                    UnwindStrike();
                    break;
            }

            // Actualiza la posición de la espada (proyectil) y del brazo del jugador.
            SetSwordPosition();

            // Incrementa el temporizador para la etapa actual.
            Timer++;
        }

        #endregion

        #region Dibujo y Colisiones

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;

            // Calcula el origen (mango) de la espada en función de la orientación y el ángulo de la imagen.
            Vector2 origin;
            float rotationOffset;
            SpriteEffects effects;

            if (Projectile.spriteDirection > 0)
            {
                origin = new Vector2(0, Projectile.height);
                rotationOffset = MathHelper.ToRadians(45f);
                effects = SpriteEffects.None;
            }
            else
            {
                origin = new Vector2(Projectile.width, Projectile.height);
                rotationOffset = MathHelper.ToRadians(135f);
                effects = SpriteEffects.FlipHorizontally;
            }
            for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
            {
                Vector2 drawPos = (Projectile.oldPos[k] - Main.screenPosition) + origin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(lightColor) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color, Projectile.rotation + rotationOffset, origin, Projectile.scale, effects, 0);
            }
            //Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, default, lightColor * Projectile.Opacity, Projectile.rotation + rotationOffset, origin, Projectile.scale, effects, 0);

            // Al dibujar manualmente evitamos el dibujo automático.
            return false;
        }

        // Se utiliza para detectar colisiones con enemigos usando una línea que representa el tajo.
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 start = Owner.MountedCenter;
            // Calcula el final de la línea basándose en la rotación, la longitud del proyectil y su escala.
            Vector2 end = start + Projectile.rotation.ToRotationVector2() * (Projectile.Size.Length() * Projectile.scale);
            float collisionPoint = 0f;
            // Se usa CheckAABBvLineCollision para verificar si el hitbox del objetivo interseca la línea.
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), start, end, 15f * Projectile.scale, ref collisionPoint);
        }

        // Realiza una comprobación similar para cortar tiles.
        public override void CutTiles()
        {
            Vector2 start = Owner.MountedCenter;
            Vector2 end = start + Projectile.rotation.ToRotationVector2() * (Projectile.Size.Length() * Projectile.scale);
            Utils.PlotTileLine(start, end, 15 * Projectile.scale, DelegateMethods.CutTiles);
        }

        // Permite que el proyectil solo cause daño en las fases de ejecución y desenrollado.
        public override bool? CanDamage()
        {
            if (CurrentStage == AttackStage.Prepare)
                return false;
            return base.CanDamage();
        }

        // Modifica el golpe a los NPC para ajustar el retroceso.
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            // Hace que el retroceso se dirija en sentido opuesto al jugador.
            modifiers.HitDirectionOverride = target.position.X > Owner.MountedCenter.X ? 1 : -1;

            // Si el ataque es de tipo Spin, aumenta ligeramente el retroceso.
            if (CurrentAttack == AttackType.Spin)
                modifiers.Knockback *= 1.5f;
        }

        #endregion

        #region Posición de la Espada y Actualización del Brazo

        // Establece la posición del proyectil (espada) y la posición del brazo del jugador.
        public void SetSwordPosition()
        {
            // Se actualiza la rotación del proyectil sumando el progreso (ángulo de avance) al ángulo inicial.
            Projectile.rotation = InitialAngle + Projectile.spriteDirection * Progress;

            // Se usa SetCompositeArmFront para ajustar la rotación del brazo delantero (con un offset de 90°).
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation - MathHelper.ToRadians(90f));
            // Se obtiene la posición de la mano frontal del jugador.
            Vector2 armPosition = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, Projectile.rotation - ((float)Math.PI / 2));
            armPosition.Y += Owner.gfxOffY;
            Projectile.Center = armPosition; // Posiciona el proyectil en la mano.
            // Ajusta la escala del proyectil tomando en cuenta modificadores del jugador.
            Projectile.scale = Size * 4.5f * Owner.GetAdjustedItemScale(Owner.HeldItem);

            // Se asigna el proyectil sostenido al jugador.
            Owner.heldProj = Projectile.whoAmI;
        }

        #endregion

        #region Funciones de las Fases del Ataque

        // Función para la fase de preparación: saca la espada.
        private void PrepareStrike()
        {
            // Calcula el progreso de la rotación en función del tiempo de preparación.
            Progress = WINDUP * SWINGRANGE * (1f - Timer / prepTime);
            // La espada incrementa su tamaño suavemente hasta llegar a su tamaño máximo.
            Size = MathHelper.SmoothStep(0, 1, Timer / prepTime);

            if (Timer >= prepTime)
            {
                SoundEngine.PlaySound(SoundID.Item1); // Reproduce un sonido de espada (se retrasa para evitar reproducirlo al spawnear)
                CurrentStage = AttackStage.Execute; // Pasa a la fase de ejecución
            }
        }

        // Función para la fase de ejecución del tajo.
        private void ExecuteStrike()
        {
            if (CurrentAttack == AttackType.Swing)
            {
                // Calcula el progreso del tajo normal usando interpolación suave.
                Progress = MathHelper.SmoothStep(0, SWINGRANGE, (1f - UNWIND) * Timer / execTime);

                if (Timer >= execTime)
                {
                    CurrentStage = AttackStage.Unwind;
                }
            }
            else
            {
                // Para el ataque giratorio, se calcula el progreso sobre un rango mayor.
                Progress = MathHelper.SmoothStep(0, SPINRANGE, (1f - UNWIND / 2) * Timer / (execTime * SPINTIME));

                // Al alcanzar cierto tiempo, se reproduce de nuevo el sonido y se reinicia la inmunidad a golpes.
                if (Timer == (int)(execTime * SPINTIME * 3 / 4))
                {
                    SoundEngine.PlaySound(SoundID.Item1);
                }

                if (Timer >= execTime * SPINTIME)
                {
                    CurrentStage = AttackStage.Unwind;
                }
            }
        }

        // Función para la fase de desenrollado, donde la espada se oculta.
        private void UnwindStrike()
        {
            if (CurrentAttack == AttackType.Swing)
            {
                Progress = MathHelper.SmoothStep(0, SWINGRANGE, 1f - UNWIND + UNWIND * Timer / hideTime);
                // La espada disminuye de tamaño suavemente para dar una animación de desaparición.
                Size = 1f - MathHelper.SmoothStep(0, 1, Timer / hideTime);

                if (Timer >= hideTime)
                {
                    Projectile.Kill();
                }
            }
            else
            {
                Progress = MathHelper.SmoothStep(0, SPINRANGE, 1f - UNWIND / 2 + UNWIND / 2 * Timer / (hideTime * SPINTIME / 2));
                Size = 1f - MathHelper.SmoothStep(0, 1, Timer / (hideTime * SPINTIME / 2));

                if (Timer >= hideTime * SPINTIME / 2)
                {
                    Projectile.Kill();
                }
            }
        }

        #endregion
    }
}
