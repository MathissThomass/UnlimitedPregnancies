using HarmonyLib;
using TaleWorlds.MountAndBlade;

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
    }
}