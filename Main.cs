using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using UnlimitedPregnancies.Behaviors;
using UnlimitedPregnancies.Models;

namespace UnlimitedPregnancies
{
    public class Main : MBSubModuleBase
    {
        private const string ModuleId = "UnlimitedPregnancies";
        private Harmony? _harmony;

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();

            _harmony = new Harmony(ModuleId);
            _harmony.PatchAll();
        }

        protected override void OnSubModuleUnloaded()
        {
            _harmony?.UnpatchAll(ModuleId);

            base.OnSubModuleUnloaded();
        }

        protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
        {
            base.OnGameStart(game, gameStarterObject);

            if (game.GameType is Campaign && gameStarterObject is CampaignGameStarter campaignGameStarter)
            {
                campaignGameStarter.AddBehavior(new ChildMortalityBehavior());
                campaignGameStarter.AddModel(new ClanSizePartyHealingModel());
                campaignGameStarter.AddModel(new ClanPregnancyModel());
            }
        }
    }
}