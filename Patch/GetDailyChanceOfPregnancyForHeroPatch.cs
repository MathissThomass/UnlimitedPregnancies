using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;

namespace UnlimitedPregnancies.Patch;

[HarmonyPatch(typeof(DefaultPregnancyModel), nameof(DefaultPregnancyModel.GetDailyChanceOfPregnancyForHero))]
internal static class GetDailyChanceOfPregnancyForHeroPatch
{
    [HarmonyPrefix]
    public static bool Prefix(DefaultPregnancyModel __instance, Hero hero, ref float __result)
    {
        var baseNumber = 0f;

        if (hero.Spouse != null && IsHeroAgeSuitableForPregnancy(__instance, hero))
        {
            baseNumber = (1.2f - (hero.Age - 18f) * 0.04f) * 0.12f;
        }

        var explainedNumber = new ExplainedNumber(baseNumber);

        if (hero.GetPerkValue(DefaultPerks.Charm.Virile) ||
            hero.Spouse?.GetPerkValue(DefaultPerks.Charm.Virile) == true)
        {
            explainedNumber.AddFactor(
                DefaultPerks.Charm.Virile.PrimaryBonus,
                DefaultPerks.Charm.Virile.Name);
        }

        __result = explainedNumber.ResultNumber;

        return false;
    }

    private static readonly MethodInfo IsHeroAgeSuitableForPregnancyMethod =
        AccessTools.Method(
            typeof(DefaultPregnancyModel),
            "IsHeroAgeSuitableForPregnancy");

    private static bool IsHeroAgeSuitableForPregnancy(DefaultPregnancyModel instance, Hero hero)
    {
        return (bool)IsHeroAgeSuitableForPregnancyMethod.Invoke(instance, [hero]);
    }
}