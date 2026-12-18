using System;
using MCM.Common;
using TaleWorlds.CampaignSystem;
using UnlimitedPregnancies.Settings;

namespace UnlimitedPregnancies.Rules;

internal static class PregnancyRules
{
    private const float PeakAgeFactor = 1.2f;
    private const float AgeFactorLossPerYear = 0.04f;
    private const float SteepDeclineAge = 35f;
    private const float MaximumPregnancyAge = 45f;
    private static readonly float MinimumPregnancyAge = Campaign.Current.Models.AgeModel.HeroComesOfAge;

    public static bool IsAgeSuitableForPregnancy(Hero hero)
    {
        return hero.Age >= MinimumPregnancyAge && hero.Age <= MaximumPregnancyAge;
    }

    public static float GetAgeFactor(Hero hero)
    {
        var settings = UnlimitedPregnanciesSettings.InstanceOrDefault;

        if (!ClanRules.AppliesTo(settings.AgeTarget, hero))
        {
            return PeakAgeFactor - (hero.Age - MinimumPregnancyAge) * AgeFactorLossPerYear;
        }

        float declineStartAge = settings.FertilityDeclineStartAge;
        float fertilityAtSteepDecline = settings.FertilityAtAge35 / 100f;
        float fertility;

        if (hero.Age <= declineStartAge)
        {
            fertility = 1f;
        }
        else if (hero.Age <= SteepDeclineAge)
        {
            float declineProgress = (hero.Age - declineStartAge) / (SteepDeclineAge - declineStartAge);
            fertility = 1f + (fertilityAtSteepDecline - 1f) * declineProgress;
        }
        else
        {
            float declineProgress =
                Math.Min(1f, (hero.Age - SteepDeclineAge) / (MaximumPregnancyAge - SteepDeclineAge));
            fertility = fertilityAtSteepDecline
                        + (settings.FertilityAtAge45 / 100f - fertilityAtSteepDecline) * declineProgress;
        }

        return PeakAgeFactor * fertility;
    }

    public static float GetClanSizeFactor(Hero hero)
    {
        var settings = UnlimitedPregnanciesSettings.InstanceOrDefault;

        if (!ClanRules.AppliesTo(settings.ClanSizeTarget, hero))
        {
            return 1f;
        }

        return Math.Max(settings.ClanSizeMinimumFertility / 100f,
            1f - ClanRules.GetExcessClanMembers(hero.Clan) /
            ClanRules.GetClanSizeLimit(hero.Clan));
    }

    public static float GetMotherChildrenFactor(Hero hero)
    {
        UnlimitedPregnanciesSettings settings = UnlimitedPregnanciesSettings.InstanceOrDefault;

        if (!ClanRules.AppliesTo(settings.MotherChildrenTarget, hero))
        {
            return 1f;
        }

        float fertility = 1f - hero.Children.Count * settings.FertilityLossPerChild / 100f;

        return Math.Max(settings.MotherChildrenMinimumFertility / 100f, fertility);
    }

    public static float GetMaternalMortalityRisk(Hero mother, int previousChildrenCount)
    {
        UnlimitedPregnanciesSettings settings = UnlimitedPregnanciesSettings.InstanceOrDefault;
        float yearsAboveSteepDecline = Math.Max(0f, mother.Age - SteepDeclineAge);
        float riskPercent = settings.MaternalBaseRisk
                            + yearsAboveSteepDecline * settings.MaternalRiskPerYearAfter35
                            + previousChildrenCount * settings.MaternalRiskPerPreviousBirth;

        return riskPercent / 100f;
    }
}