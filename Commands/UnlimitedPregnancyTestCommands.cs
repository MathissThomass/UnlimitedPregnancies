using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.Library;
using UnlimitedPregnancies.Utils;

namespace UnlimitedPregnancies.Commands;

public class UnlimitedPregnancyTestCommands
{
    private const string CommandGroup = "UnlimitedPregnancy";

    [CommandLineFunctionality.CommandLineArgumentFunction("give_birth", CommandGroup)]
    public static string GiveBirth(List<string> arguments)
    {
        var errorMessage = string.Empty;
        if (!CampaignCheats.CheckCheatUsage(ref errorMessage))
        {
            return errorMessage;
        }

        var mother = Hero.AllAliveHeroes.FirstOrDefault(hero => hero != Hero.MainHero &&
                                                                hero.Clan == Clan.PlayerClan && hero.IsFemale &&
                                                                !hero.IsChild && hero.Spouse != null);
        if (mother == null)
        {
            return "No married woman was found in the player clan";
        }

        if (!mother.IsPregnant)
        {
            MakePregnantAction.Apply(mother);
        }

        HeroPregnancyAccess.ForceDelivery(mother);

        return mother.IsAlive ? $"{mother.Name} gave birth" : $"{mother.Name} died in labor";
    }
}