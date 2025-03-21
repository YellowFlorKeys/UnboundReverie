using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace UnboundReverie.Content.Items.Tools.CatchingNets
{
    // This is an example bug net designed to demonstrate the use cases for various hooks related to catching NPCs such as critters with items.
    public class DreamTailwindCatcher : ModItem
    {

        public override void SetStaticDefaults()
        {
            // This set is needed to define an item as a tool for catching NPCs at all.
            // An additional set exists called LavaproofCatchingTool which will allow your item to freely catch the Underworld's lava critters. Use it accordingly.
            ItemID.Sets.CatchingTool[Item.type] = true;
            ItemID.Sets.LavaproofCatchingTool[Item.type] = true;

            // This item does not meet Terraria's automatic criteria to be filtered under the "Tools" filter in Journey Mode's duplication menu.
            // As such, this set is needed to manually indicate that this item is to be filtered under the "Tools" filter.
            ItemID.Sets.DuplicationMenuToolsFilter[Item.type] = true;
        }

        public override void SetDefaults()
        {
            // These are, with a few modifications, the properties applied to the base Bug Net; they're provided here so that you can mess with them as you please.
            // Explanations on them will be glossed over here, as they're not the primary point of the lesson.
            // Common Properties
            Item.width = 24;
            Item.height = 28;
            Item.SetShopValues(ItemRarityColor.Pink5, 60000);
            Item.SetWeaponValues(1, 900, 0);

            // Use Properties
            Item.useAnimation = 6;
            Item.useTime = 6;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.shoot = ModContent.ProjectileType<DreamTailwindProjectile>();
            Item.shootSpeed = 15;
            Item.UseSound = SoundID.Item5;
        }

        public override bool? CanCatchNPC(NPC target, Player player)
        {
            // This hook is used to determine whether or not your catching tool can catch a given NPC.
            // This returns null by default, which allows vanilla to decide whether or not the NPC should be caught.
            // Returning true forces the NPC to be caught, while returning false forces the NPC to not be caught.
            // If you're unsure what to return, return null.
            // For this example, we'll give our example bug net a 20% chance to catch lava critters successfully (50% with a Warmth Potion buff active).

            // For all cases where true isn't explicitly returned, we'll return null so that vanilla catching rules and effects can take place.
            return null;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(Mod, "WindNet");
            recipe.AddIngredient(ItemID.PalladiumBar);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }

    // This class is included here as a demonstration of how to use OnSpawn to modify the item spawned from catching an NPC or other entity.
    public class DreamTailwindTripler: GlobalItem
    {
        public override void OnSpawn(Item item, IEntitySource source)
        {
            if (source is not EntitySource_Caught catchEntity)
            {
                return;
            }

            if (catchEntity.Entity is Player player)
            {
                // Triples captured item.
                if (player.HeldItem.type == ModContent.ItemType<DreamTailwindCatcher>())
                {
                    item.stack *= 3;
                }
            }
        }
    }
}
