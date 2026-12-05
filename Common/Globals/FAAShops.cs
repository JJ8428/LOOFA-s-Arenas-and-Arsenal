using FoopaArenaArsenal.Content.Items;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FoopaArenaArsenal.Common.Globals
{
    public class FAAShops : GlobalNPC
    {
        private static readonly Condition ECorAngler5orBottomlessWaterBucket = new Condition(
            "Mods.FoopaArenaArsenal.Conditions.ECorAngler5orBottomlessWaterBucket",
            () => Condition.DownedEyeOfCthulhu.IsMet()
                || Main.LocalPlayer.anglerQuestsFinished >= 5
                || Main.LocalPlayer.HasItem(ItemID.BottomlessBucket));

        private static readonly Condition ECorAngler5orBottomlessWaterSponge = new Condition(
            "Mods.FoopaArenaArsenal.Conditions.ECorAngler5orBottomlessWaterSponge",
            () => Condition.DownedEyeOfCthulhu.IsMet()
                || Main.LocalPlayer.anglerQuestsFinished >= 5
                || Main.LocalPlayer.HasItem(ItemID.SuperAbsorbantSponge));
        private static readonly Condition QBorAngler10orBottomlessHoneyBucket = new Condition(
            "Mods.FoopaArenaArsenal.Conditions.QBorAngler10orBottomlessHoneyBucket",
            () => Condition.DownedQueenBee.IsMet()
                || Main.LocalPlayer.anglerQuestsFinished >= 10
                || Main.LocalPlayer.HasItem(ItemID.BottomlessHoneyBucket));

        private static readonly Condition QBorAngler10orBottomlessHoneySponge = new Condition(
            "Mods.FoopaArenaArsenal.Conditions.QBorAngler10orBottomlessHoneySponge",
            () => Condition.DownedQueenBee.IsMet()
                || Main.LocalPlayer.anglerQuestsFinished >= 10
                || Main.LocalPlayer.HasItem(ItemID.HoneyAbsorbantSponge));

        private static readonly Condition WForAngler15orBottomlessLavaBucket = new Condition(
            "Mods.FoopaArenaArsenal.Conditions.WForAngler15orBottomlessLavaBucket",
            () => Condition.Hardmode.IsMet()
                || Main.LocalPlayer.anglerQuestsFinished >= 15
                || Main.LocalPlayer.HasItem(ItemID.BottomlessLavaBucket));

        private static readonly Condition WForAngler15orBottomlessLavaSponge = new Condition(
            "Mods.FoopaArenaArsenal.Conditions.WForAngler15orBottomlessLavaSponge",
            () => Condition.Hardmode.IsMet()
                || Main.LocalPlayer.anglerQuestsFinished >= 15
                || Main.LocalPlayer.HasItem(ItemID.LavaAbsorbantSponge));

        public override void ModifyShop(NPCShop shop)
        {
            switch (shop.NpcType)
            {
                case NPCID.Merchant:
                    shop.Add<LargeTile11>();
                    shop.Add<LargeWall11>();
                    shop.Add<LargeBottomlessWaterBucket1>(ECorAngler5orBottomlessWaterBucket);
                    shop.Add<LargeWaterSponge1>(ECorAngler5orBottomlessWaterSponge);
                    break;

                case NPCID.Demolitionist:
                    shop.Add<LargePick11>();
                    shop.Add<LargeHammer11>();
                    shop.Add<LargeBottomlessLavaBucket1>(WForAngler15orBottomlessLavaBucket);
                    shop.Add<LargeLavaSponge1>(WForAngler15orBottomlessLavaSponge);
                    break;

                case NPCID.Painter when shop.Name != "Decor":
                    shop.Add<LargePaintBrush11>();
                    break;

                case NPCID.GoblinTinkerer:
                    shop.Add<ArenaBuilder1>();
                    shop.Add<SlopeTool11>();
                    break;

                case NPCID.Mechanic:
                    shop.Add<LargeActuationRod11>();
                    break;

                case NPCID.WitchDoctor:
                    shop.Add<LargeBottomlessHoneyBucket1>(QBorAngler10orBottomlessHoneyBucket);
                    shop.Add<LargeHoneySponge1>(QBorAngler10orBottomlessHoneySponge);
                    break;

                case NPCID.Wizard:
                    shop.Add<LargeBottomlessShimmerBucket1>(Condition.DownedMoonLord);
                    break;
            }
        }

        public override void ModifyActiveShop(NPC npc, string shopName, Item[] items)
        {
            if (Main.netMode == NetmodeID.Server)
                return;

            if (!Main.LocalPlayer.HasItem(ItemID.GravediggerShovel))
                return;

            foreach (Item item in items)
            {
                if (item == null || item.IsAir)
                    continue;

                if (item.ModItem == null || item.ModItem.Mod != Mod)
                    continue;

                int price = item.shopCustomPrice ?? item.value;
                item.shopCustomPrice = (int)(price * 0.75f);
            }
        }
    }
}