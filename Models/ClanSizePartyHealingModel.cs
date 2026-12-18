using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using UnlimitedPregnancies.Rules;
using UnlimitedPregnancies.Settings;
using UnlimitedPregnancies.Utils;

namespace UnlimitedPregnancies.Models;

public class ClanSizePartyHealingModel : DefaultPartyHealingModel
{
    public override float GetSurvivalChance(PartyBase party, CharacterObject agentCharacter, DamageTypes damageType,
        bool canDamageKillEvenIfBlunt, PartyBase enemyParty = null)
    {
        float survivalChance = base.GetSurvivalChance(
            party, agentCharacter, damageType, canDamageKillEvenIfBlunt, enemyParty);
        var hero = agentCharacter.HeroObject;
        var settings = UnlimitedPregnanciesSettings.InstanceOrDefault;

        if (hero?.Clan == null || !settings.IsModEnabled)
        {
            return survivalChance;
        }

        TryEndPregnancy(hero, settings);

        // A certain survival comes from the game rules (blunt damage, death disabled) and must stay certain.
        if (survivalChance >= 1f || !ClanRules.AppliesTo(settings.BattleMortalityTarget, hero))
        {
            return survivalChance;
        }

        float addedDeathRisk = MortalityRules.GetAddedBattleDeathRisk(hero);

        return Math.Max(0f, survivalChance - addedDeathRisk);
    }

    private static void TryEndPregnancy(Hero mother, UnlimitedPregnanciesSettings settings)
    {
        if (!mother.IsPregnant || !ClanRules.AppliesTo(settings.BattleMiscarriageTarget, mother) ||
            MBRandom.RandomFloat >= MortalityRules.GetBattleMiscarriageChance(mother))
        {
            return;
        }

        if (!HeroPregnancyAccess.TryEndPregnancy(mother))
        {
            return;
        }

        if (mother.Clan == Clan.PlayerClan)
        {
            UP_Log.Info(new TextObject("{=UP_log_miscarriage}Miscarriage for {MOTHER_NAME} after being knocked out in battle")
                .SetTextVariable("MOTHER_NAME", mother.Name)
                .ToString());
            
        }
    }
}