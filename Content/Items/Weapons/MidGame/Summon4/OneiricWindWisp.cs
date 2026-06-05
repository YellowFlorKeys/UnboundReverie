using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;
using UnboundReverie.Content.Items.Weapons.PreSkeletron.Summon2;

namespace UnboundReverie.Content.Items.Weapons.MidGame.Summon4
{
    // Resumen: Buff que mantiene vivo el minion. Se reinicia la duración
    // si el minion existe o se elimina si no.
    public class OneiricWindWispBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;      // No se guarda al salir del mundo.
            Main.buffNoTimeDisplay[Type] = true; // No se muestra el tiempo restante.
        }

        public override void Update(Player player, ref int buffIndex)
        {
            int minionType = ModContent.ProjectileType<OneiricWindWispMinion>();
            if (player.ownedProjectileCounts[minionType] > 0)
            {
                player.buffTime[buffIndex] = 120000; // Reinicia la duración del buff.
            }
            else
            {
                player.DelBuff(buffIndex); // Elimina el buff si no existe el minion.
                buffIndex--;
            }
        }
    }

    // Resumen: Arma de invocación que convoca al minion ThunderSpirit.
    public class OneiricWindWisp : ReverieItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.GamepadWholeScreenUseRange[Item.type] = true; // Permite apuntar en pantalla completa con gamepad.
            ItemID.Sets.LockOnIgnoresCollision[Item.type] = true;
            ItemID.Sets.StaffMinionSlotsRequired[Type] = 2f; // Ocupa n slots de invocación.
        }

        public override long ReverieCost => 30000;

        public override void SetDefaults()
        {
            // Configuración básica del arma.
            Item.SetWeaponValues(18, 3, 80);
            Item.mana = 80;
            Item.width = 32;
            Item.height = 32;
            Item.useTime = 10;
            Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Swing; // Movimiento del brazo al usar el item.
            Item.SetShopValues(ItemRarityColor.Pink5, 60000);
            Item.UseSound = SoundID.Item44;

            // Configuración para minions.
            Item.noMelee = true;
            Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Item.buffType = ModContent.BuffType<OneiricWindWispBuff>(); // Buff que mantiene vivo el minion.
            // No se asigna buffTime para evitar mostrar duración en el tooltip.
            Item.shoot = ModContent.ProjectileType<OneiricWindWispMinion>(); // Proyectil que representa al minion.
        }

        // Posiciona el minion en el cursor.
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            position = Main.MouseWorld;
        }

        // Invoca el minion aplicando el buff y asignando el daño original.
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.AddBuff(Item.buffType, 2); // Aplica el buff para mantener vivo el minion.
            Projectile proj = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, Main.myPlayer);
            proj.originalDamage = Item.damage;
            return false; // Se evita que el juego invoque un proyectil extra.
        }

        public override bool CanUseItem(Player player)
        {
            if (player.ownedProjectileCounts[ModContent.ProjectileType<OneiricWindWispMinion>()] >= player.maxMinions / 2)
                return false; // Consume 2 ranuras de invocación, así que limita a la mitad del máximo permitido.

            return base.CanUseItem(player);
        }

        // Receta básica del arma.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.AncientBattleArmorMaterial, 1);
            recipe.AddIngredient(ItemID.MythrilBar, 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }

    // Resumen: Lógica del minion ThunderSpirit. Persigue enemigos en un rango,
    // se posiciona cerca del jugador y ataca al hacer contacto.
    public class OneiricWindWispMinion : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4; // Cantidad de frames en la hoja de sprites.
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true; // Permite el targeting manual.
            Main.projPet[Projectile.type] = true; // Marca el proyectil como minion.
            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true; // Permite su reemplazo.
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true; // Hace que el Cultista sea resistente.
        }

        public sealed override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 28;
            Projectile.tileCollide = false; // Permite atravesar tiles.

            // Configuración del minion.
            Projectile.friendly = true; // Permite daño por contacto.
            Projectile.minion = true;   // Declara el proyectil como minion.
            Projectile.DamageType = ModContent.GetInstance<ReverieDamageClass>();
            Projectile.minionSlots = 1f;
            Projectile.penetrate = -1; // No se despide al chocar.
            Projectile.light = 0.5f;
            Projectile.extraUpdates = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 25;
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
                owner.ClearBuff(ModContent.BuffType<OneiricWindWispBuff>());
                return false;
            }
            if (owner.HasBuff(ModContent.BuffType<OneiricWindWispBuff>()))
                Projectile.timeLeft = 2;
            return true;
        }

        // Calcula la posición "idle" cerca del jugador y corrige la superposición con otros minions.
        private void GeneralBehavior(Player owner, out Vector2 vectorToIdle, out float idleDistance)
        {
            Vector2 idlePos = owner.Center;
            idlePos.Y -= 48f; // Posición: 3 tiles arriba del jugador.
            float offsetX = (10 + Projectile.minionPos * 40) * -owner.direction;
            idlePos.X += offsetX; // Coloca el minion detrás del jugador.

            vectorToIdle = idlePos - Projectile.Center;
            idleDistance = vectorToIdle.Length();

            // Teletransporta al minion si se aleja demasiado.
            if (Main.myPlayer == owner.whoAmI && idleDistance > 2000f)
            {
                Projectile.position = idlePos;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }

            // Corrige la superposición con otros minions.
            const float overlapVelocity = 0.04f;
            foreach (Projectile other in Main.ActiveProjectiles)
            {
                if (other.whoAmI != Projectile.whoAmI && other.owner == Projectile.owner &&
                    Math.Abs(Projectile.position.X - other.position.X) + Math.Abs(Projectile.position.Y - other.position.Y) < Projectile.width)
                {
                    Projectile.velocity.X += Projectile.position.X < other.position.X ? -overlapVelocity : overlapVelocity;
                    Projectile.velocity.Y += Projectile.position.Y < other.position.Y ? -overlapVelocity : overlapVelocity;
                }
            }
        }

        // Busca el NPC objetivo más cercano, usando targeting manual o detección automática.
        private void SearchForTargets(Player owner, out bool foundTarget, out float distanceToTarget, out Vector2 targetCenter)
        {
            distanceToTarget = 1000f;
            targetCenter = Projectile.position;
            foundTarget = false;

            // Si el jugador ha marcado un objetivo, se utiliza ese.
            if (owner.HasMinionAttackTargetNPC)
            {
                NPC targetNpc = Main.npc[owner.MinionAttackTargetNPC];
                float dist = Vector2.Distance(targetNpc.Center, Projectile.Center);
                if (dist < 2000f)
                {
                    distanceToTarget = dist;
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
                        float dist = Vector2.Distance(npc.Center, Projectile.Center);
                        bool isCloser = dist < distanceToTarget;
                        /*bool hasLineOfSight = Collision.CanHitLine(Projectile.position, Projectile.width, Projectile.height, npc.position, npc.width, npc.height);
                        bool nearWall = dist < 500f; // Permite atacar aunque no haya línea de vista en cortas distancias. | Tier 4: Mundo de los Sueños, ignora Tiles y rangos de visión respectivos
*/
                        if (isCloser)
                        {
                            distanceToTarget = dist;
                            targetCenter = npc.Center;
                            foundTarget = true;
                        }
                    }
                }
            }

            // Ajusta la propiedad "friendly" según la existencia de un objetivo.
            Projectile.friendly = foundTarget;
        }

        // Controla el movimiento del minion: ataca si hay objetivo o regresa al jugador.
        private void Movement(bool targetFound, float targetDistance, Vector2 targetCenter, float idleDistance, Vector2 vectorToIdle)
        {
            float speed, inertia;

            if (targetFound)
            {
                // Ataque: se dirige hacia el enemigo.
                speed = 24f; //tier 4
                inertia = 13f;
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
                    speed = 45f;
                    inertia = 33f;
                }
                else
                {
                    speed = 6.4f;
                    inertia = 42f;
                }

                if (idleDistance > 20f)
                {
                    vectorToIdle.Normalize();
                    vectorToIdle *= speed;
                    Projectile.velocity = (Projectile.velocity * (inertia - 1) + vectorToIdle) / inertia;
                }
                else if (Projectile.velocity == Vector2.Zero)
                {
                    // Pequeño impulso si está inactivo.
                    Projectile.velocity = new Vector2(-0.15f, -0.05f);
                }
            }
        }

        // Actualiza la animación, rotación y luz del minion.
        private void Visuals()
        {
            Projectile.rotation = Projectile.velocity.X * 0.05f; // Inclinación según la velocidad.

            const int frameSpeed = 5;
            if (++Projectile.frameCounter >= frameSpeed)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Projectile.type];
            }

            Lighting.AddLight(Projectile.Center, Color.DarkGreen.ToVector3() * 0.96f);
        }
    }
}
