using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using UnboundReverie.Common.Configurations;

namespace UnboundReverie.Common.GlobalProjectiles
{
    public class InfinitePierceProjectile : GlobalProjectile
    {
        // Hacemos que cada proyectil tenga su propia instancia de este GlobalProjectile
        public override bool InstancePerEntity => true;

        // Se cargará únicamente si la opción de config está activa.
        public override bool IsLoadingEnabled(Mod mod)
        {
            return ModContent.GetInstance<ServerSideSettings>().ForceInfinitePenetration;
        }

        // Hook que se llama después del AI de cada proyectil.
        // Aquí forzamos la penetración infinita, incluso si otro mod la modificó antes.
        public override void PostAI(Projectile projectile)
        {
            // Si la penetración no es infinita, la reescribimos
            if (projectile.ModProjectile?.Mod == ModContent.GetInstance<UnboundReverie>() && projectile.penetrate != -1)
            {
                projectile.penetrate = -1;
                return;
            }
        }
    }
}
