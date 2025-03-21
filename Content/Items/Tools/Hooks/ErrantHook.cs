using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnboundReverie.Content.Items.Tools.Hooks
{
	internal class ErrantHook : ModItem
	{
		public override void SetDefaults()
		{
			// Copy values from the Amethyst Hook
			//Item.CloneDefaults(ItemID.AmethystHook);
			Item.shootSpeed = 3f; // This defines how quickly the hook is shot.
			Item.shoot = ModContent.ProjectileType<ErrantHookProjectile>(); // Makes the item shoot the hook's projectile when used.

			//If you do not use Item.CloneDefaults(), you must set the following values for the hook to work properly:
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useTime = 8;
			Item.useAnimation = 8;

			Item.value = 1000000;
			Item.rare = ItemRarityID.Cyan;
		}

		// Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
		public override void AddRecipes()
		{
			Recipe recipe = CreateRecipe();
			recipe.AddIngredient(ItemID.LunaticCultistMasterTrophy);
			recipe.AddIngredient(Mod, "DreamHook");
			recipe.AddTile(TileID.MythrilAnvil);
			recipe.Register();
		}
	}

	internal class ErrantHookProjectile : ModProjectile
	{
		private bool hasTeleported;
		private static Asset<Texture2D> chainTexture;

		public override void Load()
		{ // This is called once on mod (re)load when this piece of content is being loaded.
		  // This is the path to the texture that we'll use for the hook's chain. Make sure to update it.
			chainTexture = ModContent.Request<Texture2D>("UnboundReverie/Content/Items/Tools/Hooks/ErrantHookChain");
		}

		/*
		public override void SetStaticDefaults() {
			// If you wish for your hook projectile to have ONE copy of it PER player, uncomment this section.
			ProjectileID.Sets.SingleGrappleHook[Type] = true;
		}
		*/

		public override void SetDefaults()
		{
			Projectile.CloneDefaults(ProjectileID.LunarHookNebula); // Copies the attributes of the Diamond hook's projectile.
			Projectile.width = 18; // The width of projectile hitbox
			Projectile.height = 20; // The height of projectile hitbox
			Projectile.friendly = false; // Can the projectile deal damage to enemies?
			Projectile.hostile = false; // Can the projectile deal damage to the player?
            //Projectile.DamageType = ModContent.GetInstance<ReverieDamageClass>(); // Is the projectile shoot by a ranged weapon?
            Projectile.timeLeft = 720; // The live time for the projectile (60 = 1 second, so 600 is 10 seconds)
			Projectile.alpha = 0; // The transparency of the projectile, 255 for completely transparent. (aiStyle 1 quickly fades the projectile in) Make sure to delete this if you aren't using an aiStyle that fades in. You'll wonder why your projectile is invisible.
			Projectile.light = 0.55f; // How much light emit around the projectile
			Projectile.ignoreWater = true; // Does the projectile's speed be influenced by water?
			Projectile.extraUpdates = 59;
		}

		// Use this hook for hooks that can have multiple hooks mid-flight: Dual Hook, Web Slinger, Fish Hook, Static Hook, Lunar Hook.
		public override bool? CanUseGrapple(Player player)
		{
			int hooksOut = 0;
			foreach (var projectile in Main.ActiveProjectiles)
			{
				if (projectile.owner == Main.myPlayer && projectile.type == Projectile.type)
				{
					hooksOut++;
				}
			}

			return hooksOut <= 2;
		}

		// Use this to kill oldest hook. For hooks that kill the oldest when shot, not when the newest latches on: Like SkeletronHand
		// You can also change the projectile like: Dual Hook, Lunar Hook
		// public override void UseGrapple(Player player, ref int type) {
		//	int hooksOut = 0;
		//	int oldestHookIndex = -1;
		//	int oldestHookTimeLeft = 100000;
		//	foreach (var otherProjectile in Main.ActiveProjectiles) {
		//		if (otherProjectile.owner == player.whoAmI && otherProjectile.type == type) {
		//			hooksOut++;
		//			if (otherProjectile.timeLeft < oldestHookTimeLeft) {
		//				oldestHookIndex = otherProjectile.whoAmI;
		//				oldestHookTimeLeft = otherProjectile.timeLeft;
		//			}
		//		}
		//	}
		//	if (hooksOut > 1) {
		//		Main.projectile[oldestHookIndex].Kill();
		//	}
		// }

		// Amethyst Hook is 300, Static Hook is 600.
		public override float GrappleRange()
		{
			return 3000f;
		}

		public override void NumGrappleHooks(Player player, ref int numHooks)
		{
			numHooks = 3; // The amount of hooks that can be shot out
		}

		// default is 11, Lunar is 24 | Tp goes brrr
		/*public override void GrappleRetreatSpeed(Player player, ref float speed)
		{
			speed = 81f; // How fast the grapple returns to you after meeting its max shoot distance
		}

		public override void GrapplePullSpeed(Player player, ref float speed)
		{
			speed = 77; // How fast you get pulled to the grappling hook projectile's landing position
		}*/

		// Adjusts the position that the player will be pulled towards. This will make them hang 50 pixels away from the tile being grappled.
		/// <summary>
		/// Este método se llama al determinar el punto de destino del gancho.
		/// Aquí se modifica el comportamiento para que, en lugar de halar al jugador, se le teletransporte
		/// directamente a la posición del proyectil (ignorando obstáculos).
		/// </summary>
		public override void GrappleTargetPoint(Player player, ref float grappleX, ref float grappleY)
		{
			// Solo se teletransporta una vez y únicamente en el cliente local.
			if (!hasTeleported && player.whoAmI == Main.myPlayer)
			{
				hasTeleported = true;
				// Teletransporta al jugador a la posición central del proyectil.
				player.Teleport(Projectile.Top, TeleportationStyleID.TeleportationPotion);
				// Si se juega en multijugador, se envía un mensaje de red para actualizar la posición.
				NetMessage.SendData(MessageID.TeleportEntity, -1, -1, null, 0, player.whoAmI, Projectile.Top.X, Projectile.Top.Y, TeleportationStyleID.TeleportationPotion);
				// Se elimina el proyectil del gancho.
				Projectile.Kill();
			}
			// Se establece el punto de destino (no se utiliza en este caso).
			grappleX = Projectile.Top.X;
			grappleY = Projectile.Top.Y;
		}

		// Can customize what tiles this hook can latch onto, or force/prevent latching altogether, like Squirrel Hook also latching to trees
		public override bool? GrappleCanLatchOnTo(Player player, int x, int y)
		{
			// By default, the hook returns null to apply the vanilla conditions for the given tile position (this tile position could be air or an actuated tile!)
			// If you want to return true here, make sure to check for Main.tile[x, y].HasUnactuatedTile (and Main.tileSolid[Main.tile[x, y].TileType] and/or Main.tile[x, y].HasTile if needed)

			// We make this hook latch onto trees just like Squirrel Hook

			// Tree trunks cannot be hooked here
			Tile tile = Main.tile[x, y];

			// In any other case, behave like a normal hook
			return null;
		}

		// Draws the grappling hook's chain.
		public override bool PreDrawExtras()
		{
			Vector2 playerCenter = Main.player[Projectile.owner].MountedCenter;
			Vector2 center = Projectile.Center;
			Vector2 directionToPlayer = playerCenter - Projectile.Center;
			float chainRotation = directionToPlayer.ToRotation() - MathHelper.PiOver2;
			float distanceToPlayer = directionToPlayer.Length();

			while (distanceToPlayer > 20f && !float.IsNaN(distanceToPlayer))
			{
				directionToPlayer /= distanceToPlayer; // get unit vector
				directionToPlayer *= chainTexture.Height(); // multiply by chain link length

				center += directionToPlayer; // update draw position
				directionToPlayer = playerCenter - center; // update distance
				distanceToPlayer = directionToPlayer.Length();

				Color drawColor = Lighting.GetColor((int)center.X / 16, (int)(center.Y / 16));

				// Draw chain
				Main.EntitySpriteDraw(chainTexture.Value, center - Main.screenPosition,
					chainTexture.Value.Bounds, drawColor, chainRotation,
					chainTexture.Size() * 0.6f, 1f, SpriteEffects.None, 0);
			}
			// Stop vanilla from drawing the default chain.
			return false;
		}
	}
}
