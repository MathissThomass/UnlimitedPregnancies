using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using UnlimitedPregnancies.Patch;
using UnlimitedPregnancies.Rules;
using UnlimitedPregnancies.Settings;

namespace UnlimitedPregnancies.Models;

public class ClanPregnancyModel : DefaultPregnancyModel
{
    private const float BaseDailyChance = 0.12f;

    public override float MaternalMortalityProbabilityInLabor
    {
        get
        {
            var mother = CheckOffspringsToDeliverPatch.DeliveringMother;
            var settings = UnlimitedPregnanciesSettings.InstanceOrDefault;

            if (mother == null || !settings.IsModEnabled ||
                !ClanRules.AppliesTo(settings.MaternalMortalityTarget, mother))
            {
                return base.MaternalMortalityProbabilityInLabor;
            }

            return PregnancyRules.GetMaternalMortalityRisk(mother,
                CheckOffspringsToDeliverPatch.ChildrenCountBeforeDelivery);
        }
    }

    public override float GetDailyChanceOfPregnancyForHero(Hero hero)
    {
        if (!UnlimitedPregnanciesSettings.InstanceOrDefault.IsModEnabled)
        {
            return base.GetDailyChanceOfPregnancyForHero(hero);
        }

        float baseChance = 0f;

        if (hero.Spouse != null && PregnancyRules.IsAgeSuitableForPregnancy(hero))
        {
            baseChance = BaseDailyChance
                         * PregnancyRules.GetAgeFactor(hero)
                         * PregnancyRules.GetClanSizeFactor(hero)
                         * PregnancyRules.GetMotherChildrenFactor(hero);
        }

        var pregnancyChance = new ExplainedNumber(baseChance);

        // The game's calculation is replaced, so the Virile bonus it applies must be applied again here.
        if (hero.GetPerkValue(DefaultPerks.Charm.Virile) ||
            hero.Spouse?.GetPerkValue(DefaultPerks.Charm.Virile) == true)
        {
            pregnancyChance.AddFactor(DefaultPerks.Charm.Virile.PrimaryBonus, DefaultPerks.Charm.Virile.Name);
        }

        return pregnancyChance.ResultNumber;
    }
}