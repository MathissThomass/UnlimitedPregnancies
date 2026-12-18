using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;

namespace UnlimitedPregnancies.Patch;

// The maternal mortality property receives no hero: the mother has to be captured from the delivery check.
[HarmonyPatch(typeof(PregnancyCampaignBehavior), "CheckOffspringsToDeliver")]
internal static class CheckOffspringsToDeliverPatch
{
    public static Hero DeliveringMother { get; private set; }
    public static int ChildrenCountBeforeDelivery { get; private set; }

    [HarmonyPrefix]
    public static void Prefix(Hero __0)
    {
        DeliveringMother = __0;
        // Read before delivery, otherwise the newborns count as previous births.
        ChildrenCountBeforeDelivery = __0.Children.Count;
    }

    [HarmonyFinalizer]
    public static void Finalizer()
    {
        DeliveringMother = null;
    }
}