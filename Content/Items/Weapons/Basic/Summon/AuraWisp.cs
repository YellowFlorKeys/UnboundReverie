using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Weapons.Basic.Summon
{
    // Resumen: Buff que mantiene vivo el minion; se actualiza para reiniciar su duración
    // mientras el minion existe, o se elimina si no.
    public class AuraWispBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;      // No se guarda al salir del mundo.
            Main.buffNoTimeDisplay[Type] = true; // No se muestra el tiempo restante.
        }

        public override void Update(Player player, ref int buffIndex)
        {
            // Cacheamos el tipo del minion para evitar llamadas redundantes.
            int minionType = ModContent.ProjectileType<AuraWispMinion>();
            if (player.ownedProjectileCounts[minionType] > 0)
            {
                player.buffTime[buffIndex] = 96000; // Reinicia la duración.
            }
            else
            {
                player.DelBuff(buffIndex); // Elimina el buff si no hay minion.
                buffIndex--;
            }
        }
    }

    // Resumen: Arma de invocación que convoca el minion AuraWisp.
    public class AuraWisp : ReverieItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.GamepadWholeScreenUseRange[Item.type] = true; // Permite apuntar en pantalla completa con gamepad.
            ItemID.Sets.LockOnIgnoresCollision[Item.type] = true;
            ItemID.Sets.StaffMinionSlotsRequired[Type] = 1f; // Ocupa 1 slot de invocación.
        }

        public override long ReverieCost => 500;

        public override void SetDefaults()
        {
            // Valores básicos del arma.
            Item.SetWeaponValues(7, 1, 25);
            Item.mana = 40;
            Item.width = 32;
            Item.height = 32;
            Item.useTime = 12;
            Item.useAnimation = 12;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.SetShopValues(ItemRarityColor.Blue1, 2000);
            Item.UseSound = SoundID.Item44;

            // Configuración para minions.
            Item.noMelee = true;
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.buffType = ModContent.BuffType<AuraWispBuff>(); // Buff que mantiene vivo el minion.
            // No se asigna buffTime para evitar mostrar una duración en el tooltip.
            Item.shoot = ModContent.ProjectileType<AuraWispMinion>(); // Proyectil que representa el minion.
        }

        // Posiciona el minion en la posición del cursor.
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            position = Main.MouseWorld;
        }

        // Invoca el minion manualmente, aplicando el buff y asignando el daño original.
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.AddBuff(Item.buffType, 2); // Aplica el buff para mantener el minion.

            Projectile proj = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, Main.myPlayer);
            proj.originalDamage = Item.damage;

            // Se evita que el juego invoque automáticamente el proyectil adicional.
            return false;
        }

        // Receta básica del arma.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Cloud, 1);
            recipe.AddIngredient(ItemID.GoldBar, 1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }

    // Resumen: Lógica del minion que persigue enemigos y se posiciona cerca del jugador.
    public class AuraWispMinion : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4; // Cantidad de frames en la hoja de sprites.
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true; // Permite el targeting con clic derecho.
            Main.projPet[Projectile.type] = true; // Marca el proyectil como mascota/minion.
            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true; // Permite su invocación/reemplazo.
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true; // Hace que el Cultista sea resistente.
        }

        public sealed override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 28;
            Projectile.tileCollide = false; // Permite atravesar tiles.

            // Configuración del minion.
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Projectile.minionSlots = 1f;
            Projectile.penetrate = -1;

            Projectile.light = 0.4f;
            Projectile.extraUpdates = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 45;
        }

        // Permite que el minion interactúe con elementos (ej. césped o macetas).
        public override bool? CanCutTiles() => true;

        // Habilita el daño por contacto.
        public override bool MinionContactDamage() => true;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];

            if (!CheckActive(owner))
                return;

            GeneralBehavior(owner, out Vector2 vectorToIdle, out float idleDistance);
            SearchForTargets(owner, out bool targetFound, out float targetDistance, out Vector2 targetCenter);
            Movement(targetFound, targetDistance, targetCenter, idleDistance, vectorToIdle);
            Visuals();
        }

        // Verifica si el minion debe mantenerse activo; de lo contrario, elimina el buff.
        private bool CheckActive(Player owner)
        {
            if (!owner.active || owner.dead)
            {
                owner.ClearBuff(ModContent.BuffType<AuraWispBuff>());
                return false;
            }

            if (owner.HasBuff(ModContent.BuffType<AuraWispBuff>()))
                Projectile.timeLeft = 2;

            return true;
        }

        // Calcula la posición idle (cerca del jugador) y ajusta la posición del minion para evitar superposición.
        private void GeneralBehavior(Player owner, out Vector2 vectorToIdle, out float idleDistance)
        {
            Vector2 idlePosition = owner.Center;
            idlePosition.Y -= 48f; // Posición idle: 3 tiles por encima del jugador.

            // Ajuste lateral según la posición del minion.
            float offsetX = (10 + Projectile.minionPos * 40) * -owner.direction;
            idlePosition.X += offsetX;

            vectorToIdle = idlePosition - Projectile.Center;
            idleDistance = vectorToIdle.Length();

            // Teletransporta el minion si se aleja demasiado del jugador.
            if (Main.myPlayer == owner.whoAmI && idleDistance > 2000f)
            {
                Projectile.position = idlePosition;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }

            // Corrige la superposición con otros minions.
            const float overlapSpeed = 0.04f;
            foreach (Projectile other in Main.ActiveProjectiles)
            {
                if (other.whoAmI != Projectile.whoAmI && other.owner == Projectile.owner &&
                    Math.Abs(Projectile.position.X - other.position.X) + Math.Abs(Projectile.position.Y - other.position.Y) < Projectile.width)
                {
                    Projectile.velocity.X += (Projectile.position.X < other.position.X) ? -overlapSpeed : overlapSpeed;
                    Projectile.velocity.Y += (Projectile.position.Y < other.position.Y) ? -overlapSpeed : overlapSpeed;
                }
            }
        }

        // Busca el objetivo más cercano usando targeting manual o detección automática.
        private void SearchForTargets(Player owner, out bool foundTarget, out float distanceToTarget, out Vector2 targetCenter)
        {
            distanceToTarget = 900f;
            targetCenter = Projectile.position;
            foundTarget = false;

            // Si el jugador marcó un objetivo, se utiliza ese.
            if (owner.HasMinionAttackTargetNPC)
            {
                NPC targetNpc = Main.npc[owner.MinionAttackTargetNPC];
                float distance = Vector2.Distance(targetNpc.Center, Projectile.Center);
                if (distance < 2000f)
                {
                    distanceToTarget = distance;
                    targetCenter = targetNpc.Center;
                    foundTarget = true;
                }
            }

            // Si no hay objetivo marcado, busca el NPC más cercano.
            if (!foundTarget)
            {
                foreach (NPC npc in Main.npc)
                {
                    if (npc.CanBeChasedBy() && (npc.damage > 0 || npc.lifeMax > 9))
                    {
                        float distance = Vector2.Distance(npc.Center, Projectile.Center);
                        bool isCloser = distance < distanceToTarget;
                        bool hasLineOfSight = Collision.CanHitLine(Projectile.position, Projectile.width, Projectile.height, npc.position, npc.width, npc.height);
                        bool nearWall = distance < 100f;

                        if (isCloser && (hasLineOfSight || nearWall))
                        {
                            distanceToTarget = distance;
                            targetCenter = npc.Center;
                            foundTarget = true;
                        }
                    }
                }
            }

            // Define la propiedad friendly según la existencia de un objetivo.
            Projectile.friendly = foundTarget;
        }

        // Controla el movimiento del minion: persigue al enemigo si lo hay o regresa al jugador.
        private void Movement(bool targetFound, float targetDistance, Vector2 targetCenter, float idleDistance, Vector2 vectorToIdle)
        {
            float speed, inertia;

            if (targetFound)
            {
                // Ataque: se mueve hacia el objetivo.
                speed = 12f;
                inertia = 20f;
                if (targetDistance > 40f)
                {
                    Vector2 direction = targetCenter - Projectile.Center;
                    direction.Normalize();
                    direction *= speed;
                    Projectile.velocity = (Projectile.velocity * (inertia - 1) + direction) / inertia;
                }
            }
            else
            {
                // Sin objetivo: regresa a la posición idle junto al jugador.
                if (idleDistance > 600f)
                {
                    speed = 18f;
                    inertia = 40f;
                }
                else
                {
                    speed = 4f;
                    inertia = 60f;
                }

                if (idleDistance > 20f)
                {
                    vectorToIdle.Normalize();
                    vectorToIdle *= speed;
                    Projectile.velocity = (Projectile.velocity * (inertia - 1) + vectorToIdle) / inertia;
                }
                else if (Projectile.velocity == Vector2.Zero)
                {
                    // Pequeño impulso en caso de inactividad.
                    Projectile.velocity = new Vector2(-0.15f, -0.05f);
                }
            }
        }

        // Actualiza la animación y los efectos visuales (rotación y luz) del minion.
        private void Visuals()
        {
            Projectile.rotation = Projectile.velocity.X * 0.05f; // Inclinación según la velocidad.

            // Ciclo de animación simple.
            const int frameSpeed = 5;
            if (++Projectile.frameCounter >= frameSpeed)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Projectile.type];
            }

            Lighting.AddLight(Projectile.Center, Color.SkyBlue.ToVector3() * 0.78f);
        }
    }
}
