using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Common.Systems
{
    // Showcases using Mod.Call of other mods to facilitate mod integration/compatibility/support
    // Mod.Call is explained here
    // https://github.com/tModLoader/tModLoader/wiki/Expert-Cross-Mod-Content#call-aka-modcall-intermediate
    // This only showcases one way to implement such integrations, you are free to explore your own
    // options and other mods examples

    // You need to look for resources the mod developers provide regarding how they want you to add
    // mod compatibility This can be their homepage, workshop page, wiki, GitHub, Discord, other
    // contacts etc. If the mod is open source, you can visit its code distribution platform
    // (usually GitHub) and look for "Call" in its Mod class

    // In addition to the examples shown here, ExampleMod also integrates with the Census Mod
    // (https://steamcommunity.com/sharedfiles/filedetails/?id=2687866031) That integration is done
    // solely through localization files, look for "Census.SpawnCondition" in the .hjson files.
    [JITWhenModsEnabled("ColoredDamageTypes")]
    public class ForeignModIntegration : ModSystem
    {
        ///<Summary> <para>
        /// Establece la integración con el mod ColoredDamageTypes, agregando colores personalizados
        /// para los tipos de daño de Reverie. Discierne los golpes regulares y críticos. </para>
        /// <para>Asegura que esta integración solo se intente si el
        /// mod ColoredDamageTypes está presente, evitando errores en caso de que no lo esté. </para>
        ///</Summary>
        public Mod coloredDamageTypes;
        public override void PostSetupContent()
        { 

        Color ReverieItemTooltip = new Color(127, 0, 255);
        Color ReverieRegularHit = new Color(255, 127, 255);
        Color ReverieCritHit = new Color(127, 0, 255);

             if (!Main.dedServ && ModLoader.TryGetMod("ColoredDamageTypes", out coloredDamageTypes))
             {
                    coloredDamageTypes.Call("AddDamageType", 
                        ModContent.GetInstance<ReverieDamageClass>(), 
                        ReverieItemTooltip, ReverieRegularHit, ReverieCritHit);
             }
            
        }
        public override void Unload()
        {
            coloredDamageTypes = null;
        }
        /*[JITWhenModsEnabled("BossChecklist")]
        private void DoBossChecklistIntegration()
        {
            // The mods homepage links to its own wiki where the calls are explained:
            // https://github.com/JavidPack/BossChecklist/wiki/%5B1.4.4%5D-Boss-Log-Entry-Mod-Call
            // If we navigate the wiki, we can find the "LogBoss" method, which we want in this case
            // A feature of the call is that it will create an entry in the localization file of the
            // specified NPC type for its spawn info, so make sure to visit the localization file
            // after your mod runs once to edit it

            if (!ModLoader.TryGetMod("BossChecklist", out Mod bossChecklistMod))
            {
                return;
            }

            // For some messages, mods might not have them at release, so we need to verify when the
            // last iteration of the method variation was first added to the mod, in this case 1.6
            // Usually mods either provide that information themselves in some way, or it's found on
            // the GitHub through commit history/blame
            if (bossChecklistMod.Version < new Version(1, 6))
            {
                return;
            }

            // The "LogBoss" method requires many parameters, defined separately below:

            // Your entry key can be used by other developers to submit mod-collaborative data to
            // your entry. It should not be changed once defined
            string internalName = "MinionBoss";

            // Value inferred from boss progression, see the wiki for details
            float weight = 0.7f;

            // Used for tracking checklist progress
            Func<bool> downed = () => DownedBossSystem.downedMinionBoss;

            // The NPC type of the boss
            int bossType = ModContent.NPCType<Content.NPCs.MinionBoss.MinionBossBody>();

            // The item used to summon the boss with (if available)
            int spawnItem = ModContent.ItemType<Content.Items.Consumables.MinionBossSummonItem>();

            // "collectibles" like relic, trophy, mask, pet
            List<int> collectibles = new List<int>()
            {
                ModContent.ItemType<Content.Items.Placeable.Furniture.MinionBossRelic>(),
                ModContent.ItemType<Content.Pets.MinionBossPet.MinionBossPetItem>(),
                ModContent.ItemType<Content.Items.Placeable.Furniture.MinionBossTrophy>(),
                ModContent.ItemType<Content.Items.Armor.Vanity.MinionBossMask>()
            };

            // By default, it draws the first frame of the boss, omit if you don't need custom
            // drawing But we want to draw the bestiary texture instead, so we create the code for
            // that to draw centered on the intended location
            var customPortrait = (SpriteBatch sb, Rectangle rect, Color color) => {
                Texture2D texture = ModContent.Request<Texture2D>("ExampleMod/Assets/Textures/Bestiary/MinionBoss_Preview").Value;
                Vector2 centered = new Vector2(rect.X + rect.Width / 2 - texture.Width / 2, rect.Y + rect.Height / 2 - texture.Height / 2);
                sb.Draw(texture, centered, color);
            };

            bossChecklistMod.Call(
                "LogBoss",
                Mod,
                internalName,
                weight,
                downed,
                bossType,
                new Dictionary<string, object>()
                {
                    ["spawnItems"] = spawnItem,
                    ["collectibles"] = collectibles,
                    ["customPortrait"] = customPortrait
                    // Other optional arguments as needed are inferred from the wiki
                }
            );

            // Other bosses or additional Mod.Call can be made here.
        }*/
    }
}

