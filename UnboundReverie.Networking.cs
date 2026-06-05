using Microsoft.Xna.Framework;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie
{
	// This is a partial class, meaning some of its parts were split into other files. See ExampleMod.*.cs for other portions.
	// The class is partial to organize similar code together to clarify what is related.
	// This class extends from the Mod class as seen in ExampleMod.cs. Make sure to extend from the mod class, ": Mod", in your own code if using this file as a template for you mods Mod class.
	partial class UnboundReverie : Mod
	{

		internal enum MessageTyp : byte
		{
			StatRisePlayerSync,
			HookRequestTeleport,
			HookDoTeleport
		}

		// Override this method to handle network packets sent for this mod.
		// TODO: Introduce OOP packets into tML, to avoid this god-class level hardcode.
		public override void HandlePacket(BinaryReader reader, int whoAmI) {
			MessageTyp msgType = (MessageTyp)reader.ReadByte();

			switch (msgType) {
				// This message syncs the permanent stat changes of a player to the server and other clients.
				case MessageTyp.StatRisePlayerSync:
					byte playerNumber = reader.ReadByte();
					StatRisePlayer rosePlayer = Main.player[playerNumber].GetModPlayer<StatRisePlayer>();
					rosePlayer.ReceivePlayerSync(reader);

					if (Main.netMode == NetmodeID.Server) {
						// Forward the changes to the other clients
						rosePlayer.SyncPlayer(-1, whoAmI, false);
					}
					break;

				case MessageTyp.HookRequestTeleport:
					int playerID = reader.ReadInt32();
					Vector2 destinationRequest = reader.ReadVector2();

					// SOLO servidor maneja esto
					if (Main.netMode == NetmodeID.Server)
					{
						// 🔹 Forzar carga de la sección destino
						RemoteClient.CheckSection(playerID, destinationRequest, 2);

						// 🔹 Enviar instrucción al cliente para teletransportar
						ModPacket resp = GetPacket();
						resp.Write((byte)MessageTyp.HookDoTeleport);
						resp.Write(playerID);
						resp.WriteVector2(destinationRequest);
						resp.Send(toClient: playerID);
					}
					break;
				case MessageTyp.HookDoTeleport:
					// Cliente recibe la instrucción de teletransportar
					int teleportPlayerID = reader.ReadInt32();
					Vector2 destinationTeleport = reader.ReadVector2();

					if (Main.myPlayer == teleportPlayerID)
					{
						Player player = Main.player[teleportPlayerID];
						player.Teleport(destinationTeleport, TeleportationStyleID.DebugTeleport);
					}
					break;

				default:
					Logger.WarnFormat("Unbound Reverie: Unknown Message type: {0}", msgType);
					
					break;
			}
		}
	}
}