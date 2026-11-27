using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace GrindTweaks
{
    /// <summary>
    /// Initializes and registers all Grind Tweaks models and behaviors on campaign start.
    /// </summary>
    public sealed class SubModule : MBSubModuleBase
    {
        protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
        {
            base.OnGameStart(game, gameStarterObject);

            if (gameStarterObject is CampaignGameStarter campaignStarter)
            {
                // smithing
                campaignStarter.AddModel(new ModdedSmithingModel());
                campaignStarter.AddBehavior(new SmithingRegenAtAllTimesBehavior());

                // main character
                campaignStarter.AddModel(new ModdedCharacterDevelopmentModel());

                // party progression
                campaignStarter.AddModel(new ModdedBattleRewardModel());
                campaignStarter.AddModel(new ModdedPartySizeLimitModel());
                campaignStarter.AddModel(new ModdedTournamentModel());
                campaignStarter.AddModel(new ModdedCombatXpModel());
                campaignStarter.AddModel(new ModdedPartyTrainingModel());
                campaignStarter.AddModel(new ModdedUpgradeModel());

                // combat
                campaignStarter.AddModel(new CustomTwoHandedSliceDamageModel());
            }
        }
    }

    public static class Util
    {
        public static int Ceiling(float f) { return (int)Math.Ceiling(f); }
        public static int Round(float f) { return (int)Math.Round(f); }
    }
}