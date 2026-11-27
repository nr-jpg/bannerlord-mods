using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace GrindTweaks
{
    /// <summary>
    /// Increases party size limit based on the leader's Leadership and Steward skills for active mobile parties.
    /// </summary>
    public sealed class ModdedPartySizeLimitModel : DefaultPartySizeLimitModel
    {
        private const float SkillBonusRatio = 0.30f;

        public override ExplainedNumber GetPartyMemberSizeLimit(
            PartyBase party,
            bool isCurrentlyAtSea,
            bool includeDescriptions = false)
        {
            ExplainedNumber sizeLimit = base.GetPartyMemberSizeLimit(party, isCurrentlyAtSea, includeDescriptions);

            if (party != null && party.IsMobile)
            {
                MobileParty mobileParty = party.MobileParty;
                if (mobileParty != null &&
                    !mobileParty.IsGarrison &&
                    !mobileParty.IsPatrolParty &&
                    !mobileParty.IsCaravan &&
                    !mobileParty.IsVillager &&
                    mobileParty.LeaderHero != null &&
                    mobileParty.LeaderHero.Clan != null)
                {
                    AddLeadershipAndStewardBonus(mobileParty.LeaderHero, ref sizeLimit);
                }
            }

            return sizeLimit;
        }

        public override int GetAssumedPartySizeForLordParty(Hero leaderHero, IFaction partyMapFaction, Clan actualClan)
        {
            int assumedSize = base.GetAssumedPartySizeForLordParty(leaderHero, partyMapFaction, actualClan);
            if (leaderHero != null && leaderHero.Clan != null)
            {
                assumedSize += CalculateLeadershipAndStewardBonus(leaderHero);
            }

            return assumedSize;
        }

        private static int CalculateLeadershipAndStewardBonus(Hero leader)
        {
            int leadershipSkill = leader.GetSkillValue(DefaultSkills.Leadership);
            int stewardSkill = leader.GetSkillValue(DefaultSkills.Steward);
            float bonus = (leadershipSkill * SkillBonusRatio) + (stewardSkill * SkillBonusRatio);
            return Util.Round(bonus);
        }

        private static void AddLeadershipAndStewardBonus(Hero leader, ref ExplainedNumber sizeLimit)
        {
            int bonus = CalculateLeadershipAndStewardBonus(leader);
            if (bonus > 0)
            {
                sizeLimit.Add(bonus, new TextObject("{=GrindTweaks_SkillPartySize}Leadership & Steward Bonus"));
            }
        }
    }

    /// <summary>
    /// Doubles XP gains for non-hero troops across all combat and training activities.
    /// </summary>
    public sealed class ModdedCombatXpModel : DefaultCombatXpModel
    {
        private const float NonHeroTroopXpMultiplier = 2.0f;

        public override ExplainedNumber GetXpFromHit(
            CharacterObject attackerTroop,
            CharacterObject captain,
            CharacterObject attackedTroop,
            PartyBase attackerParty,
            int damage,
            bool isFatal,
            MissionTypeEnum missionType)
        {
            ExplainedNumber xpToGain = base.GetXpFromHit(
                attackerTroop,
                captain,
                attackedTroop,
                attackerParty,
                damage,
                isFatal,
                missionType);

            if (attackerTroop != null && !attackerTroop.IsHero)
            {
                xpToGain.AddFactor(
                    NonHeroTroopXpMultiplier - 1f,
                    new TextObject("{=GrindTweaks_TroopXp}Grind Tweaks (2x Troop XP)"));
            }

            return xpToGain;
        }
    }

    /// <summary>
    /// Applies 2x XP multiplier specifically to party training and battle experience for non-hero troops.
    /// </summary>
    public sealed class ModdedPartyTrainingModel : DefaultPartyTrainingModel
    {
        private const float NonHeroTroopXpMultiplier = 2.0f;

        public override int GetXpReward(CharacterObject character)
        {
            int baseXp = base.GetXpReward(character);
            return ApplyMultiplier(baseXp, character);
        }

        public override int GenerateSharedXp(CharacterObject troop, int xp, MobileParty mobileParty)
        {
            int sharedXp = base.GenerateSharedXp(troop, xp, mobileParty);
            return ApplyMultiplier(sharedXp, troop);
        }

        public override ExplainedNumber CalculateXpGainFromBattles(
            FlattenedTroopRosterElement troopRosterElement,
            PartyBase party)
        {
            ExplainedNumber xp = base.CalculateXpGainFromBattles(troopRosterElement, party);

            if (IsNonHero(troopRosterElement.Troop))
            {
                xp.AddFactor(
                    NonHeroTroopXpMultiplier - 1f,
                    new TextObject("{=GrindTweaks_PartyTrainingXp}Grind Tweaks (2x Troop XP)"));
            }

            return xp;
        }

        public override ExplainedNumber GetEffectiveDailyExperience(
            MobileParty mobileParty,
            TroopRosterElement troop)
        {
            ExplainedNumber xp = base.GetEffectiveDailyExperience(mobileParty, troop);

            if (IsNonHero(troop.Character))
            {
                xp.AddFactor(
                    NonHeroTroopXpMultiplier - 1f,
                    new TextObject("{=GrindTweaks_PartyTrainingXp}Grind Tweaks (2x Troop XP)"));
            }

            return xp;
        }

        private static int ApplyMultiplier(int xp, CharacterObject troop)
        {
            return IsNonHero(troop)
                ? Util.Ceiling(xp * NonHeroTroopXpMultiplier)
                : xp;
        }

        private static bool IsNonHero(CharacterObject troop)
        {
            return troop != null && !troop.IsHero;
        }
    }

    /// <summary>
    /// Applies gold cost increase for upgrades that require mount. (2x for normal horse, 8x for war horse)
    /// </summary>
    public sealed class ModdedUpgradeModel : DefaultPartyTroopUpgradeModel
    {
        private const float HorseGoldMul = 2f;
        private const float WarHorseGoldMul = 8f;

        private static readonly TextObject HorseCostText =
            new TextObject("{=GT_HORSE_COST}GrindTweaks Horse requirement");

        private static readonly TextObject WarHorseCostText =
            new TextObject("{=GT_WARHORSE_COST}GrindTweaks Warhorse requirement");

        public override ExplainedNumber GetGoldCostForUpgrade(
            PartyBase party,
            CharacterObject troop,
            CharacterObject upgradeTroop)
        {
            ExplainedNumber cost = base.GetGoldCostForUpgrade(
                party, troop, upgradeTroop);

            EquipmentElement oldHorse = troop.Equipment.GetEquipmentFromSlot(
                EquipmentIndex.Horse);

            EquipmentElement newHorse = upgradeTroop.Equipment.GetEquipmentFromSlot(
                EquipmentIndex.Horse);

            // No horse in the upgraded troop
            if (newHorse.IsEmpty)
                return cost;

            // No horse category change
            if (!oldHorse.IsEmpty && oldHorse.Item.ItemCategory == newHorse.Item.ItemCategory)
                return cost;

            // Defensive check - item with no category, should not happen
            if (newHorse.Item.ItemCategory == null)
                return cost;

            //InformationManager.DisplayMessage(new InformationMessage(
            //    $"Upgrade horse change: {oldHorse.Item.ItemCategory.StringId} -> {newHorse.Item.ItemCategory.StringId} for troop {troop.StringId} -> {upgradeTroop.StringId}" ));

            string categoryId = newHorse.Item.ItemCategory.StringId;

            if (categoryId.Contains("war_horse") || categoryId.Contains("noble_horse"))
            {
                cost.AddFactor(WarHorseGoldMul - 1f, WarHorseCostText);
            }
            else if (categoryId.Contains("horse"))
            {
                cost.AddFactor(HorseGoldMul - 1f, HorseCostText);
            }

            return cost;
        }
    }
}
