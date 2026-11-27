using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace GrindTweaks
{
    /// <summary>
    /// Reduces smithing energy costs by 50% while increasing skill XP gains by 50%.
    /// </summary>
    public sealed class ModdedSmithingModel : DefaultSmithingModel
    {
        private const float EnergyMulFactor = 0.5f;
        private const float SmithSkillXpMul = 1.5f;
        private const float SmeltPartUnlockRateMul = 4.0f;

        public override int GetEnergyCostForRefining(ref Crafting.RefiningFormula refineFormula, Hero hero)
            => Util.Ceiling(base.GetEnergyCostForRefining(ref refineFormula, hero) * EnergyMulFactor);

        public override int GetEnergyCostForSmithing(ItemObject item, Hero hero)
            => Util.Ceiling(base.GetEnergyCostForSmithing(item, hero) * EnergyMulFactor);

        public override int GetEnergyCostForSmelting(ItemObject item, Hero hero)
            => Util.Ceiling(base.GetEnergyCostForSmelting(item, hero) * EnergyMulFactor);

        public override int GetSkillXpForRefining(ref Crafting.RefiningFormula refineFormula)
            => Util.Ceiling(base.GetSkillXpForRefining(ref refineFormula) * SmithSkillXpMul);

        public override int GetSkillXpForSmelting(ItemObject item)
            => Util.Ceiling(base.GetSkillXpForSmelting(item) * SmithSkillXpMul);

        public override int GetSkillXpForSmithingInFreeBuildMode(ItemObject item)
            => Util.Ceiling(base.GetSkillXpForSmithingInFreeBuildMode(item) * SmithSkillXpMul);

        public override int GetSkillXpForSmithingInCraftingOrderMode(ItemObject item)
            => Util.Ceiling(base.GetSkillXpForSmithingInCraftingOrderMode(item) * SmithSkillXpMul);

        public override int GetPartResearchGainForSmeltingItem(ItemObject item, Hero hero)
            => Util.Ceiling(base.GetPartResearchGainForSmeltingItem(item, hero) * SmeltPartUnlockRateMul);
    }

    /// <summary>
    /// Regenerates hero crafting stamina even when not in a settlement.
    /// </summary>
    public class SmithingRegenAtAllTimesBehavior : CampaignBehaviorBase
    {
        public override void RegisterEvents()
        {
            CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, OnHourlyTick);
        }

        public override void SyncData(IDataStore dataStore)
        {
        }

        private void OnHourlyTick()
        {
            var mainParty = MobileParty.MainParty;
            if (mainParty == null)
                return;

            if (mainParty.CurrentSettlement != null)
                return;

            if (Campaign.Current == null)
                return;

            var craftingBehavior = Campaign.Current.GetCampaignBehavior<ICraftingCampaignBehavior>();
            if (craftingBehavior == null)
                return;

            foreach (var element in mainParty.MemberRoster.GetTroopRoster())
            {
                Hero hero = element.Character?.HeroObject;
                if (hero == null || hero.IsDead)
                    continue;

                int maxStamina = craftingBehavior.GetMaxHeroCraftingStamina(hero);
                int currentStamina = craftingBehavior.GetHeroCraftingStamina(hero);

                if (currentStamina < maxStamina)
                {
                    int regenAmount = hero.GetPerkValue(DefaultPerks.Crafting.PracticalSmith) ? 10 : 5;
                    int newStamina = Math.Min(maxStamina, currentStamina + regenAmount);
                    craftingBehavior.SetHeroCraftingStamina(hero, newStamina);
                }
            }
        }
    }
}