using System;
using TaleWorlds.CampaignSystem;
using UnlimitedPregnancies.Settings;

namespace UnlimitedPregnancies.Rules;

internal static class MortalityRules
{
    public static float GetDailyChildDeathChance(Hero child)
    {
        var settings = UnlimitedPregnanciesSettings.InstanceOrDefault;
        float yearlyRiskPercent = settings.ChildYearlyRisk
                                  + ClanRules.GetExcessClanMembers(child.Clan) *
                                  settings.ChildRiskPerExtraMember;
        float yearlyRisk = Math.Min(1f, yearlyRiskPercent / 100f);

        // Compounded so that a full year of daily rolls matches the yearly risk shown in the settings.
        return 1f - (float)Math.Pow(1f - yearlyRisk, 1f / CampaignTime.DaysInYear);
    }

    public static float GetAddedBattleDeathRisk(Hero hero)
    {
        var settings = UnlimitedPregnanciesSettings.InstanceOrDefault;
        float addedRiskPercent = ClanRules.GetExcessClanMembers(hero.Clan) *
                                 settings.BattleRiskPerExtraMember;

        return Math.Min(addedRiskPercent, settings.BattleMaximumAddedRisk) / 100f;
    }

    public static float GetBattleMiscarriageChance(Hero mother)
    {
        var settings = UnlimitedPregnanciesSettings.InstanceOrDefault;
        float chancePercent = settings.BattleMiscarriageChance
                              + ClanRules.GetExcessClanMembers(mother.Clan) *
                              settings.BattleMiscarriageRiskPerExtraMember;

        return Math.Min(1f, chancePercent / 100f);
    }
}