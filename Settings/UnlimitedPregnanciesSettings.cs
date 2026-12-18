using System;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;
using MCM.Common;

namespace UnlimitedPregnancies.Settings;

public class UnlimitedPregnanciesSettings : AttributeGlobalSettings<UnlimitedPregnanciesSettings>
{
    private const string AppliesToName = "{=UP_applies_to}Applies to";
    private const string RiskPerMemberName = "{=UP_risk_per_member}Added risk per member above the limit (%)";

    private const string GeneralGroup = "{=UP_group_general}General";
    private const string ClanSizeGroup = "{=UP_group_clan}Clan size";
    private const string MotherChildrenGroup = "{=UP_group_mother}Children per mother";
    private const string AgeGroup = "{=UP_group_age}Fertility by age";
    private const string MaternalMortalityGroup = "{=UP_group_maternal}Maternal mortality";
    private const string ChildMortalityGroup = "{=UP_group_child}Child mortality";
    private const string BattleMortalityGroup = "{=UP_group_battle}Battle mortality";
    private const string BattleMiscarriageGroup = "{=UP_group_miscarriage}Miscarriage in battle";

    private static readonly Lazy<UnlimitedPregnanciesSettings> DefaultSettings =
        new(() => new UnlimitedPregnanciesSettings());

    // MCM returns no instance when it is not active: the declared default values then apply.
    public static UnlimitedPregnanciesSettings InstanceOrDefault => Instance ?? DefaultSettings.Value;

    public override string Id => "UnlimitedPregnancies";
    public override string DisplayName => "Unlimited Pregnancies";
    public override string FolderName => "UnlimitedPregnancies";
    public override string FormatType => "json";

    [SettingPropertyBool("{=UP_enabled}Enable mod", Order = 0, RequireRestart = false,
        HintText =
            "{=UP_hint_enabled}Replaces the game’s pregnancy chance for all clans.\nDaily chance = 12% x Age x Clan size x Children, increased by the Virile perk (mother or spouse).\nWhen disabled, the game’s default rules apply and the options below are ignored.")]
    [SettingPropertyGroup(GeneralGroup, GroupOrder = -1)]
    public bool IsModEnabled { get; set; } = true;

    [SettingPropertyDropdown(AppliesToName, Order = 0, RequireRestart = false,
        HintText =
            "{=UP_hint_clan}Fertility drops when the clan exceeds its tier limit: 1 - (members above the limit / limit). It never falls below the minimum, and equals 1 when it does not apply.")]
    [SettingPropertyGroup(ClanSizeGroup, GroupOrder = 0)]
    public Dropdown<string> ClanSizeTarget { get; set; } = CreateTargetDropdown();

    [SettingPropertyInteger("{=UP_members_per_tier}Members per clan tier before penalties", 1, 50, Order = 1,
        RequireRestart = false,
        HintText =
            "{=UP_hint_members_per_tier}Sets the number of clan members allowed per clan tier before size-based penalties begin. The base limit is calculated as 4 + this value multiplied by the clan tier. For example, 4 gives a limit of 12 members at tier 2.")]
    [SettingPropertyGroup(ClanSizeGroup)]
    public int ClanSizeMembersPerTier { get; set; } = 6;

    [SettingPropertyInteger("{=UP_min_fertility_clan}Minimum clan size factor (%)", 0, 100, Order = 2,
        RequireRestart = false,
        HintText =
            "{=UP_hint_min_clan}Sets the minimum value of the clan size factor, regardless of how large the clan becomes. For example, 25 means the factor cannot fall below 0.25. 100 disables the clan size penalty.")]
    [SettingPropertyGroup(ClanSizeGroup)]
    public int ClanSizeMinimumFertility { get; set; } = 25;

