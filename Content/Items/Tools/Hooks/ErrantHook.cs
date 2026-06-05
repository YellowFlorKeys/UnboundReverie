using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using UnboundReverie.Common.Items;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Content.Items.Tools.Hooks
{
	internal class ErrantHook : ReverieItem
	{
		public override void SetDefaults()
		{
			// Copy values from the Amethyst Hook
			//Item.CloneDefaults(ItemID.AmethystHook);
			Item.shootSpeed = 16f; // This defines how quickly the hook is shot.
			Item.shoot = ModContent.ProjectileType<ErrantHookProjectile>(); // Makes the item shoot the hook's projectile when used.
			Item.SetWeaponValues(1500, 252, 252); // Testeo: el daño real es alrededor de 15 veces menor al mostrado
			Item.DamageType = ModContent.GetInstance<ReverieDamageClass>();

			//If you do not use Item.CloneDefaults(), you must set the following values for the hook to work properly:
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useTime = 1;
			Item.useAnimation = 1;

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

		
		public override void SetStaticDefaults() {
			// If you wish for your hook projectile to have ONE copy of it PER player, uncomment this section.
			ProjectileID.Sets.SingleGrappleHook[Type] = true;

		}
		

		public override void SetDefaults()
		{
			Projectile.CloneDefaults(ProjectileID.QueenSlimeHook); // Copies the attributes of the Queen Slime Hook.
			Projectile.width = 18; // The width of projectile hitbox
			Projectile.height = 20; // The height of projectile hitbox
			Projectile.friendly = true; // Can the projectile deal damage to enemies?
			Projectile.hostile = false; // Can the projectile deal damage to the player?
			Projectile.DamageType = ModContent.GetInstance<ReverieDamageClass>(); // Is the projectile shoot by a ranged weapon?
			Projectile.timeLeft = 72000; // The live time for the projectile (60 = 1 second, so 600 is 10 seconds)
			Projectile.alpha = 192; // The transparency of the projectile, 255 for completely transparent. (aiStyle 1 quickly fades the projectile in) Make sure to delete this if you aren't using an aiStyle that fades in. You'll wonder why your projectile is invisible.
			Projectile.light = 1f; // How much light emit around the projectile
			Projectile.ignoreWater = true; // Does the projectile's speed be influenced by water?
			Projectile.extraUpdates = 9;

			Projectile.penetrate = -1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 1;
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

			return hooksOut <= 4;
		}
		public override float GrappleRange()
		{
			return 5000f; // 250
		}

		public override void NumGrappleHooks(Player player, ref int numHooks)
		{
			numHooks = 4; // The amount of hooks that can be shot out
		}
		/// <summary>
		/// Este método se llama al determinar el punto de destino del gancho.
		/// Aquí se modifica el comportamiento para que, en lugar de halar al jugador, se le teletransporte
		/// directamente a la posición del proyectil (ignorando obstáculos).
		/// </summary>

		// default is 11, Lunar is 24
		public override void GrappleRetreatSpeed(Player player, ref float speed)
		{
			speed = 200; // How fast the grapple returns to you after meeting its max shoot distance
		}

		public override void GrapplePullSpeed(Player player, ref float speed)
		{
			speed = 120; // How fast you get pulled to the grappling hook projectile's landing position
		}
		public override void GrappleTargetPoint(Player player, ref float grappleX, ref float grappleY)
		{

			// Solo se teletransporta una vez y únicamente en el cliente local
			if (!hasTeleported && player.whoAmI == Main.myPlayer)
			{

				// Señalamos dentro del proyectil que debe morir después de que termine el frame/AI.
				Projectile.ai[0] = 1f;
				Projectile.netUpdate = true;

			}
			// Se establece el punto de destino
			grappleX = Projectile.Top.X;
			grappleY = Projectile.Top.Y;
		}
		public override void OnSpawn(IEntitySource source)
		{
			hasTeleported = false;
			Projectile.ai[0] = 0f; // reset flag de teletransporte
		}
		// Can customize what tiles this hook can latch onto, or force/prevent latching altogether, like Squirrel Hook also latching to trees
		public override bool? GrappleCanLatchOnTo(Player player, int x, int y)
		{
			// By default, the hook returns null to apply the vanilla conditions for the given tile position (this tile position could be air or an actuated tile!)
			// If you want to return true here, make sure to check for Main.tile[x, y].HasUnactuatedTile (and Main.tileSolid[Main.tile[x, y].TileType] and/or Main.tile[x, y].HasTile if needed)

			
			Tile tile = Main.tile[x, y];

			if (!Main.tile[x, y].HasUnactuatedTile && !tile.HasTile)
			{
				return false;
			}

			// Behaves like a normal hook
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
					chainTexture.Size() * 0.5f, 1.2f, SpriteEffects.None, 0);
			}
			// Stop vanilla from drawing the default chain.
			return false;
		}

		/// <summary>
		/// Gancho Tier 3: cambia el halado por un teletransporte directo al punto de impacto del gancho, ignorando obstáculos. El gancho muere después de teletransportar al jugador.
		/// </summary>
		public override void AI() 
		{
			// 1.0.0.1 Ahora la lógica de teletransporte se migra aquí. Esto es para evitar una excepción en SetGlapplingForces en el método GrappleTargetPoint. Al moverlo a AI(), podemos controlar mejor cuándo ocurre el teletransporte, asegurándonos de que solo suceda una vez y en el momento adecuado.
			if (Projectile.ai[0] == 1f && !hasTeleported)
			{
				Player owner = Main.player[Projectile.owner];


				// Solo el cliente local del jugador ejecuta el Teleport
				if (owner.whoAmI == Main.myPlayer)
				{
					UnboundReverie.RequestLongRangeTeleport(owner, Projectile.Top, Mod);
				}

				// Marcamos como hecho el teletransporte para evitar múltiples.
				hasTeleported = true;
				Projectile.ai[0] = 0f;
				Projectile.netUpdate = true;

				Projectile.Kill();

				return;
			}
		}
	}
}
