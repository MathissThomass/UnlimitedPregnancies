using System.Collections;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;

namespace UnlimitedPregnancies.Utils;

internal static class HeroPregnancyAccess
{
    private static readonly FieldInfo HeroPregnanciesField =
        AccessTools.Field(typeof(PregnancyCampaignBehavior), "_heroPregnancies");

    private static readonly MethodInfo CheckOffspringsToDeliverMethod =
        AccessTools.Method(typeof(PregnancyCampaignBehavior), "CheckOffspringsToDeliver");

    // The pregnancy list and its element type are private to the game, so they are reached by reflection.
    public static bool TryEndPregnancy(Hero mother)
    {
        var motherPregnancy = FindPregnancy(mother);

        if (motherPregnancy == null)
        {
            return false;
        }

        // The pregnancy is dropped without going through the delivery check, so no child is born.
        GetPregnancies().Remove(motherPregnancy);
        mother.IsPregnant = false;

        return true;
    }

    public static void ForceDelivery(Hero mother)
    {
        var motherPregnancy = FindPregnancy(mother);
        Traverse.Create(motherPregnancy).Field("DueDate").SetValue(CampaignTime.Now);

        CheckOffspringsToDeliverMethod.Invoke(GetPregnancyBehavior(), [mother]);
    }

    private static object? FindPregnancy(Hero mother)
    {
        return GetPregnancies().Cast<object>().FirstOrDefault(pregnancy =>
            Traverse.Create(pregnancy).Field("Mother").GetValue<Hero>() == mother);
    }

    private static IList GetPregnancies()
    {
        return (IList)HeroPregnanciesField.GetValue(GetPregnancyBehavior());
    }

    private static PregnancyCampaignBehavior GetPregnancyBehavior()
    {
        return Campaign.Current.GetCampaignBehavior<PregnancyCampaignBehavior>();
    }
}