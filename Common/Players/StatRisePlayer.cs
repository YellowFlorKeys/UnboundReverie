using System.IO;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using UnboundReverie.Content.Items.Consumables.PermanentBuffs;

namespace UnboundReverie.Common.Players
{
	public class StatRisePlayer : ModPlayer
	{
		// Tier 1: Mejoras básicas (por ejemplo, Oneiric Hearty Berries y Oneiric Starfruits)
		public int OneiricHeartyBerries;
		public int OneiricStarfruits;

		// Tier 2: Mejoras avanzadas (por ejemplo, Western Ambrosias y Northern Stellar Fruits)
		public int WesternAmbrosias;
		public int NorthernStellarFruits;

		// Se suman las contribuciones de ambos niveles para la vida y el maná.
		public override void ModifyMaxStats(out StatModifier health, out StatModifier mana)
		{
			health = StatModifier.Default;
			mana = StatModifier.Default;

			// Suponemos que cada fruta define su contribución a la vida o maná mediante propiedades estáticas.
			health.Base = (OneiricHeartyBerries * OneiricHeartyBerry.LifePerFruit) +
						  (WesternAmbrosias * WesternAmbrosia.LifePerFruit);
			mana.Base = (OneiricStarfruits * OneiricStarfruit.ManaPerCrystal) +
						(NorthernStellarFruits * NorthernStellarFruit.ManaPerCrystal);
		}

		// Sincroniza los valores entre clientes
		public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
		{
			ModPacket packet = Mod.GetPacket();
			packet.Write((byte)UnboundReverie.MessageTyp.StatRisePlayerSync);
			packet.Write((byte)Player.whoAmI);
			packet.Write((byte)OneiricHeartyBerries);
			packet.Write((byte)OneiricStarfruits);
			packet.Write((byte)WesternAmbrosias);
			packet.Write((byte)NorthernStellarFruits);
			packet.Send(toWho, fromWho);
		}

		// Recibe los cambios del jugador sincronizado
		public void ReceivePlayerSync(BinaryReader reader)
		{
			OneiricHeartyBerries = reader.ReadByte();
			OneiricStarfruits = reader.ReadByte();
			WesternAmbrosias = reader.ReadByte();
			NorthernStellarFruits = reader.ReadByte();
		}

		// Copia el estado del jugador al clon (usado en sincronización de clientes)
		public override void CopyClientState(ModPlayer targetCopy)
		{
			StatRisePlayer clone = (StatRisePlayer)targetCopy;
			clone.OneiricHeartyBerries = OneiricHeartyBerries;
			clone.OneiricStarfruits = OneiricStarfruits;
			clone.WesternAmbrosias = WesternAmbrosias;
			clone.NorthernStellarFruits = NorthernStellarFruits;
		}

		// Envía cambios al cliente si se detecta alguna diferencia
		public override void SendClientChanges(ModPlayer clientPlayer)
		{
			StatRisePlayer clone = (StatRisePlayer)clientPlayer;
			if (OneiricHeartyBerries != clone.OneiricHeartyBerries ||
				OneiricStarfruits != clone.OneiricStarfruits ||
				WesternAmbrosias != clone.WesternAmbrosias ||
				NorthernStellarFruits != clone.NorthernStellarFruits)
			{
				SyncPlayer(toWho: -1, fromWho: Main.myPlayer, newPlayer: false);
			}
		}

		// Guardado de datos: se usan claves consistentes (puedes ajustarlas si lo deseas)
		public override void SaveData(TagCompound tag)
		{
			tag["OneiricHeartyBerries"] = OneiricHeartyBerries;
			tag["OneiricStarfruits"] = OneiricStarfruits;
			tag["WesternAmbrosias"] = WesternAmbrosias;
			tag["NorthernStellarFruits"] = NorthernStellarFruits;
		}

		// Carga de datos
		public override void LoadData(TagCompound tag)
		{
			OneiricHeartyBerries = tag.GetInt("OneiricHeartyBerries");
			OneiricStarfruits = tag.GetInt("OneiricStarfruits");
			WesternAmbrosias = tag.GetInt("WesternAmbrosias");
			NorthernStellarFruits = tag.GetInt("NorthernStellarFruits");
		}
	}
}