    [SettingPropertyDropdown(AppliesToName, Order = 0, RequireRestart = false,
        HintText =
            "{=UP_hint_mother}Each previous child lowers fertility: 1 - (number of children x loss per child), down to the minimum. It equals 1 when it does not apply.\n\nThis is a gameplay rule, not a realistic one.")]
    [SettingPropertyGroup(MotherChildrenGroup, GroupOrder = 1)]
    public Dropdown<string> MotherChildrenTarget { get; set; } = CreateTargetDropdown();

    [SettingPropertyInteger("{=UP_loss_per_child}Fertility lost per child (%)", 0, 50, Order = 1,
        RequireRestart = false,
        HintText =
            "{=UP_hint_loss_per_child}Share of the normal chance lost for each child the mother already has. Example: with 20, two children leave 60%.")]
    [SettingPropertyGroup(MotherChildrenGroup)]
    public int FertilityLossPerChild { get; set; } = 10;

    [SettingPropertyInteger("{=UP_min_fertility_mother}Minimum children factor (%)", 0, 100, Order = 2,
        RequireRestart = false,
        HintText =
            "{=UP_hint_min_mother}Sets the minimum value of the mother's children factor, regardless of how many children she has. For example, 25 means the factor cannot fall below 0.25. 100 disables the children penalty.")]
    [SettingPropertyGroup(MotherChildrenGroup)]
    public int MotherChildrenMinimumFertility { get; set; } = 20;

    [SettingPropertyDropdown(AppliesToName, Order = 0, RequireRestart = false,
        HintText =
            "{=UP_hint_age}Replaces the default age curve: 1.2 at 18, minus 0.04 per year, or 1.2 x this curve when it applies. Full fertility, then a decline up to age 45.")]
    [SettingPropertyGroup(AgeGroup, GroupOrder = 2)]
    public Dropdown<string> AgeTarget { get; set; } = CreateTargetDropdown();

    [SettingPropertyInteger("{=UP_decline_age}Age when decline starts", 18, 34, Order = 1, RequireRestart = false,
        HintText =
            "{=UP_hint_decline_age}Up to this age, fertility stays at its maximum, equal to the game’s value at age 18.")]
    [SettingPropertyGroup(AgeGroup)]
    public int FertilityDeclineStartAge { get; set; } = 30;

    [SettingPropertyInteger("{=UP_fertility_35}Fertility at age 35 (%)", 0, 100, Order = 2, RequireRestart = false,
        HintText =
            "{=UP_hint_fertility_35}Share of maximum fertility left at 35. It drops steadily from the age when decline starts.")]
    [SettingPropertyGroup(AgeGroup)]
    public int FertilityAtAge35 { get; set; } = 70;

    [SettingPropertyInteger("{=UP_fertility_45}Fertility at age 45 (%)", 0, 100, Order = 3, RequireRestart = false,
        HintText = "{=UP_hint_fertility_45}Share of maximum fertility left at 45. It drops steadily from age 35.")]
    [SettingPropertyGroup(AgeGroup)]
    public int FertilityAtAge45 { get; set; } = 10;

    [SettingPropertyDropdown(AppliesToName, Order = 0, RequireRestart = false,
        HintText =
            "{=UP_hint_maternal}Replaces the risk of death in labor. It rises after age 35 and with each previous birth.")]
    [SettingPropertyGroup(MaternalMortalityGroup, GroupOrder = 3)]
    public Dropdown<string> MaternalMortalityTarget { get; set; } = CreateTargetDropdown();

    [SettingPropertyFloatingInteger("{=UP_base_risk}Base risk (%)", 0f, 20f, "0.0", Order = 1, RequireRestart = false)]
    [SettingPropertyGroup(MaternalMortalityGroup)]
    public float MaternalBaseRisk { get; set; } = 1.5f;

    [SettingPropertyFloatingInteger("{=UP_risk_per_year}Added risk per year after 35 (%)", 0f, 5f, "0.0",
        Order = 2, RequireRestart = false)]
    [SettingPropertyGroup(MaternalMortalityGroup)]
    public float MaternalRiskPerYearAfter35 { get; set; } = 0.5f;

