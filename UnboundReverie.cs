using System.Collections.Generic;
using Terraria.ModLoader;
using UnboundReverie.Common.Systems;

namespace UnboundReverie;
public partial class UnboundReverie : Mod
{
	internal static UnboundReverie mod;
	/*public override void Unload() { | código de ejemplo y Placeholder
			// All code below runs only if we're not loading on a server
			if (!Main.dedServ) {
				Main.tileFrame[TileID.Loom] = 0; // Reset the frame of the loom tile
				Main.tileSetsLoaded[TileID.Loom] = false; // Causes the loom tile to reload its vanilla texture
			}

			// Unload static references
			// You need to clear static references to assets (Texture2D, SoundEffects, Effects). 
			// In addition to that, if you want your mod to completely unload during unload, you need to clear static references to anything referencing your Mod class
			RandomBuffHotKey = null;
			NPCs.ExampleTravelingMerchant.shopItems.Clear();
		}*/

	public override void Load()
	{
		mod = this;
		
	}
	public override void Unload()
	{
	   mod = null;
	}
}
