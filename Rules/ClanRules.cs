using System;
using MCM.Common;
using TaleWorlds.CampaignSystem;
using UnlimitedPregnancies.Settings;

namespace UnlimitedPregnancies.Rules;

internal static class ClanRules
{
    public static bool AppliesTo(Dropdown<string> targetDropdown, Hero hero)
    {
        switch ((TargetScope)targetDropdown.SelectedIndex)
        {
            case TargetScope.PlayerClan:
                return hero.Clan == Clan.PlayerClan;
            case TargetScope.AiClans:
                return hero.Clan != Clan.PlayerClan;
            case TargetScope.AllClans:
                return true;
            default:
                return false;
        }
    }

    public static float GetExcessClanMembers(Clan clan)
    {
        return Math.Max(0f, clan.AliveLords.Count - GetClanSizeLimit(clan));
    }

    public static float GetClanSizeLimit(Clan clan)
    {
        // The game uses 4 + 4 per clan tier; the per-tier value is configurable here (default 6).
        return 4f + UnlimitedPregnanciesSettings.InstanceOrDefault.ClanSizeMembersPerTier * clan.Tier;
    }
}