    [SettingPropertyFloatingInteger("{=UP_risk_per_birth}Added risk per previous birth (%)", 0f, 5f, "0.0",
        Order = 3, RequireRestart = false)]
    [SettingPropertyGroup(MaternalMortalityGroup)]
    public float MaternalRiskPerPreviousBirth { get; set; } = 0.3f;

    [SettingPropertyDropdown(AppliesToName, Order = 0, RequireRestart = false,
        HintText = "{=UP_hint_child}Yearly risk of death for young children, higher in clans above their tier limit.")]
    [SettingPropertyGroup(ChildMortalityGroup, GroupOrder = 4)]
    public Dropdown<string> ChildMortalityTarget { get; set; } = CreateTargetDropdown();

    [SettingPropertyFloatingInteger("{=UP_yearly_risk}Yearly risk (%)", 0f, 20f, "0.0", Order = 1,
        RequireRestart = false)]
    [SettingPropertyGroup(ChildMortalityGroup)]
    public float ChildYearlyRisk { get; set; } = 1.5f;

    [SettingPropertyInteger("{=UP_child_max_age}Maximum age affected", 1, 17, Order = 2, RequireRestart = false)]
    [SettingPropertyGroup(ChildMortalityGroup)]
    public int ChildMortalityMaximumAge { get; set; } = 6;

    [SettingPropertyFloatingInteger(RiskPerMemberName, 0f, 5f, "0.0", Order = 3, RequireRestart = false)]
    [SettingPropertyGroup(ChildMortalityGroup)]
    public float ChildRiskPerExtraMember { get; set; } = 0.1f;

    [SettingPropertyDropdown(AppliesToName, Order = 0, RequireRestart = false,
        HintText =
            "{=UP_hint_battle}Knocked out clan members are more likely to die when the clan exceeds its tier limit.")]
    [SettingPropertyGroup(BattleMortalityGroup, GroupOrder = 5)]
    public Dropdown<string> BattleMortalityTarget { get; set; } = CreateTargetDropdown();

    [SettingPropertyFloatingInteger(RiskPerMemberName, 0f, 5f, "0.0", Order = 1, RequireRestart = false)]
    [SettingPropertyGroup(BattleMortalityGroup)]
    public float BattleRiskPerExtraMember { get; set; } = 0.5f;

    [SettingPropertyInteger("{=UP_max_added_risk}Maximum added risk (%)", 0, 50, Order = 2, RequireRestart = false)]
    [SettingPropertyGroup(BattleMortalityGroup)]
    public int BattleMaximumAddedRisk { get; set; } = 10;

    [SettingPropertyDropdown(AppliesToName, Order = 0, RequireRestart = false,
        HintText =
            "{=UP_hint_miscarriage}Chance that a pregnant clan member loses her child when she is knocked out in battle. The mother's own survival follows the battle mortality rules.")]
    [SettingPropertyGroup(BattleMiscarriageGroup, GroupOrder = 6)]
    public Dropdown<string> BattleMiscarriageTarget { get; set; } = CreateTargetDropdown();

    [SettingPropertyInteger("{=UP_miscarriage_chance}Miscarriage chance (%)", 0, 100, Order = 1,
        RequireRestart = false)]
    [SettingPropertyGroup(BattleMiscarriageGroup)]
    public int BattleMiscarriageChance { get; set; } = 20;

    [SettingPropertyFloatingInteger(RiskPerMemberName, 0f, 5f, "0.0", Order = 2, RequireRestart = false)]
    [SettingPropertyGroup(BattleMiscarriageGroup)]
    public float BattleMiscarriageRiskPerExtraMember { get; set; } = 0.5f;

    private static Dropdown<string> CreateTargetDropdown()
    {
        return new Dropdown<string>(
            [
                "{=UP_target_disabled}Disabled",
                "{=UP_target_player}Player clan",
                "{=UP_target_ai}AI clans",
                "{=UP_target_all}All clans"
            ],
            (int)TargetScope.Disabled);
    }
}