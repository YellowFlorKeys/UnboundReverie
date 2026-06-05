using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.DataStructures;
using Terraria.ModLoader.Utilities;
using Terraria.GameContent.ItemDropRules;

using UnboundReverie.Content.Items.Accessories.PreSkeletron;

namespace UnboundReverie.Content.NPCs.HostileFauna.CardinalTier
{
    public class SimpleAuraSlime : ModNPC // Hacer que vuele y que dispare proyectiles al jugador: preliminar de la actualización 1.1 y 2.0 de este mod
    {
        // Configuraciones estáticas y de visualización.
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 6;  // Ejemplo: 6 frames de animación
        }

        public override void SetDefaults()
        {
            NPC.width = 36;
            NPC.height = 36;
            NPC.damage = 35;
            NPC.defense = 30;
            NPC.lifeMax = 1600;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0.2f;
            NPC.aiStyle = -1;  // IA totalmente personalizada
            NPC.noGravity = true;  // Permite volar
            NPC.noTileCollide = false; // Se puede chocar con el mundo
            NPC.lavaImmune = true; // Inmune a lava
            NPC.boss = false; // No es un jefe
            NPC.value = Item.buyPrice(0, 9, 69, 96); // Valor en monedas
            NPC.trapImmune = true; // Inmune a trampas
            NPC.rarity = 2; // Rango de rareza
            NPC.lifeRegen = 16; // Regeneración de vida n/2 por segundo
            NPC.npcSlots = 4f; // Espacio en el límite de NPCs del jugador

            NPC.ScaleStats_UseStrengthMultiplier(1.1f); // Escala el poder del NPC según la dificultad del Mundo
        }

        /// <summary>
        /// Define en qué puntos del juego puede aparecer el NPC.
        /// </summary>
        /// <param name="spawnInfo"></param>
        /// <returns></returns>
        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (!NPC.downedBoss1)
            // Aparece de noche en el bioma de la superficie tras derrotar al Ojo de Cthulhu
            { return 0f; }
                
