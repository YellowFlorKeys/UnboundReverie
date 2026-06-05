using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UnboundReverie.Common.Players.Grazes;
using UnboundReverie.Common.Players.Parrys;

namespace UnboundReverie.Content.Placeable
{
    public class AuraShaperAltar : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.AuraShaperAltar>());
            Item.width = 28;
            Item.height = 14;
            Item.value = 150000;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            Player player = Main.LocalPlayer;

            player.TryGetModPlayer<DreamParryCharge>(out var parryCharge);
            player.TryGetModPlayer<GrazingPlayer>(out var grazePlayer);
            player.TryGetModPlayer<SuperParryLucid>(out var lucidCharge);
            player.TryGetModPlayer<LucidGraze>(out var lucidGraze);

            object[] tooltipArgs = new object[35];

            // Rellenar

            tooltipArgs[0] = grazePlayer?.GrazeRadiusFinal ?? -1; // usar -1 para ver si salen

            tooltipArgs[2] = grazePlayer?.currentMilestoneIndex ?? -1;

           int grazeIdx = grazePlayer.currentMilestoneIndex;

            if (grazeIdx >= 0 && grazePlayer.milestones != null && grazeIdx < grazePlayer.milestones.Length)
            {
                var ms = grazePlayer.milestones[grazeIdx];
                tooltipArgs[1] = ms.defenseBonus;
                tooltipArgs[3] = ms.dmgBonus;

                tooltipArgs[4] = ms.speedBonus;
            }
            else
            {
                tooltipArgs[1] = -1;
                tooltipArgs[3] = -1f;

                tooltipArgs[4] = -1f;
            }

            tooltipArgs[5] = grazePlayer?.grazeTrueCount ?? -1;

            if (parryCharge != null)
            {
                int idx = parryCharge.currentParryMilestone;
                tooltipArgs[6] = parryCharge.parryCount;
                tooltipArgs[7] = idx >= 0 ? idx + 1 : 0;
                tooltipArgs[8] = parryCharge.ParryResource;
                tooltipArgs[9] = parryCharge.MaxParryResource;
                tooltipArgs[10] = parryCharge.ResourceGainOnParry;
                tooltipArgs[11] = parryCharge.damageBuff;
                if (idx >= 0 && parryCharge.parryMilestones != null && idx < parryCharge.parryMilestones.Length)
                {
                    var ms = parryCharge.parryMilestones[idx];
                    tooltipArgs[12] = ms.maxResourceBonus;
                    tooltipArgs[13] = ms.gainBonus;
                    tooltipArgs[14] = ms.overdriveDurBonus;
                    tooltipArgs[15] = ms.reflectBonus;
                    tooltipArgs[16] = ms.DreamOsmoticForce;
                    tooltipArgs[17] = ms.DreamOverdrivenForce;
                }
                else
                {
                    tooltipArgs[12] = -1;
                    tooltipArgs[13] = -1;
                    tooltipArgs[14] = -1;
                    tooltipArgs[15] = -1f;
                    tooltipArgs[16] = -1;
                    tooltipArgs[17] = -1;
                }
            }
            else
            {
                for (int i = 6; i <= 17; i++)
                    tooltipArgs[i] = -1;
            }

            tooltipArgs[18] = lucidGraze?.lucidGrazeCount ?? -1;
            tooltipArgs[19] = lucidGraze?.currentMilestoneIndex ?? -1;

            int lucidGrazeIdx = lucidGraze.currentMilestoneIndex;
            if (lucidGrazeIdx >= 0 && lucidGraze.milestones != null && lucidGrazeIdx < lucidGraze.milestones.Length)
            {
                var lg = lucidGraze.milestones[lucidGrazeIdx];
                tooltipArgs[20] = lg.dmgMult;
                tooltipArgs[21] = lg.critMult;
                tooltipArgs[22] = lg.speedMult;
                tooltipArgs[23] = lg.defBonus;
            }

            else 
            {
                tooltipArgs[20] = -1f;
                tooltipArgs[21] = -1f;
                tooltipArgs[22] = -1f;
                tooltipArgs[23] = -1;
            }

            if (lucidCharge != null)
            {
                int idxL = lucidCharge.currentLucidMilestone >= 0 ? lucidCharge.currentLucidMilestone + 1 : 0;
                tooltipArgs[24] = lucidCharge.superParryCount;
                tooltipArgs[25] = lucidCharge.LucidResource;
                tooltipArgs[26] = lucidCharge.MaxLucidResource;
                tooltipArgs[27] = lucidCharge.LucidGainPerSuper;
                tooltipArgs[28] = idxL;
                tooltipArgs[29] = lucidCharge.damageBuffLucid;
                tooltipArgs[30] = lucidCharge.MaxLucidResource;
                tooltipArgs[31] = lucidCharge.OverdriveDurationBonusPerTier;
                tooltipArgs[32] = lucidCharge.ReflectLucidBonus;
                tooltipArgs[33] = lucidCharge.OsmoticForceLucid;
                tooltipArgs[34] = lucidCharge.OverdrivenForceLucid;
            }
            else
            {
                for (int i = 24; i <= 34; i++)
                    tooltipArgs[i] = -1;
            }

            // Texto localizado con placeholders
            LocalizedText textLoc = this.GetLocalization("Tooltip");
            string rawLoc = textLoc.Value; // Ver el texto sin formato para ver los placeholders
            // Terraria.Main.NewText($"[Debug] AuraShaperAltar raw localized tooltip: {rawLoc}");

            string formatted;
            try
            {
                formatted = textLoc.WithFormatArgs(tooltipArgs).Value;
            }
            catch (System.Exception ex)
            {
                // En caso de fallo, formatearlo manual
               // TerraformMain.NewText($"[Error] al WithFormatArgs: {ex}");
                formatted = string.Format(rawLoc, tooltipArgs);
            }

            // Terraria.Main.NewText($"[Debug] AuraShaperAltar formatted tooltip: {formatted}");

            string[] lines = formatted.Split(new[] { "\r\n", "\n" }, System.StringSplitOptions.None);

            for (int i = 0; i < lines.Length; i++)
            {
                string tooltipName = "Tooltip" + i;
                TooltipLine line = tooltips.Find(t => t.Mod == this.Mod.Name && t.Name == tooltipName);
                if (line == null)
                    line = tooltips.Find(t => t.Name == tooltipName);

                if (line != null)
                {
                    line.Text = lines[i];
                }
                else
                {
                  //  Terraria.Main.NewText($"[Warning] No se encontró tooltip line {tooltipName}");
                    tooltips.Add(new TooltipLine(this.Mod, tooltipName, lines[i]));
                }
            }
        }

        /*public override void ModifyResearchSorting(ref ContentSamples.CreativeHelper.ItemGroup itemGroup)
        {
            itemGroup = ContentSamples.CreativeHelper.ItemGroup.CraftingObjects;
        }*/

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.KingSlimeMasterTrophy);
            recipe.AddIngredient(ItemID.GoldBar);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
