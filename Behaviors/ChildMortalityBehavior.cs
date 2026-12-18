using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using UnlimitedPregnancies.Rules;
using UnlimitedPregnancies.Settings;
using UnlimitedPregnancies.Utils;

namespace UnlimitedPregnancies.Behaviors;

public class ChildMortalityBehavior : CampaignBehaviorBase
{
    public override void RegisterEvents()
    {
        CampaignEvents.DailyTickHeroEvent.AddNonSerializedListener(this, OnDailyTickHero);
    }

    public override void SyncData(IDataStore dataStore)
    {
    }

    private static void OnDailyTickHero(Hero hero)
    {
        var settings = UnlimitedPregnanciesSettings.InstanceOrDefault;

        if (!settings.IsModEnabled || CampaignOptions.IsLifeDeathCycleDisabled ||
            !hero.IsAlive || !hero.IsChild || hero.Clan == null ||
            (int)hero.Age > settings.ChildMortalityMaximumAge ||
            !ClanRules.AppliesTo(settings.ChildMortalityTarget, hero))
        {
            return;
        }

        if (MBRandom.RandomFloat >= MortalityRules.GetDailyChildDeathChance(hero))
        {
            return;
        }

        bool isPlayerClan = hero.Clan == Clan.PlayerClan;

        if (isPlayerClan)
        {
            UP_Log.Info(new TextObject("{=UP_log_child_death}Child mortality: {CHILD_NAME} dies at age {AGE}")
                .SetTextVariable("CHILD_NAME", hero.Name)
                .SetTextVariable("AGE", (int)hero.Age)
                .ToString());
            
        }

        KillCharacterAction.ApplyByDeathMark(hero, isPlayerClan);
    }
}