            return spawnInfo.Player.ZoneOverworldHeight && spawnInfo.Player.ZoneForest && Main.dayTime == false ? 0.2f : 0f;

        }

        // La IA personalizada del enemigo
        public override void AI()
        {
           
            // 1. Apunta al jugador más cercano
            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead)
            {
                // Si no hay jugador válido, ejecuta una rutina de deambulación
                Wander();
                return;
            }

            // 2. Calcular vector hacia el jugador y verificar distancia
            Vector2 toPlayer = target.Center - NPC.Center;
            float detectionRadius = 700f;
            if (toPlayer.Length() > detectionRadius)
            {
                // Fuera de rango: rutina de deambulación
                Wander();
                return;
            }

            // 3. Predicción del movimiento del jugador:
            // Se calcula la posición futura tomando en cuenta la velocidad del jugador.
            float predictionFactor = 2f; // Ajusta para predecir "n" ticks en el futuro
            Vector2 predictedPosition = target.Center + target.velocity * predictionFactor;

            // 4. Determinar la dirección deseada para interceptar
            Vector2 desiredDirection = predictedPosition - NPC.Center;
            if (desiredDirection != Vector2.Zero)
                { desiredDirection.Normalize(); }

            // 5. Agregar maniobras impredecibles (rotación aleatoria pequeña)
            float randomAngle = Main.rand.NextFloat(-0.4f, 0.4f); // en radianes 20%rad (~ -11° a 11°)
            desiredDirection = Vector2.Transform(desiredDirection, Matrix.CreateRotationZ(randomAngle));



            // 7. Ataque: si el jugador está más cerca (por ejemplo, menos 200 unidades), dispara un proyectil
            float attackRange = 600f;
            if (toPlayer.Length() < attackRange && NPC.ai[0] <= 0)
            {
                NPC.netUpdate = true; // Sincroniza el estado del NPC
                FireProjectileAt(target);
                NPC.ai[0] = 12; // Cooldown: 12 ticks (~0.2 segundos)
            }

            // 8. Disminuir el contador de cooldown
            if (NPC.ai[0] > 0)
                NPC.ai[0]--;

            // b. Declarar una bandera para evitar reconfiguraciones múltiples. Segunda fase del NPC
            if (NPC.localAI[2] == 0f && NPC.life < NPC.lifeMax / 2)
            {
                NPC.damage = 80;
                NPC.knockBackResist = 0f;
                NPC.noTileCollide = true;
                NPC.defense = 45;
                NPC.lifeRegen = 0;
                NPC.localAI[2] = 1; // Marcar que ya se aplicó la modificación.
            }

            // 9. Si el jugador está más lejos (por ejemplo, más 100 unidades), dispara un patrón de balas
            if (toPlayer.Length() < attackRange+100 && NPC.ai[2] <= 0 && NPC.life < NPC.lifeMax / 2)
            {
                NPC.netUpdate = true; // Sincroniza el estado del NPC
                FireBulletPattern(target);
                NPC.ai[2] = 60; // Cooldown: 60 ticks (~1 segundos)
                
            }

            if (NPC.ai[2] > 0 && NPC.life < NPC.lifeMax / 2) // 10. Disminuir el contador del cooldown 2
                NPC.ai[2]--;


            // 11. Animación: Cambiar la dirección del sprite según la velocidad
            if (NPC.velocity.X != 0)
                NPC.spriteDirection = NPC.velocity.X > 0 ? 1 : -1;

        }

        /// <summary>
        /// Método para que el NPC deambule cuando no hay jugadores en rango.
        /// Aquí se aplica una velocidad aleatoria suave.
        /// </summary>
        private void Wander()
        {
            // Si el NPC está sin objetivos, se mueve lateralmente de forma aleatoria.
            float wanderSpeed = 9f;
            // Genera una aceleración aleatoria en X cada tanto (por ejemplo, cada 24 ticks o 0.4 segundos)
            NPC.ai[1]++;
            if (NPC.ai[1] > 24)
            {
                NPC.netUpdate = true; // Sincroniza el estado del NPC
                NPC.velocity.X = Main.rand.NextFloat(-wanderSpeed, wanderSpeed);
                NPC.velocity.Y = Main.rand.NextFloat(-wanderSpeed, wanderSpeed);
                NPC.ai[1] = 0;
            }
        }

        /// <summary>
        /// Método para disparar un proyectil en dirección al jugador
        /// </summary>
        private void FireProjectileAt(Player target)
        {
            // Posición de disparo en el centro del NPC
            Vector2 spawnPos = NPC.Center;
            // Calcular la dirección desde el NPC hacia el centro del jugador
            Vector2 direction = target.Center - NPC.Center;
            if (direction != Vector2.Zero)
            { direction = direction.SafeNormalize(Vector2.UnitY); }


            // Multiplicar por velocidad del proyectil
            float projectileSpeed = 3f;
            int projectileDamage = NPC.damage;
            float knockBack = 2;
            // Puedes escoger el tipo de proyectil, aquí usamos SapphireBolt
            int projType = ProjectileID.DiamondBolt;


            // Crear una fuente de entidad para el proyectil
            IEntitySource shootSource = NPC.GetSource_FromAI();

            // Disparar el proyectil
            int ownerPlayer = Main.myPlayer; // En un solo jugador, o NPC.target para multijugador
            int proj = Projectile.NewProjectile(
                shootSource,
                spawnPos,
                direction * projectileSpeed,
                projType,
                projectileDamage,
                2f,
                ownerPlayer
            );
            Projectile projectile = Main.projectile[proj];
            projectile.hostile = true;
            projectile.friendly = false;
            projectile.scale *= 1.3f;
            projectile.extraUpdates = 1;
        }

        /// <summary>
        /// Dispara cortina de balas en círculo alrededor del NPC.
        /// </summary>

        private void FireBulletPattern(Player target)
        {
            // 1. Posición de origen y vector al jugador
            Vector2 origin = NPC.Center;
            Vector2 toPlayer = target.Center - origin;
            float baseAngle = toPlayer.ToRotation();             // ángulo hacia el jugador

            // 2. Parámetros del patrón
            int projectileCount = 27;                            // número de balas por ráfaga
            float spread = MathHelper.PiOver2;                   // arco de 45° en radianes = rad(pi/4)
            float speed = 24f;                                   // velocidad de cada proyectil

            // 3. Bucle de disparo
            for (int i = 0; i < projectileCount; i++)
            {
                // 3.1. Offset angular para este disparo
                float offset = -spread / 2 + spread * i / (projectileCount - 1);
                float angle = baseAngle + offset;

                // 3.2. Vector de dirección usando cos/sin
                Vector2 velocity = angle.ToRotationVector2() * speed;  // ToRotationVector2 usa cos y sin 

                // 3.3. Disparar el proyectil
                IEntitySource src = NPC.GetSource_FromAI();
                int ownerPlayer = Main.myPlayer; // En un solo jugador, o NPC.target para multijugador
                int proj = Projectile.NewProjectile(
                    src,
                    origin,
                    velocity,
                    ProjectileID.WaterBolt,
                    NPC.damage,
                    2f,
                    ownerPlayer
                );
                Projectile projectile = Main.projectile[proj];
                projectile.hostile = true;
                projectile.friendly = false;
            }
        }

        /// <summary>
        /// <para>
        /// Define los objetos que el NPC puede soltar al morir. Esta Babosa está en la Tier de los jefes EoW/BoC<br/>
        /// <param name = "npcLoot" >El objeto NPCLoot al que se le añaden las reglas de drop.</param>
        /// </para>
        /// </summary>

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            // Do NOT misuse the ModifyNPCLoot and OnKill hooks: the former is only used for registering drops, the latter for everything else

            // The order in which you add loot will appear as such in the Bestiary. To mirror vanilla boss order:
            // 1. Classic Mode ("not expert")
            // 2. Expert Mode (usually just the treasure bag)
            // 3. Master Mode (relic first, pet last, everything else in between)


            // All the Classic Mode drops here are based on "not expert", meaning we use .OnSuccess() to add them into the rule, which then gets added
            LeadingConditionRule notExpertRule = new(new Conditions.NotExpert());


            // This part is not required for a boss and is just showcasing some advanced stuff you can do with drop rules to control how items spawn
            // We make 12-15 ExampleItems spawn randomly in all directions, like the lunar pillar fragments. Hereby we need the DropOneByOne rule,
            // which requires these parameters to be defined
            int itemType = ItemID.Meteorite;
            var parameters = new DropOneByOne.Parameters()
            {
                ChanceNumerator = 1,
                ChanceDenominator = 1,
                MinimumStackPerChunkBase = 1,
                MaximumStackPerChunkBase = 4,
                MinimumItemDropsCount = 30,
                MaximumItemDropsCount = 45,
            };
            notExpertRule.OnSuccess(new DropOneByOne(itemType, parameters));

            // Finally add the leading rule
            npcLoot.Add(notExpertRule);

            npcLoot.Add(ItemDropRule.Common(ItemID.Gel, 1, 20, 30)); // Geles}

            npcLoot.Add(ItemDropRule.Common(ItemID.Cloud, 1, 6, 11)); // Nubes
            npcLoot.Add(ItemDropRule.Common(ItemID.RainCloud, 1, 9, 13)); // Nubes de lluvia

            // Recompensa del modo Maestro
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<AerialController>()));

            // Recompensa del modo Experto
            npcLoot.Add(ItemDropRule.BossBag(ItemID.HellstoneBar));
            npcLoot.Add(ItemDropRule.BossBag(ItemID.HellstoneBar));
            npcLoot.Add(ItemDropRule.BossBag(ItemID.HellstoneBar));
        }
    }
}
