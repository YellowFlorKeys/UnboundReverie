using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace UnboundReverie.Common.Players
{ 
    /// <summary>
    /// 
    /// </summary>
    public class MomentumTimerPlayer : ModPlayer
    {
        public int MomentumTimer;
        public Vector2 storedVelocity;

        public override void PostUpdate()
        {
            if (MomentumTimer > 0)
            {
                MomentumTimer--;
                if (MomentumTimer == 0)
                {
                    Player.velocity = storedVelocity;
                }
            }
        }
    }
}
