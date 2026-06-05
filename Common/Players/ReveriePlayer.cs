using System;
using Microsoft.Xna.Framework;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnboundReverie.Common.Players
{
    public class ReveriePlayer : ModPlayer
    {
        // Here we create a custom resource, similar to mana or health.
        // Creating some variables to define the current value of our example resource as well as the current maximum value. We also include a temporary max value, as well as some variables to handle the natural regeneration of this resource.
        public long Reverie; // Current value of our example resource
        public const long DefaultMaxReverie = 0; // Default maximum value of example resource
        public long MaxReverie; // Buffer variable that is used to reset maximum resource to default value in ResetDefaults().
        /// <summary>
        /// The maximum amount of Reverie resource.
        /// </summary>
        public long MaxReverie2; // Maximum amount of our example resource. We will change that variable to increase maximum amount of our resource
        /// <summary>
        /// The rate at which the resource regenerates. Regenerates once per frame, so 60 per second.
        /// </summary>
        public long ReverieRegen; // By changing that variable we can increase/decrease regeneration rate of our resource
        //internal int ReverieRegenTimer = 0; // A variable that is required for our timer
        public bool ReverieMagnet = false;
        public static readonly int ReverieMagnetGrabRange = 300;
        public static readonly Color HealReverieColor = new(187, 91, 201); // The color to use with CombatText when replenishing Reverie
        private bool MaxReverieReached = false;
        // In order to make the Example Resource example straightforward, several things have been left out that would be needed for a fully functional resource similar to mana and health. 
        // Here are additional things you might need to implement if you intend to make a custom resource:
        // - Multiplayer Syncing: The current example doesn't require MP code, but pretty much any additional functionality will require this. ModPlayer.SendClientChanges and CopyClientState will be necessary, as well as SyncPlayer if you allow the user to increase exampleResourceMax.
        // - Save/Load permanent changes to max resource: You'll need to implement Save/Load to remember increases to your exampleResourceMax cap.

        
        public override void Initialize()
        {
            MaxReverie = DefaultMaxReverie;
        }

        public override void ResetEffects()
        {
            ResetVariables();
        }

        public override void UpdateDead()
        {
            ResetVariables();
        }

        // We need this to ensure that regeneration rate and maximum amount are reset to default values after increasing when conditions are no longer satisfied (e.g. we unequip an accessory that increases our resource)
        /// <summary>
        /// Resets regeneration rate and maximum amount to their default values.
        /// </summary>
        private void ResetVariables()
        {
            ReverieRegen = 1;
            MaxReverie2 = MaxReverie;
            ReverieMagnet = false;
        }

        public override void PostUpdateMiscEffects()
        {
            UpdateResource();
        }

        public override void PostUpdate()
        {
            CapResourceGodMode();
        }

        // Lets do all our logic for the custom resource here, such as limiting it, increasing it and so on.
        private void UpdateResource()
        {
            Reverie += ReverieRegen;

            // Limit Reverie from going over the limit imposed by ReverieMax.
            Reverie = Utils.Clamp(Reverie, 0, MaxReverie2);

            if (Reverie == MaxReverie2 && !MaxReverieReached)
            {
                MaxReverieReached = true;

                for (int i = 0; i < 3; i++)
                {
                    Dust.NewDust(Player.position, Player.width, Player.height, DustID.WaterCandle,
                                 Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-2f, 2f), 20,
                                 new Color(255, 0, 0), 1f);
                }

                //SoundEngine.PlaySound(SoundID.Item35, Player.position); It's too loud TODO: sound cooldown
            }
            else if (Reverie < MaxReverie2)
            {
                MaxReverieReached = false;
            }
        }

        private void CapResourceGodMode()
        {
            if (Main.myPlayer == Player.whoAmI && Player.creativeGodMode)
            {
                Reverie = MaxReverie2;
            }
        }

        /// <summary>
        /// HealReverie will increase the actual Reverie stat, then HealReverieEffect spawns a CombatText visual and SendReverieeEffectMessage/HandleReverieeEffectMessage handle syncing that visual to other players.
        /// </summary>
        /// <param name="healAmount"></param>
        public void HealReverie(int healAmount)
        {
            Reverie = Math.Clamp(Reverie + healAmount, 0, MaxReverie2);
            if (Main.myPlayer == Player.whoAmI)
            {
                HealReverieEffect(healAmount);
            }
        }

        // Responsible for spawning and syncing just the CombatText
        public void HealReverieEffect(int healAmount)
        {
            CombatText.NewText(Player.getRect(), HealReverieColor, healAmount);
            if (Main.netMode == NetmodeID.MultiplayerClient && Player.whoAmI == Main.myPlayer)
            {
                SendReverieEffectMessage(Player.whoAmI, healAmount);
            }
        }

        // These methods handle syncing the CombatText that indicates that the player has healed some amount of Reverie
        public static void HandleReverieEffectMessage(BinaryReader reader, int whoAmI)
        {
            int player = reader.ReadByte();
            if (Main.netMode == NetmodeID.Server)
            {
                player = whoAmI;
            }

            int healAmount = reader.ReadInt32();
            if (player != Main.myPlayer)
            {
                Main.player[player].GetModPlayer<ReveriePlayer>().HealReverieEffect(healAmount);
            }

            if (Main.netMode == NetmodeID.Server)
            {
                // If the server receives this message, it sends it to all other clients to sync the effects.
                SendReverieEffectMessage(player, healAmount);
            }
        }

        public static void SendReverieEffectMessage(int whoAmI, int healAmount)
        {
            // Definir un tipo de mensaje personalizado usando un número constante
            const byte ReverieMessageType = 1;

            // Crear un paquete de red
            ModPacket packet = ModContent.GetInstance<UnboundReverie>().GetPacket();

            // En lugar de usar UnboundReverie.MessageType, se usa el identificador numérico definido
            packet.Write(ReverieMessageType); // Se usa un byte constante para identificar el tipo de mensaje
            packet.Write((byte)whoAmI); // Se escribe el ID del jugador
            packet.Write(healAmount); // Se escribe la cantidad de curación

            // Enviar el paquete, ignorando el cliente que lo envió
            packet.Send(ignoreClient: whoAmI);
        }
    }
}

