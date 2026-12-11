// Sekai.CardUtility
namespace Sekai;

class CardUtility
{
    static CardUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B14;
        if (w8 == 0) goto B13;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B13;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B13;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B13;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B13;
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.LS) goto B13;
        UnresolvedCall();
        // cmp w8, #6
        if (ArmCondition.LS) goto B13;
        UnresolvedCall();
        // tst w8, #0xfffffff8
        if (ArmCondition.EQ) goto B13;
        UnresolvedCall();
        // cmp w8, #8
        if (ArmCondition.LS) goto B13;
        UnresolvedCall();
        TailCall(Unresolved);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    public CardUtility()
    {
        TailCall(System.Object..ctor);
    }

    private static void AddAttributeBonus(MasterAreaItemLevel effect, string cardAttr, ref Dictionary<string, LiveDeckMemberBuff> buffDict, string key, bool isMatchAttr)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B28;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B36;
        if (w22 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // fcmp s0, s8
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // fcmp s0, s8
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // fcmp s0, s8
        goto B16;

    B15:

    B16:
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B25;
        if (x21 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B28;
        goto B36;

    B25:
        UnresolvedCall();
        CallConstructor<LiveDeckMemberBuff>(/* … */);
        if (x21 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B36:
        return;

    B28:
        UnresolvedCall();
    }

    private static void AddUnitBonus(MasterAreaItemLevel effect, string cardUnit, ref Dictionary<string, LiveDeckMemberBuff> buffDict, ref Dictionary<string, LiveDeckMemberBuff> baseDict, string key, bool isMatchUnit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B38:
        if (x20 == 0) goto B28;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B53;
        if (w23 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B16;

    B15:

    B16:
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B41;
        if (x23 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B28;
        goto B42;

    B41:
        UnresolvedCall();
        CallConstructor<LiveDeckMemberBuff>(/* … */);
        if (x23 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B42:
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B51;
        if (x22 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B28;
        goto B53;

    B51:
        UnresolvedCall();
        CallConstructor<LiveDeckMemberBuff>(/* … */);
        if (x22 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B53:
        return;

    B28:
        UnresolvedCall();
    }

    private static int CalculateJudgmentUpSkillValue(int currentValue, MasterSkillEffect skillEffect)
    {
        if (x1 == 0) goto B2;
        _ = MasterSkillEffect.ActivateNotesJudgmentType;
        // cmp w0, w19
        return Result();

    B2:
        UnresolvedCall();
    }

    private static int CalculateLifeRecoverySkillValue(int currentValue, int activateEffectValue)
    {
        // cmp w0, w1
        return Result();
    }

    private static int[] CalculateScoreUpSkillValue(int[] skillValues, int activateEffectValue, MasterSkill skill, MasterSkillEffect skillEffect)
    {
        if (x2 == 0) goto B15;
        // cmp w8, #2
        if (ArmCondition.NE) goto B23;
        if (x3 == 0) goto B15;
        if (x8 == 0) goto B21;
        // cmp w9, #1
        if (ArmCondition.NE) goto B21;
        Core.Live.SkillEnhance.GetMaxEnhanceValue(/* … */);

    B21:
        if (x0 == 0) goto B15;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B16;
        // cmp w9, w8
        if (ArmCondition.GE) goto B22;

    B22:
        return Result();

    B23:
        if (x0 == 0) goto B15;
        if (w8 == 0) goto B16;
        // cmp w8, w1
        if (ArmCondition.GE) goto B22;
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    private static int CalculateSpecialScoreUpSkillValue(int currentValue, int activateEffectValue, MasterSkill skill, int baseScoreEffectValue = 0)
    {
        if (x2 == 0) goto B5;
        // cmp w3, #0
        // cmp w8, w0
        return Result();

    B5:
        UnresolvedCall();
    }

    public static bool CanDoSpecialTraining(MasterCard card)
    {
        if (x0 == 0) goto B11;
        if (w8 == 0) goto B3;
        return Result();

    B3:
        if (w8 == 0) goto B10;
        return Result();

    B10:
        // cmp w8, #0
        return Result();

    B11:
        UnresolvedCall();
    }

    private static bool CheckSkillCharacterRankCondition(MasterSkillEffect skillEffect, int characterRank)
    {
        if (x0 == 0) goto B8;
        _ = MasterSkillEffect.ConditionType;
        // cmp w0, #1
        if (ArmCondition.LE) goto B14;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B5;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B6;
        // cmp w0, #4
        if (ArmCondition.NE) goto B9;
        // cmp w8, w20
        return Result();

    B14:
        if (w0 == 0) goto B7;
        // cmp w0, #1
        if (ArmCondition.NE) goto B9;
        // cmp w8, w20
        return Result();

    B5:
        // cmp w8, w20
        return Result();

    B6:
        // cmp w8, w20
        return Result();

    B7:
        // cmp w8, w20
        return Result();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        _ = MasterSkillEffect.ConditionType;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static byte ConvertAttributeByte(string attribute)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return Result();

    B6:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return Result();

    B8:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return Result();

    B10:
        System.String.op_Equality(/* … */);
        // cmp w0, #0
        return Result();
    }

    private static string ConvertRarityTypeToSkillLevelType(CardRarityType rarity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #5
        return Result();
    }

    public static byte ConvertUnitByte(string unit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return Result();

    B6:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return Result();

    B8:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return Result();

    B10:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        return Result();

    B12:
        System.String.op_Equality(/* … */);
        // cmp w0, #0
        return Result();
    }

    public static UserResource CreateCardThumbnailUserResource(int cardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x20 == 0) goto B4;
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private static int[] CreateSkillValues(MasterSkill skill, int skillLv, int characterRank)
    {
        // Generated implementations: 2, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B104;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B104:
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass89_0>(/* … */);
        if (x21 == 0) goto B103;
        UnresolvedCall();
        if (x20 == 0) goto B103;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x24 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B103;
        // cmp w8, #1
        if (ArmCondition.LT) goto B66;
        goto B75;

    B71:
        // tst x8, #0xfffffffe
        if (ArmCondition.EQ) goto B67;
        // cmp w19, #0

    B73:
        // cmp w8, w24

    B74:
        // cmp w27, w8
        if (ArmCondition.GE) goto B66;

    B75:
        if (x24 == 0) goto B103;
        if (x26 != 0) goto B78;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B78:
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        _ = MasterSkillEffect.SkillEffectType;
        // cmp w0, #4
        if (ArmCondition.GT) goto B86;
        // cmp w0, #2
        if (ArmCondition.GT) goto B90;
        if (w0 == 0) goto B99;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B41;
        // cmp w0, #2
        if (ArmCondition.NE) goto B74;
        if (x22 == 0) goto B103;
        // cmp w8, #2
        if (ArmCondition.LS) goto B67;
        if (x26 == 0) goto B103;
        if (w8 != 0) goto B85;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B67;

    B85:
        // cmp w24, w25
        goto B74;

    B86:
        // cmp w0, #7
        if (ArmCondition.GT) goto B94;
        // cmp w8, #2
        if (ArmCondition.LO) goto B23;
        // cmp w0, #5
        if (ArmCondition.NE) goto B74;
        if (w8 == 0) goto B61;
        CardUtility.CheckSkillCharacterRankCondition(/* … */);
        if (w0 == 0) goto B74;
        goto B56;

    B90:
        if (x22 == 0) goto B103;
        // tst x8, #0xfffffffe
        if (ArmCondition.EQ) goto B67;
        if (x26 == 0) goto B103;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        // tst x8, #0xfffffffe
        if (ArmCondition.EQ) goto B67;
        goto B73;

    B94:
        // cmp w0, #8
        if (ArmCondition.EQ) goto B28;
        // cmp w0, #9
        if (ArmCondition.NE) goto B74;

    B23:
        if (x22 == 0) goto B103;
        // tst x8, #0xfffffffe
        if (ArmCondition.EQ) goto B67;
        if (x26 == 0) goto B103;

    B26:
        if (w9 != 0) goto B71;
        goto B98;

    B28:
        if (x22 == 0) goto B103;
        // tst x8, #0xfffffffe
        if (ArmCondition.EQ) goto B67;
        if (x26 == 0) goto B103;
        if (w9 != 0) goto B71;

    B98:
        UnresolvedCall();
        goto B71;

    B99:
        if (x26 == 0) goto B103;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        CardUtility.CalculateScoreUpSkillValue(/* … */);
        // cmp w8, #2
        if (ArmCondition.NE) goto B74;
        // cmp w19, w25
        if (ArmCondition.GE) goto B74;
        goto B74;

    B41:
        if (x22 == 0) goto B103;
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B67;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        _ = MasterSkillEffect.ActivateNotesJudgmentType;
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B67;
        // cmp w0, w25
        goto B74;

    B61:
        UnresolvedCall();
        CardUtility.CheckSkillCharacterRankCondition(/* … */);
        if (w0 == 0) goto B74;

    B56:
        if (x22 == 0) goto B103;
        // tst x8, #0xfffffffe
        if (ArmCondition.EQ) goto B67;
        if (x26 != 0) goto B26;

    B103:
        UnresolvedCall();

    B66:
        return Result();

    B67:
        UnresolvedCall();
    }

    private static Dictionary<CardList.CellData, int[]> GenerateSkillSortData(List<CardList.CellData> cellDatas)
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B43;

    B56:
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass88_0>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B48;
        UnresolvedCall();
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        if (w9 == 0) goto B53;
        CardUtility.UseDoubleSkill(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;

    B10:
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        if (x24 != 0) goto B18;
        goto B34;

    B53:
        UnresolvedCall();
        CardUtility.UseDoubleSkill(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B15:
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        if (x24 == 0) goto B34;

    B18:
        if (x9 == 0) goto B27;
        if (x9 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B48;
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        CardUtility.CreateSkillValues(/* … */);
        if (x20 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B56;
        goto B43;

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B48;
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B30:
        if (w8 == 0) goto B49;
        UnresolvedCall();
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        goto B42;

    B34:
        if (x8 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B45;

    B36:
        if (w8 == 0) goto B46;

    B37:
        if ((w8 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:

    B42:
        CP.LogUtility.LogError(/* … */);

    B43:
        return Result();

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B37;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static int GetActiveRarityIconCount(CardRarityType rarity)
    {
        // cmp w0, #5
        return Result();
    }

    public static List<LiveDeckMemberBuff> GetAreaItemBuffList(MasterCard card, MasterGameCharacter character, List<MasterAreaItemLevel> effectList, MasterCard[] deckMembers, CardUtility.MultiUnitBonusEvaluation multiUnitEval = (CardUtility.MultiUnitBonusEvaluation)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B127;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B127:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B181;
        if (x8 == 0) goto B131;
        // cmp w23, #1
        if (ArmCondition.EQ) goto B132;
        // cmp w23, #2
        if (ArmCondition.NE) goto B133;
        goto B136;

    B131:
        if (x22 == 0) goto B181;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B132:
        goto B136;

    B133:
        if (w8 != 0) goto B135;
        UnresolvedCall();

    B135:
        DeckUtility.IsMultiUnitDeck(/* … */);

    B136:
        if (x24 == 0) goto B181;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B137:

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if ((w9 & (1UL << 0)) != 0) goto B120;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B138;

    B120:
        if ((w9 & (1UL << 0)) != 0) goto B138;

    B12:
        UnresolvedCall();

    B138:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B178;
        if (w8 == 0) goto B139;
        if (x21 == 0) goto B179;
        // cmp w9, w8
        if (ArmCondition.NE) goto B7;
        if (x22 == 0) goto B180;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B148;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B68;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B67;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B137;
        goto B69;

    B139:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if (w8 == 0) goto B7;
        if (x22 == 0) goto B70;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B151;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B73;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B75;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B137;
        goto B74;

    B23:
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        DeckUtility.CheckAllMemberUnitMatch(/* … */);
        if (x20 == 0) goto B182;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if (w8 != 0) goto B147;
        UnresolvedCall();

    B147:
        CardUtility.AddUnitBonus(/* … */);
        goto B7;

    B148:
        UnresolvedCall();
        CallConstructor<LiveDeckMemberBuff>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B7;

    B31:
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        DeckUtility.CheckAllMemberAttributeMatch(/* … */);
        if (x21 == 0) goto B72;
        if (w8 != 0) goto B150;
        UnresolvedCall();

    B150:
        CardUtility.AddAttributeBonus(/* … */);
        goto B7;

    B151:
        UnresolvedCall();
        CallConstructor<LiveDeckMemberBuff>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B7;

    B38:
        if (x22 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B78;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B79;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B137;
        goto B80;

    B44:
        if (x21 == 0) goto B76;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (w8 != 0) goto B154;
        UnresolvedCall();

    B154:
        CardUtility.AddUnitBonus(/* … */);
        goto B7;

    B49:
        UnresolvedCall();
        CallConstructor<LiveDeckMemberBuff>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B7;

    B50:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B123;

    B155:
        // cmp w20, #0x11
        if (ArmCondition.EQ) goto B53;
        if (w20 != 0) goto B64;

    B53:
        if (x19 == 0) goto B181;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B164;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B164;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B181;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B181;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B181;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B181;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B181;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B181;
        // fcmp s1, s0
        if (ArmCondition.GE) goto B161;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 == 0) goto B181;
        goto B163;

    B161:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 == 0) goto B181;

    B163:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B164:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B63;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B167;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B63;

    B167:
        if (x20 == 0) goto B63;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B181;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B171;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B172;

    B171:
        UnresolvedCall();
        CallConstructor<LiveDeckMemberBuff>(/* … */);

    B172:
        if (x22 == 0) goto B181;
        if (x21 == 0) goto B181;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B181;
        // fcmp s0, s2
        if (ArmCondition.GE) goto B177;
        UnresolvedCall();
        CallConstructor<LiveDeckMemberBuff>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B63;

    B177:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B63:
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);

    B64:
        return Result();

    B178:
        UnresolvedCall();
        goto B81;

    B179:
        UnresolvedCall();
        goto B81;

    B180:
        UnresolvedCall();
        goto B81;

    B181:
        UnresolvedCall();

    B67:
        UnresolvedCall();
        goto B81;

    B68:
        UnresolvedCall();
        goto B81;

    B69:
        UnresolvedCall();
        goto B81;

    B70:
        UnresolvedCall();
        goto B81;

    B182:
        UnresolvedCall();
        goto B81;

    B72:
        UnresolvedCall();
        goto B81;

    B73:
        UnresolvedCall();
        goto B81;

    B74:
        UnresolvedCall();
        goto B81;

    B75:
        UnresolvedCall();
        goto B81;

    B76:
        UnresolvedCall();
        goto B81;

    B77:
        UnresolvedCall();
        goto B81;

    B78:
        UnresolvedCall();
        goto B81;

    B79:
        UnresolvedCall();
        goto B81;

    B80:
        UnresolvedCall();

    B81:
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;

    B121:
        // cmp w1, #1
        if (ArmCondition.NE) goto B124;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B155;

    B123:
        UnresolvedCall();

    B124:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static int GetAreaItemPower(MasterCard masterCard, UserCard userCard, List<LiveDeckMemberBuff> memberAreaItemBuffList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CardUtility.GetTotalPowerBy(/* … */);
        CardUtility.GetTotalPowerBy(/* … */);
        CardUtility.GetTotalPowerBy(/* … */);
        CardUtility.GetAreaItemPowerBy(/* … */);
        CardUtility.GetAreaItemPowerBy(/* … */);
        CardUtility.GetAreaItemPowerBy(/* … */);
        return Result();
    }

    public static int GetAreaItemPower(MasterCard masterCard, UserCard userCard, MasterCard[] deckInfo, CardUtility.MultiUnitBonusEvaluation multiUnitEval = (CardUtility.MultiUnitBonusEvaluation)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x22 != 0) goto B9;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        DeckUtility.GetMainDeckCards(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CardUtility.GetAreaItemBuffList(/* … */);
        TailCall(Sekai.CardUtility.GetAreaItemPower);

    B11:
        UnresolvedCall();
    }

    private static int GetAreaItemPowerBy(int param, List<LiveDeckMemberBuff> memberAreaItemBuffList, CardParameterType paramType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B6:

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (w19 == 0) goto B17;
        // cmp w19, #1
        if (ArmCondition.EQ) goto B19;
        // cmp w19, #2
        if (ArmCondition.NE) goto B7;
        if (x8 == 0) goto B28;
        goto B6;

    B17:
        if (x8 == 0) goto B29;
        goto B6;

    B19:
        if (x8 == 0) goto B30;
        goto B6;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        // fcmp s0, s1
        return Result();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        goto B31;

    B29:
        UnresolvedCall();
        goto B31;

    B30:
        UnresolvedCall();

    B31:
        goto B35;
        goto B35;
        goto B35;
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B42;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static double GetAreaItemRate(MasterAreaItemLevel item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(System.Math.Round);

    B6:
        UnresolvedCall();
    }

    private static int GetBuffPower(MasterCard masterCard, UserCard userCard, CardUtility.MultiUnitBonusEvaluation multiUnitEval = (CardUtility.MultiUnitBonusEvaluation)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CardUtility.GetFixtureBonusLimitRate(/* … */);
        TailCall(Sekai.CardUtility.GetBuffPower);
    }

    private static int GetBuffPower(MasterCard masterCard, UserCard userCard, CardUtility.MultiUnitBonusEvaluation multiUnitEval, float fixtureBonusLimitRate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CardUtility.GetAreaItemPower(/* … */);
        if (w9 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Convert.ToInt32(/* … */);
        CardUtility.GetCharacterRankBonusPower(/* … */);
        CardUtility.GetGateBonus(/* … */);
        CardUtility.GetFixtureBonus(/* … */);
        return Result();
    }

    private static int GetCanvasBonus(int cardId, CardRarityType rarityType)
    {
        // Generated implementations: 2, 184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass45_0>(/* … */);
        if (x19 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x20 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterCardMysekaiCanvasBonus(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<MasterCardMysekaiCanvasBonusModel>(/* … */);
        if (x19 == 0) goto B14;
        _ = MasterCardMysekaiCanvasBonusModel.Exist;
        if (w0 == 0) goto B12;
        _ = MasterCardMysekaiCanvasBonusModel.TotalPowerBonusFixed;

    B12:
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private static int GetCanvasBonusPowerBy(int cardId, CardRarityType rarityType, CardParameterType cardParameterType)
    {
        // Generated implementations: 2, 184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass46_0>(/* … */);
        if (x22 == 0) goto B35;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        if (x20 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B30;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterCardMysekaiCanvasBonus(/* … */);
        if (x0 == 0) goto B30;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<MasterCardMysekaiCanvasBonusModel>(/* … */);
        // cmp w19, #2
        if (ArmCondition.EQ) goto B18;
        // cmp w19, #1
        if (ArmCondition.EQ) goto B15;
        if (w19 != 0) goto B21;
        if (x20 == 0) goto B35;
        _ = MasterCardMysekaiCanvasBonusModel.Exist;
        if (w0 == 0) goto B30;
        _ = MasterCardMysekaiCanvasBonusModel.Power1BonusFixed;
        return Result();

    B15:
        if (x20 == 0) goto B35;
        _ = MasterCardMysekaiCanvasBonusModel.Exist;
        if (w0 == 0) goto B30;
        _ = MasterCardMysekaiCanvasBonusModel.Power2BonusFixed;
        return Result();

    B18:
        if (x20 == 0) goto B35;
        _ = MasterCardMysekaiCanvasBonusModel.Exist;
        if (w0 == 0) goto B30;
        _ = MasterCardMysekaiCanvasBonusModel.Power3BonusFixed;
        return Result();

    B21:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B23:
        if (w8 == 0) goto B33;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        CP.LogUtility.LogError(/* … */);

    B29:

    B30:
        return Result();

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B35:
        UnresolvedCall();
    }

    public static int GetCardLvFromExp(int cardLvMax, int exp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        goto B10;

    B3:
        CardUtility.GetNeedsCardLvUpExp(/* … */);
        // cmp w0, w20
        if (ArmCondition.GT) goto B7;

    B10:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;
        if (w8 != 0) goto B3;
        UnresolvedCall();
        goto B3;

    B7:

    B8:
        return Result();
    }

    public static int GetCardLvMax(CardRarityType rarity, bool isTraining)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterCardRarity(/* … */);
        if (x0 == 0) goto B6;
        if ((w19 & (1UL << 0)) == 0) goto B14;
        // cmp w8, w9
        return Result();

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B8:
        if (w8 == 0) goto B17;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B19:
        UnresolvedCall();
    }

    public static int GetCardLvMax(MasterCard masterCard, bool isTraining)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.CardUtility.GetCardLvMax);

    B5:
        UnresolvedCall();
        TailCall(Sekai.CardUtility.GetCardLvMax);

    B6:
        UnresolvedCall();
    }

    public static int GetCharacterRankBonusPower(MasterCard masterCard, UserCard userCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        UserDataManager.GetCharacter(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.CardUtility.GetCharacterRankBonusPower);

    B7:
        UnresolvedCall();
    }

    public static int GetCharacterRankBonusPower(MasterCard masterCard, UserCard userCard, UserCharacter userCharacter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        if (w8 != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        CardUtility.GetTotalPowerBy(/* … */);
        CardUtility.GetTotalPowerBy(/* … */);
        CardUtility.GetTotalPowerBy(/* … */);
        if (x19 == 0) goto B9;
        CardUtility.GetCharacterRankBonusPowerBy(/* … */);
        CardUtility.GetCharacterRankBonusPowerBy(/* … */);
        CardUtility.GetCharacterRankBonusPowerBy(/* … */);
        return Result();

    B7:
        if (w8 != 0) goto B5;
        goto B4;

    B9:
        UnresolvedCall();
    }

    private static int GetCharacterRankBonusPowerBy(int charaId, int rank, int param, CardParameterType paramType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w22, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w22, #1
        if (ArmCondition.EQ) goto B8;
        if (w22 != 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterCharacterRank(/* … */);
        if (x0 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B16;
        goto B28;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterCharacterRank(/* … */);
        if (x0 == 0) goto B20;
        goto B25;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterCharacterRank(/* … */);
        if (x0 == 0) goto B20;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B16;

    B28:
        UnresolvedCall();

    B16:
        // fcmp s0, s1
        return Result();

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    public static double GetCharacterRankRate(MasterCharacterRank rank)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(System.Math.Round);

    B6:
        UnresolvedCall();
    }

    public static double GetCharacterRankRate(int characterId, int rank)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterCharacterRank(/* … */);
        if (w8 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B5:
        if (x19 == 0) goto B11;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(System.Math.Round);

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B10:
        UnresolvedCall();
        if (x19 != 0) goto B6;

    B11:
        UnresolvedCall();
    }

    public static MasterSkill GetCurrentSkill(int cardId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B8;
        goto B17;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;

    B8:
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B17;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (w0 == 0) goto B15;
        if (w8 == 0) goto B14;
        CardUtility.UseDoubleSkill(/* … */);
        if (w0 == 0) goto B15;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B17;
        MasterDataManager.GetMasterSkill(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        CardUtility.UseDoubleSkill(/* … */);
        if (w0 != 0) goto B12;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        TailCall(Sekai.MasterDataManager.GetMasterSkill);

    B17:
        UnresolvedCall();
    }

    public static int GetCurrentSkillLevel(MasterCard card)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CardUtility.GetUserCard(/* … */);
        if (x0 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CardUtility.GetUserCard(/* … */);
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private static int GetCurrentSumByCharacterRankSkill(MasterSkill skill, List<KeyValuePair<int, MasterSkillEffectDetail>> skillEffectDetails, MasterSkillEffect[] skillEffects, int skillLv, bool isCharacterRankMax, int characterId)
    {
        // Generated implementations: 2, 444 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.LT) goto B36;
        goto B50;

    B40:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B41:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);

    B7:
        // cmp x19, x8
        if (ArmCondition.GE) goto B35;

    B50:
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass102_0>(/* … */);
        // cmp x19, x8
        if (ArmCondition.HS) goto B39;
        if (x27 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B38;
        _ = MasterSkillEffect.SkillEffectType;
        // cmp w0, #5
        if (ArmCondition.EQ) goto B43;
        if (w0 != 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B47;
        if (x26 != 0) goto B41;
        goto B48;

    B43:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        CardUtility.GetScoreUpCharacterRankEffectValue(/* … */);
        goto B7;

    B16:
        if (x8 == 0) goto B38;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B19:
        if (w8 == 0) goto B33;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        CP.LogUtility.LogError(/* … */);
        goto B7;

    B47:
        UnresolvedCall();
        if (x26 != 0) goto B41;

    B48:
        if (w9 != 0) goto B40;
        UnresolvedCall();
        goto B40;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B35:
        goto B37;

    B36:

    B37:
        return Result();

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
    }

    private static int GetCurrentSumByMaxOtherMemberReferenceRateSkill(List<KeyValuePair<int, MasterSkillEffectDetail>> skillEffectDetails, MasterSkillEffect[] skillEffects, int skillLv)
    {
        // Generated implementations: 1, 428 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass104_0>(/* … */);
        if (x21 == 0) goto B42;
        if (x19 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.LT) goto B40;
        goto B49;

    B44:
        CP.LogUtility.LogError(/* … */);

    B7:
        // cmp x25, x8
        if (ArmCondition.GE) goto B39;

    B49:
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass104_1>(/* … */);
        if (x23 == 0) goto B42;
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.HS) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B42;
        _ = MasterSkillEffect.SkillEffectType;
        // cmp w0, #8
        if (ArmCondition.EQ) goto B16;
        if (w0 != 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B19:
        if (x8 == 0) goto B42;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B22:
        if (w8 == 0) goto B37;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B44;
        UnresolvedCall();
        goto B44;

    B46:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B42;
        goto B7;

    B47:
        if ((w9 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B42;
        goto B7;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B39:
        goto B41;

    B40:

    B41:
        return Result();

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
    }

    private static int GetCurrentSumByUnitCountSkill(List<KeyValuePair<int, MasterSkillEffectDetail>> skillEffectDetails, MasterSkillEffect[] skillEffects, int skillLv)
    {
        // Generated implementations: 1, 428 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B56:
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass105_0>(/* … */);
        if (x21 == 0) goto B49;
        if (x19 == 0) goto B49;
        // cmp w8, #1
        if (ArmCondition.LT) goto B47;
        goto B57;

    B51:
        CP.LogUtility.LogError(/* … */);

    B7:
        // cmp x25, x8
        if (ArmCondition.GE) goto B46;

    B57:
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass105_1>(/* … */);
        if (x23 == 0) goto B49;
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.HS) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B49;
        _ = MasterSkillEffect.SkillEffectType;
        // cmp w0, #9
        if (ArmCondition.EQ) goto B16;
        if (w0 != 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B19:
        if (x8 == 0) goto B49;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B38;
        if ((w8 & (1UL << 0)) == 0) goto B39;

    B22:
        if (w8 == 0) goto B40;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B51;
        UnresolvedCall();
        goto B51;

    B53:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B49;
        goto B7;

    B54:
        if ((w9 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B49;
        // cmp w28, w8
        if (ArmCondition.GE) goto B7;
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B43;
        goto B44;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B55:
        if ((w9 & (1UL << 0)) != 0) goto B44;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B49;
        goto B7;

    B46:
        goto B48;

    B47:

    B48:
        return Result();

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
    }

    public static int GetDefaultParameter(MasterCard masterCard, int cardLv)
    {
        // Generated implementations: 2, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass58_0>(/* … */);
        if (x21 == 0) goto B23;
        if (x19 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.FindAll<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B8;
        if (w9 == 0) goto B27;
        if (x19 != 0) goto B31;
        goto B28;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B23;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B11:
        if (w8 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B14:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B24;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B27:
        UnresolvedCall();
        if (x19 != 0) goto B31;

    B28:
        if (w10 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        TailCall(System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>);

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static int GetDefaultParameterBy(MasterCard masterCard, UserCard userCard, CardParameterType cardParameterType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.CardUtility.GetDefaultParameterBy);

    B6:
        UnresolvedCall();
    }

    public static int GetDefaultParameterBy(MasterCard masterCard, int cardLv, CardParameterType cardParameterType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B28;
        if (x21 == 0) goto B28;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B11;
        goto B28;

    B10:
        CallIndirect(x8);
        if (x0 == 0) goto B28;

    B11:
        // cmp w8, w9
        if (ArmCondition.GE) goto B15;
        if (ArmCondition.HS) goto B29;
        if (x8 == 0) goto B28;
        return Result();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B28;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B18:
        if (w8 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B21:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B24:
        // cmp w8, #2
        if (ArmCondition.LS) goto B29;
        UnresolvedCall();
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string GetDisplaySkillDescription(MasterSkill skill, string description, int skillLv, int characterId, bool isCharacterRankMax = false, string valueFormat = "")
    {
        // Generated implementations: 1, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B20;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B111;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B114;

    B9:
        if (w8 == 0) goto B113;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        goto B19;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B111;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B114;

    B16:
        if (w8 == 0) goto B113;
        UnresolvedCall();
        if (w8 != 0) goto B116;
        UnresolvedCall();

    B116:

    B19:
        goto B118;

    B20:
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B22:
        if (w8 == 0) goto B32;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:

    B118:
        CP.LogUtility.LogError(/* … */);

    B29:
        return Result();

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B34:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        System.String.Join(/* … */);
        System.String.Concat(/* … */);
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        System.Text.RegularExpressions.Regex.Matches(/* … */);
        if (x0 == 0) goto B111;
        _ = System.Text.RegularExpressions.MatchCollection.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B110;
        goto B131;

    B41:
        CP.LogUtility.LogError(/* … */);
        _ = System.Text.RegularExpressions.MatchCollection.Count;
        // cmp w27, w0
        if (ArmCondition.GE) goto B29;

    B131:
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass99_0>(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B111;
        _ = System.Text.RegularExpressions.Capture.Value;
        if (x0 == 0) goto B111;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B111;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B111;
        System.String.IndexOf(/* … */);
        System.String.Substring(/* … */);
        if (x0 == 0) goto B111;
        System.String.Split(/* … */);
        UnresolvedCall();
        CallConstructor<System.Converter<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Array.ConvertAll<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B111;
        UnresolvedCall();
        System.String.Substring(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.FindAll<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B100;
        if (x24 == 0) goto B64;
        if (x8 == 0) goto B64;
        // cmp w8, #1
        if (ArmCondition.LT) goto B85;
        if (x25 == 0) goto B75;
        goto B57;

    B122:

    B123:
        // cmp w24, w8
        if (ArmCondition.GE) goto B85;

    B57:
        if (x21 == 0) goto B111;
        if (x22 == 0) goto B123;
        // cmp w9, #1
        if (ArmCondition.LT) goto B123;
        goto B61;

    B60:
        // cmp w26, w9
        if (ArmCondition.GE) goto B122;

    B61:
        if (x2 == 0) goto B111;
        // cmp w8, w23
        if (ArmCondition.NE) goto B60;
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B60;

    B64:
        UnresolvedCall();
        if (x0 == 0) goto B111;
        UnresolvedCall();
        if (x0 == 0) goto B114;
        if (w8 == 0) goto B113;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B69;
        UnresolvedCall();
        if (x0 == 0) goto B114;

    B69:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B113;
        UnresolvedCall();
        if (x19 == 0) goto B72;
        UnresolvedCall();
        if (x0 == 0) goto B114;

    B72:
        // cmp w8, #2
        if (ArmCondition.LS) goto B113;
        UnresolvedCall();
        if (w8 != 0) goto B41;
        UnresolvedCall();
        goto B41;

    B75:
        goto B126;

    B76:
        // cmp w9, w8
        if (ArmCondition.GE) goto B85;

    B126:
        if (x10 == 0) goto B111;
        if (x13 == 0) goto B76;
        // cmp x11, #0
        // ccmp w11, #1, #8, ne
        if (ArmCondition.LT) goto B76;

    B81:
        if (x2 == 0) goto B111;
        // cmp w14, w23
        if (ArmCondition.EQ) goto B112;
        // cmp w12, w11
        if (ArmCondition.LT) goto B81;
        goto B76;

    B85:
        if (x25 == 0) goto B111;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B88;

    B87:
        UnresolvedCall();

    B88:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B98;
        if ((w9 & (1UL << 0)) != 0) goto B128;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B93;
        goto B129;

    B128:
        if ((w9 & (1UL << 0)) != 0) goto B129;

    B93:
        UnresolvedCall();

    B129:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B96;
        UnresolvedCall();

    B96:
        if ((w8 & (1UL << 0)) != 0) goto B87;
        UnresolvedCall();
        goto B87;

    B98:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B130:

    B100:
        if (w8 != 0) goto B102;
        UnresolvedCall();

    B102:
        CardUtility.GetValueByDataType(/* … */);
        if (x24 == 0) goto B111;
        System.Text.StringBuilder.Replace(/* … */);
        CallIndirect(x9);
        _ = System.Text.RegularExpressions.MatchCollection.Count;
        // cmp w27, w0
        if (ArmCondition.LT) goto B131;
        goto B29;
        goto B107;
        goto B107;

    B107:
        // cmp w1, #1
        if (ArmCondition.NE) goto B115;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B130;
        UnresolvedCall();

    B110:
        goto B29;

    B111:
        UnresolvedCall();

    B112:
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B113:
        UnresolvedCall();

    B114:
        UnresolvedCall();
        UnresolvedCall();

    B115:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string GetDisplaySkillDescriptionFromTo(MasterSkill skill, string description, int fromSkillLv, int toSkillLv, int characterId)
    {
        // Generated implementations: 1, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x26 == 0) goto B20;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B135;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B138;

    B9:
        if (w8 == 0) goto B137;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        goto B19;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B135;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B138;

    B16:
        if (w8 == 0) goto B137;
        UnresolvedCall();
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:

    B19:
        goto B146;

    B20:
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B22:
        if (w8 == 0) goto B32;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B145;
        UnresolvedCall();

    B145:

    B146:
        CP.LogUtility.LogError(/* … */);

    B29:
        return Result();

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B34:
        PaletteUtility.GetColorCode(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        System.String.Join(/* … */);
        System.String.Concat(/* … */);
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        System.Text.RegularExpressions.Regex.Matches(/* … */);
        if (x0 == 0) goto B135;
        _ = System.Text.RegularExpressions.MatchCollection.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B133;
        goto B165;

    B41:
        CP.LogUtility.LogError(/* … */);
        _ = System.Text.RegularExpressions.MatchCollection.Count;
        // cmp w24, w0
        if (ArmCondition.GE) goto B133;

    B165:
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass100_0>(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B135;
        _ = System.Text.RegularExpressions.Capture.Value;
        if (x0 == 0) goto B135;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B135;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B135;
        System.String.IndexOf(/* … */);
        System.String.Substring(/* … */);
        if (x0 == 0) goto B135;
        System.String.Split(/* … */);
        UnresolvedCall();
        CallConstructor<System.Converter<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Array.ConvertAll<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B135;
        UnresolvedCall();
        System.String.Substring(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.FindAll<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B161;
        if (x9 == 0) goto B77;
        if (x8 == 0) goto B77;
        // cmp w8, #1
        if (ArmCondition.LT) goto B88;
        goto B55;

    B152:
        // cmp w25, w8
        if (ArmCondition.GE) goto B88;

    B55:
        if (x27 == 0) goto B135;
        if (x20 == 0) goto B152;
        if (x8 == 0) goto B152;
        // cmp w8, #1
        if (ArmCondition.LT) goto B70;
        if (x19 == 0) goto B66;
        goto B61;

    B60:
        // cmp w26, w8
        if (ArmCondition.GE) goto B154;

    B61:
        if (x2 == 0) goto B135;
        // cmp w9, w22
        if (ArmCondition.NE) goto B60;
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B60;

    B154:
        if (x20 != 0) goto B70;
        goto B135;

    B66:

    B67:
        if (x2 == 0) goto B135;
        // cmp w10, w22
        if (ArmCondition.EQ) goto B136;
        // cmp w9, w8
        if (ArmCondition.LT) goto B67;

    B70:
        // cmp w8, #1
        if (ArmCondition.LT) goto B152;
        goto B73;

    B72:
        // cmp w26, w8
        if (ArmCondition.GE) goto B152;

    B73:
        if (x2 == 0) goto B135;
        // cmp w9, w21
        if (ArmCondition.NE) goto B72;
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B135;
        UnresolvedCall();
        goto B72;

    B77:
        UnresolvedCall();
        if (x0 == 0) goto B135;
        UnresolvedCall();
        if (x0 == 0) goto B138;
        if (w8 == 0) goto B137;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B82;
        UnresolvedCall();
        if (x0 == 0) goto B138;

    B82:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B137;
        UnresolvedCall();
        if (x25 == 0) goto B85;
        UnresolvedCall();
        if (x0 == 0) goto B138;

    B85:
        // cmp w8, #2
        if (ArmCondition.LS) goto B137;
        UnresolvedCall();
        if (w8 != 0) goto B41;
        UnresolvedCall();
        goto B41;

    B88:
        if (x19 == 0) goto B135;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B157;

    B90:
        UnresolvedCall();

    B157:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B101;
        if ((w9 & (1UL << 0)) != 0) goto B158;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B96;
        goto B97;

    B158:
        if ((w9 & (1UL << 0)) != 0) goto B97;

    B96:
        UnresolvedCall();

    B97:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B99;
        UnresolvedCall();

    B99:
        if ((w8 & (1UL << 0)) != 0) goto B90;
        UnresolvedCall();
        goto B90;

    B101:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B102:
        if (x23 == 0) goto B135;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B159;

    B104:
        UnresolvedCall();

    B159:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B115;
        if ((w9 & (1UL << 0)) != 0) goto B160;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B110;
        goto B111;

    B160:
        if ((w9 & (1UL << 0)) != 0) goto B111;

    B110:
        UnresolvedCall();

    B111:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B113;
        UnresolvedCall();

    B113:
        if ((w8 & (1UL << 0)) != 0) goto B104;
        UnresolvedCall();
        goto B104;

    B115:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B161:
        if (w8 != 0) goto B162;
        UnresolvedCall();

    B162:
        CardUtility.GetValueByDataType(/* … */);
        CardUtility.GetValueByDataType(/* … */);
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B120;
        System.String.Format(/* … */);

    B120:
        if (x28 == 0) goto B135;
        System.Text.StringBuilder.Replace(/* … */);
        _ = System.Text.RegularExpressions.MatchCollection.Count;
        // cmp w24, w0
        if (ArmCondition.LT) goto B165;
        goto B133;
        goto B126;
        goto B130;
        goto B126;

    B126:
        // cmp w1, #1
        if (ArmCondition.NE) goto B141;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x25 == 0) goto B161;
        goto B132;
        goto B130;

    B130:
        // cmp w1, #1
        if (ArmCondition.NE) goto B139;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x25 == 0) goto B102;

    B132:
        UnresolvedCall();

    B133:
        if (x28 == 0) goto B135;
        CallIndirect(x9);
        goto B29;

    B135:
        UnresolvedCall();

    B136:
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B137:
        UnresolvedCall();

    B138:
        UnresolvedCall();
        UnresolvedCall();

    B139:
        UnresolvedCall();
        goto B142;

    B141:
        UnresolvedCall();

    B142:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static int GetEffectValueWithMaxEnhance(MasterSkillEffectDetail detail, MasterSkillEffect effect)
    {
        if (x0 == 0) goto B5;
        if (x1 == 0) goto B5;
        if (x0 == 0) goto B4;
        Core.Live.SkillEnhance.GetMaxEnhanceValue(/* … */);

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public static int GetEpisodeReadBonus(MasterCardEpisode userCardEpisode)
    {
        if (x0 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public static int GetEpisodeReadBonus(MasterCardEpisodeModel userCardEpisode)
    {
        if (x0 == 0) goto B2;
        _ = MasterCardEpisodeModel.Power1BonusFixed;
        _ = MasterCardEpisodeModel.Power2BonusFixed;
        _ = MasterCardEpisodeModel.Power3BonusFixed;
        return Result();

    B2:
        UnresolvedCall();
    }

    public static int GetEpisodeReadBonus(UserCardEpisode userCardEpisode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CardUtility.GetEpisodeReadBonusBy(/* … */);
        CardUtility.GetEpisodeReadBonusBy(/* … */);
        CardUtility.GetEpisodeReadBonusBy(/* … */);
        return Result();
    }

    private static int GetEpisodeReadBonusAll(UserCardEpisode userCardEpisode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        // cmp w8, #3
        if (ArmCondition.NE) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterCardEpisode(/* … */);
        if (x0 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B10:
        if (w8 == 0) goto B16;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);

    B14:
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static int GetEpisodeReadBonusBy(UserCardEpisode userCardEpisode, CardParameterType paramType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        // cmp w8, #3
        if (ArmCondition.NE) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterCardEpisode(/* … */);
        if (x0 == 0) goto B10;
        // cmp w19, #2
        if (ArmCondition.EQ) goto B19;
        // cmp w19, #1
        if (ArmCondition.EQ) goto B18;
        if (w19 != 0) goto B17;
        return Result();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B20;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B13:
        if (w8 == 0) goto B21;
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);

    B17:
        return Result();

    B18:
        return Result();

    B19:
        return Result();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static int GetEpisodesReadBonus(UserCard userCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x8 == 0) goto B9;
        goto B6;

    B5:
        CardUtility.GetEpisodeReadBonusAll(/* … */);
        if (x8 == 0) goto B11;

    B6:
        // cmp x22, x9
        if (ArmCondition.GE) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B9:

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    private static int GetEpisodesReadBonusBy(UserCard userCard, CardParameterType paramType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B47;
        if (x21 == 0) goto B45;
        // cmp w8, #1
        if (ArmCondition.LT) goto B45;
        if (w19 == 0) goto B15;
        // cmp w19, #1
        if (ArmCondition.EQ) goto B55;
        // cmp w19, #2
        if (ArmCondition.NE) goto B63;
        goto B51;

    B9:
        CardUtility.GetEpisodeReadBonusBy(/* … */);

    B50:
        // cmp w23, w8
        if (ArmCondition.GE) goto B46;

    B51:
        if (x20 == 0) goto B47;
        // cmp w9, #3
        if (ArmCondition.NE) goto B50;
        if (w8 != 0) goto B9;
        UnresolvedCall();
        goto B9;

    B55:
        goto B11;

    B56:
        CardUtility.GetEpisodeReadBonusBy(/* … */);

    B57:
        // cmp w23, w8
        if (ArmCondition.GE) goto B46;

    B11:
        if (x20 == 0) goto B47;
        // cmp w9, #3
        if (ArmCondition.NE) goto B57;
        if (w8 != 0) goto B56;
        UnresolvedCall();
        goto B56;

    B15:
        goto B60;

    B58:
        CardUtility.GetEpisodeReadBonusBy(/* … */);

    B59:
        // cmp w23, w8
        if (ArmCondition.GE) goto B46;

    B60:
        if (x0 == 0) goto B47;
        // cmp w9, #3
        if (ArmCondition.NE) goto B59;
        if (w9 != 0) goto B58;
        UnresolvedCall();
        goto B58;

    B63:
        goto B32;

    B30:
        CP.LogUtility.LogError(/* … */);

    B31:
        // cmp w20, w8
        if (ArmCondition.GE) goto B45;

    B32:
        if (x9 == 0) goto B47;
        // cmp w9, #3
        if (ArmCondition.NE) goto B31;
        if (x8 == 0) goto B40;
        if ((w8 & (1UL << 0)) == 0) goto B41;

    B36:
        if (w8 == 0) goto B42;

    B37:
        if ((w8 & (1UL << 0)) == 0) goto B43;

    B38:
        if (w8 != 0) goto B30;
        goto B44;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B41:
        UnresolvedCall();
        if (w8 != 0) goto B37;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B44:
        UnresolvedCall();
        goto B30;

    B45:

    B46:
        return Result();

    B47:
        UnresolvedCall();
    }

    private static int GetFixtureBonus(MasterCard masterCard, UserCard userCard, float fixtureBonusLimitRate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass49_0>(/* … */);
        if (x22 == 0) goto B24;
        UnresolvedCall();
        // cmp x8, #0
        // ccmp x19, #0, #4, ne
        if (ArmCondition.NE) goto B5;
        goto B19;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x21 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        goto B9;

    B8:

    B9:
        UnresolvedCall();
        CallConstructor<UserMysekaiFixtureGameCharacterPerformanceBonusModel>(/* … */);
        if (x21 == 0) goto B24;
        _ = UserMysekaiFixtureGameCharacterPerformanceBonusModel.Exist;
        if (w0 != 0) goto B20;
        if (w8 == 0) goto B21;

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B13:
        if (w8 == 0) goto B23;

    B14:
        CardUtility.GetTotalPower(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        // fcmp s0, s1

    B19:
        return Result();

    B20:
        if (w8 != 0) goto B12;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B23:
        UnresolvedCall();
        goto B14;

    B24:
        UnresolvedCall();
    }

    public static int GetFixtureBonus(MasterCard masterCard, UserCard userCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CardUtility.GetFixtureBonusLimitRate(/* … */);
        TailCall(Sekai.CardUtility.GetFixtureBonus);
    }

    public static float GetFixtureBonusLimitRate(bool includeEventLimit = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        EventUtility.GetDisplayableMasterEvent(/* … */);
        if (x0 == 0) goto B6;
        if (w20 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMasterEventMysekaiFixtureGameCharacterPerformanceBonusLimit(/* … */);

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMysekaiFixtureGameCharacterPerformanceBonusLimit(/* … */);
        if (x8 == 0) goto B51;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B12;
        if (x20 == 0) goto B20;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B21;

    B12:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B14:
        if (w8 == 0) goto B29;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        CP.LogUtility.LogError(/* … */);

    B51:
        return Result();

    B20:

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B53;
        if ((w9 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B60;
        goto B61;

    B53:
        if (x19 == 0) goto B32;

    B37:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B55;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B43;
        if ((w9 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B43:
        goto B63;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B59:
        if ((w9 & (1UL << 0)) != 0) goto B61;

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 != 0) goto B37;

    B32:
        if ((w8 & (1UL << 0)) == 0) goto B54;
        goto B55;

    B62:
        if ((w9 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();

    B63:
        // fcmp s9, s0
        Extensions.FloatExtensions.RoundedToDecimalPlaces(/* … */);
        Extensions.FloatExtensions.TruncatedToDecimalPlaces(/* … */);
        return Result();

    B49:
        UnresolvedCall();
    }

    public static float GetFixtureBonusRateSum(int characterId)
    {
        // Generated implementations: 5, 552 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B50:
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass50_0>(/* … */);
        if (x19 == 0) goto B35;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        if (x20 == 0) goto B34;
        if (w8 == 0) goto B9;
        if (x21 == 0) goto B10;

    B7:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B36;
        goto B34;

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B7;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B34;

    B36:
        if (w9 == 0) goto B37;
        if (x20 != 0) goto B41;
        goto B38;

    B37:
        UnresolvedCall();
        if (x20 != 0) goto B41;

    B38:
        if (w10 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B41:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B34;
        if (w8 == 0) goto B34;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B26;
        if (w8 == 0) goto B47;

    B45:
        if (x1 != 0) goto B49;
        goto B17;

    B26:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B45;

    B47:
        UnresolvedCall();
        if (x1 != 0) goto B49;

    B17:
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B49:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        CardUtility.GetFixtureBonusLimitRate(/* … */);
        // fcmp s8, s0

    B34:
        return Result();

    B35:
        UnresolvedCall();
    }

    public static int GetGateBonus(MasterCard masterCard, UserCard userCard)
    {
        // Generated implementations: 4, 184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B56:
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass47_0>(/* … */);
        if (x20 == 0) goto B49;
        if (w8 != 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B49;

    B7:
        if (x21 == 0) goto B49;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B57;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        if (x23 == 0) goto B24;
        if (w8 == 0) goto B51;
        if (x1 != 0) goto B53;
        goto B27;

    B57:
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass47_1>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMysekaiGates(/* … */);
        if (x0 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 != 0) goto B19;
        goto B49;

    B18:
        if (x23 == 0) goto B49;

    B19:
        UnresolvedCall();
        if (x8 == 0) goto B45;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        if (x24 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B31;
        goto B45;

    B24:
        UnresolvedCall();
        if (x8 != 0) goto B31;
        goto B45;

    B51:
        UnresolvedCall();
        if (x1 != 0) goto B53;

    B27:
        if (w9 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B53:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B45;

    B31:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMysekaiGateLevels(/* … */);
        if (x0 == 0) goto B46;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B45;
        // fcmp s0, #0.0
        if (ArmCondition.EQ) goto B45;
        if (w8 == 0) goto B47;
        if ((w8 & (1UL << 0)) == 0) goto B48;

    B37:
        if (x19 == 0) goto B49;

    B38:
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        CardUtility.GetTotalPower(/* … */);
        Extensions.FloatExtensions.TruncatedToDecimalPlaces(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        // fcmp s0, s1
        goto B46;

    B45:

    B46:
        return Result();

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B48:
        UnresolvedCall();
        if (x19 != 0) goto B38;

    B49:
        UnresolvedCall();
    }

    public static MasterCard GetMasterCard(UserCard card)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.MasterDataManager.GetMasterCard);

    B5:
        UnresolvedCall();
    }

    public static MasterCard GetMasterCard(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterCard);

    B4:
        UnresolvedCall();
    }

    private static int GetMasterRankBonus(CardRarityType rarity, int masterRank)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterMasterLessonsOf(/* … */);
        // cmp w19, #1
        if (ArmCondition.LT) goto B11;
        if (x0 == 0) goto B13;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        // cmp w19, w22
        if (ArmCondition.NE) goto B6;
        goto B12;

    B11:

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public static int GetMasterRankBonus(MasterCard card, int currentMasterRank, int nextMasterRank)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, w19
        if (ArmCondition.LE) goto B4;
        goto B15;

    B4:
        if (x21 == 0) goto B16;
        goto B7;

    B6:
        CardUtility.GetMasterRankBonusOneRankOnlyBy(/* … */);
        CardUtility.GetMasterRankBonusOneRankOnlyBy(/* … */);
        CardUtility.GetMasterRankBonusOneRankOnlyBy(/* … */);
        // cmp w20, w19
        if (ArmCondition.GT) goto B15;

    B7:
        if (w8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B9:
        if (w20 == 0) goto B14;

    B10:
        if (w8 != 0) goto B6;
        UnresolvedCall();
        goto B6;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B13:
        UnresolvedCall();
        if (w20 != 0) goto B10;

    B14:
        // cmp w20, w19
        if (ArmCondition.LE) goto B7;

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    private static int GetMasterRankBonusBy(CardRarityType rarity, int masterRank, CardParameterType paramType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterMasterLessonsOf(/* … */);
        // cmp w19, #1
        if (ArmCondition.LT) goto B12;
        // cmp w21, #2
        if (ArmCondition.EQ) goto B18;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B13;
        if (w21 != 0) goto B12;
        if (x20 == 0) goto B23;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B23;
        // cmp w19, w22
        if (ArmCondition.NE) goto B9;
        goto B22;

    B12:
        goto B22;

    B13:
        if (x20 == 0) goto B23;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B23;
        // cmp w19, w22
        if (ArmCondition.NE) goto B15;
        goto B22;

    B18:
        if (x20 == 0) goto B23;

    B20:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B23;
        // cmp w19, w22
        if (ArmCondition.NE) goto B20;

    B22:
        return Result();

    B23:
        UnresolvedCall();
    }

    public static int GetMasterRankBonusOneRankOnly(CardRarityType rarity, int masterRank)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CardUtility.GetMasterRankBonusOneRankOnlyBy(/* … */);
        CardUtility.GetMasterRankBonusOneRankOnlyBy(/* … */);
        CardUtility.GetMasterRankBonusOneRankOnlyBy(/* … */);
        return Result();

    B6:
        return Result();
    }

    public static int GetMasterRankBonusOneRankOnly(MasterCard card, int masterRank)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        if (w8 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B5:
        if (w19 == 0) goto B11;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CardUtility.GetMasterRankBonusOneRankOnlyBy(/* … */);
        CardUtility.GetMasterRankBonusOneRankOnlyBy(/* … */);
        CardUtility.GetMasterRankBonusOneRankOnlyBy(/* … */);
        return Result();

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B10:
        UnresolvedCall();
        if (w19 != 0) goto B6;

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public static int GetMasterRankBonusOneRankOnlyBy(CardRarityType rarity, int masterRank, CardParameterType paramType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass66_0>(/* … */);
        if (x22 == 0) goto B27;
        if (w19 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterMasterLesson(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x22 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w20, #2
        if (ArmCondition.EQ) goto B23;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B19;
        if (w20 != 0) goto B18;
        if (x0 == 0) goto B27;
        // cmp w8, w9
        if (ArmCondition.HS) goto B28;
        if (x8 == 0) goto B27;
        return Result();

    B18:
        return Result();

    B19:
        if (x0 == 0) goto B27;
        // cmp w8, w9
        if (ArmCondition.HS) goto B28;
        if (x8 == 0) goto B27;
        return Result();

    B23:
        if (x0 == 0) goto B27;
        // cmp w8, w9
        if (ArmCondition.HS) goto B28;
        if (x8 == 0) goto B27;
        return Result();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    public static int GetMasterRankBonusOneRankOnlyBy(MasterCard card, int masterRank, CardParameterType paramType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.CardUtility.GetMasterRankBonusOneRankOnlyBy);

    B6:
        UnresolvedCall();
    }

    public static int GetMasterRankLvMax(CardRarityType rarity)
    {
        // Generated implementations: 2, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass32_0>(/* … */);
        if (x20 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterMasterLesson(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        if (x20 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        TailCall(System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>);

    B12:
        UnresolvedCall();
    }

    public static int GetNeedsCardLvUpExp(int cardLv)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterLevel(/* … */);
        if (x0 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B8:
        if (w8 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B11:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B16;
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static int GetNeedsSkillLvUpExp(CardRarityType rarity, int skillLv)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CardUtility.GetSkillMasterLevelMap(/* … */);
        if (x0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CardUtility.GetSkillMasterLevelMap(/* … */);
        if (x0 == 0) goto B3;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B9;
        return Result();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B21;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B12:
        if (w8 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B15:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public static int GetNeedsSkillLvUpExp(MasterCard masterCard, int skillLv)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.CardUtility.GetNeedsSkillLvUpExp);

    B5:
        UnresolvedCall();
        TailCall(Sekai.CardUtility.GetNeedsSkillLvUpExp);

    B6:
        UnresolvedCall();
    }

    public static Texture2D GetOrDefaultCardSupplyLabelResource(MasterCardSupply cardSupply)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        _ = ApiData.MasterCardSupply.CardSupplyType;
        if (w0 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        TailCall(Sekai.AssetManager.LoadAssetBundle<object>);

    B6:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B8:
        if (w8 == 0) goto B17;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);

    B14:
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B19:
        UnresolvedCall();
    }

    public static MasterCardRarity GetRarityInfo(MasterCard card)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.MasterDataManager.GetMasterCardRarity);

    B5:
        UnresolvedCall();
    }

    public static MasterCardRarity GetRarityInfo(UserCard card)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 != 0) goto B8;
        goto B12;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B12;

    B8:
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B12;
        if (x0 == 0) goto B12;
        TailCall(Sekai.MasterDataManager.GetMasterCardRarity);

    B12:
        UnresolvedCall();
    }

    private static int GetScoreUpCharacterRankEffectValue(MasterSkill skill, int characterId, int skillLv, bool isCharacterRankMax)
    {
        // Generated implementations: 4, 188 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass103_0>(/* … */);
        if (x20 == 0) goto B21;
        if ((w21 & (1UL << 0)) == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterLevel(/* … */);
        if (w8 == 0) goto B11;
        if (x22 != 0) goto B15;
        goto B12;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B21;
        goto B16;

    B11:
        UnresolvedCall();
        if (x22 != 0) goto B15;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Max(/* … */);

    B16:
        if (x19 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B20;
        return Result();

    B20:
        return Result();

    B21:
        UnresolvedCall();
    }

    public static int GetScoreUpEffectValue(MasterSkill skill, int skillLv, int characterId)
    {
        // Generated implementations: 5, 396 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B114;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B114:
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass106_0>(/* … */);
        if (x22 == 0) goto B86;
        if (x19 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B86;
        if (x21 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;
        goto B11;

    B10:
        // cmp w27, w8
        if (ArmCondition.GE) goto B26;

    B11:
        if (x21 == 0) goto B86;
        if (x23 == 0) goto B10;
        if (x24 != 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (x2 == 0) goto B10;
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B10;

    B17:
        // cmp w8, #1
        if (ArmCondition.LT) goto B86;
        goto B22;

    B19:
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (x2 != 0) goto B87;

    B21:
        // cmp w19, w8
        if (ArmCondition.GE) goto B26;

    B22:
        if (x20 == 0) goto B86;
        if (x23 == 0) goto B21;
        if (x24 != 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B19;

    B26:
        if (x28 == 0) goto B86;
        if (w8 == 0) goto B38;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x24 != 0) goto B34;
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B34:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B40;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        CardUtility.GetCurrentSumByMaxOtherMemberReferenceRateSkill(/* … */);
        goto B39;

    B38:

    B39:
        return Result();

    B40:
        if (w8 == 0) goto B46;
        if (x1 == 0) goto B47;

    B42:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B50;

    B43:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        CardUtility.GetCurrentSumByUnitCountSkill(/* … */);
        goto B39;

    B46:
        UnresolvedCall();
        if (x1 != 0) goto B42;

    B47:
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B43;

    B50:
        if (w8 == 0) goto B56;
        if (x24 == 0) goto B57;

    B52:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B60;

    B53:
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        CardUtility.GetCurrentSumByCharacterRankSkill(/* … */);
        goto B39;

    B56:
        UnresolvedCall();
        if (x24 != 0) goto B52;

    B57:
        if (w9 != 0) goto B59;
        UnresolvedCall();

    B59:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B53;

    B60:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B61:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B111;
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass106_1>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B66;
        goto B67;

    B65:
        if ((w9 & (1UL << 0)) != 0) goto B67;

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B88;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B61;
        _ = MasterSkillEffect.SkillEffectType;
        if (w0 == 0) goto B79;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B84;
        // cmp w0, #4
        if (ArmCondition.EQ) goto B82;
        _ = MasterSkillEffect.SkillEffectType;
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:
        // cmp w21, #9
        if (ArmCondition.HI) goto B61;
        // tst w8, w9
        if (ArmCondition.EQ) goto B61;
        UnresolvedCall();
        if (x0 == 0) goto B89;

    B78:
        goto B61;

    B79:
        UnresolvedCall();
        if (w8 != 0) goto B81;
        UnresolvedCall();

    B81:
        CardUtility.GetEffectValueWithMaxEnhance(/* … */);
        goto B78;

    B82:
        UnresolvedCall();
        if (x0 == 0) goto B90;
        // cmp w9, w8
        goto B61;

    B84:
        UnresolvedCall();
        if (x0 == 0) goto B91;
        // cmp w9, w8
        goto B61;

    B86:
        UnresolvedCall();

    B87:
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B88:
        UnresolvedCall();
        goto B92;

    B89:
        UnresolvedCall();
        goto B92;

    B90:
        UnresolvedCall();
        goto B92;

    B91:
        UnresolvedCall();

    B92:
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;

    B109:
        // cmp w1, #1
        if (ArmCondition.NE) goto B113;
        UnresolvedCall();
        UnresolvedCall();

    B111:
        UnresolvedCall();
        goto B39;

    B113:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static int GetSkillLvFromExp(CardRarityType rarity, int exp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CardUtility.GetSkillLvMax(/* … */);
        goto B12;

    B5:
        CardUtility.GetNeedsSkillLvUpExp(/* … */);
        // cmp w0, w19
        if (ArmCondition.GT) goto B9;

    B12:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B9:

    B10:
        return Result();
    }

    public static int GetSkillLvFromExp(MasterCard card, int exp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        if (w8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B5:
        if (w8 == 0) goto B15;

    B17:
        CardUtility.GetSkillLvMax(/* … */);
        goto B18;

    B7:
        CardUtility.GetNeedsSkillLvUpExp(/* … */);
        // cmp w0, w19
        if (ArmCondition.GT) goto B11;

    B18:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B12;
        if (w8 != 0) goto B7;
        UnresolvedCall();
        goto B7;

    B11:

    B12:
        return Result();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B15:
        UnresolvedCall();
        goto B17;

    B16:
        UnresolvedCall();
    }

    public static int GetSkillLvMax(CardRarityType rarity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterCardRarity(/* … */);
        if (x0 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B8:
        if (w8 == 0) goto B13;
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static int GetSkillLvMax(MasterCard masterCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.CardUtility.GetSkillLvMax);

    B5:
        UnresolvedCall();
        TailCall(Sekai.CardUtility.GetSkillLvMax);

    B6:
        UnresolvedCall();
    }

    public static Dictionary<int, MasterLevel> GetSkillMasterLevelMap(CardRarityType rarity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterLevelMap(/* … */);
        if (x0 == 0) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CardUtility.ConvertRarityTypeToSkillLevelType(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B16;
        return Result();

    B8:
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B10:
        if (w8 == 0) goto B27;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        goto B24;

    B16:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B18:
        if (w8 == 0) goto B31;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:

    B24:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B33:
        UnresolvedCall();
    }

    public static int GetSortRarityValue(MasterCard a, MasterCard b)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 != 0) goto B8;
        goto B16;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B16;

    B8:
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterCardRarity(/* … */);
        if (x0 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B16;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterCardRarity(/* … */);
        if (x0 == 0) goto B16;
        TailCall(System.Int32.CompareTo);

    B16:
        UnresolvedCall();
    }

    public static int GetSortRarityValue(UserCard a, UserCard b)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CardUtility.GetRarityInfo(/* … */);
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CardUtility.GetRarityInfo(/* … */);
        if (x0 == 0) goto B8;

    B6:
        CardUtility.GetRarityInfo(/* … */);
        if (x0 == 0) goto B8;
        TailCall(System.Int32.CompareTo);

    B8:
        UnresolvedCall();
    }

    public static int GetSpecialTrainingAllBonus(MasterCard masterCard)
    {
        if (x0 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public static int GetSpecialTrainingBonusBy(MasterCard masterCard, CardParameterType paramType)
    {
        // cmp w1, #2
        if (ArmCondition.EQ) goto B7;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B5;
        if (w1 != 0) goto B9;
        if (x0 == 0) goto B10;
        return Result();

    B5:
        if (x0 == 0) goto B10;
        return Result();

    B7:
        if (x0 == 0) goto B10;
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public static int GetTotalPower(MasterCard masterCard, UserCard userCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.CardUtility.GetTotalPower);

    B6:
        UnresolvedCall();
    }

    public static int GetTotalPower(MasterCard masterCard, UserCard userCard, bool includedBuff)
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        TailCall(Sekai.CardUtility.GetTotalPower);
    }

    public static int GetTotalPower(MasterCard masterCard, UserCard userCard, bool includedBuff, CardUtility.MultiUnitBonusEvaluation multiUnitEval)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        if (x20 == 0) goto B10;

    B4:
        if (w8 == 0) goto B11;
        CardUtility.GetTotalPower(/* … */);
        if (w22 != 0) goto B12;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        if (x20 != 0) goto B4;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CardUtility.GetTotalPower(/* … */);
        if (w22 == 0) goto B6;

    B12:
        if (w9 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B14:
        if (w8 == 0) goto B18;

    B15:
        CardUtility.GetFixtureBonusLimitRate(/* … */);
        CardUtility.GetBuffPower(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B18:
        UnresolvedCall();
        goto B15;
    }

    public static int GetTotalPower(MasterCard masterCard, UserCard userCard, bool includedBuff, CardUtility.MultiUnitBonusEvaluation multiUnitEval, float fixtureBonusLimitRate)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        if (x20 == 0) goto B10;

    B4:
        if (w8 == 0) goto B11;
        CardUtility.GetTotalPower(/* … */);
        if (w22 != 0) goto B12;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        if (x20 != 0) goto B4;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CardUtility.GetTotalPower(/* … */);
        if (w22 == 0) goto B6;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CardUtility.GetBuffPower(/* … */);
        return Result();
    }

    public static int GetTotalPower(MasterCard masterCard, UserCard userCard, int cardLv)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CardUtility.GetDefaultParameterBy(/* … */);
        CardUtility.GetDefaultParameterBy(/* … */);
        CardUtility.GetDefaultParameterBy(/* … */);
        CardUtility.GetCanvasBonus(/* … */);
        if (x19 == 0) goto B25;
        System.String.op_Equality(/* … */);
        if (w8 == 0) goto B10;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:

    B10:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CardUtility.GetMasterRankBonus(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x8 == 0) goto B36;
        goto B32;

    B31:
        CardUtility.GetEpisodeReadBonusAll(/* … */);
        if (x8 == 0) goto B25;

    B32:
        // cmp x25, x9
        if (ArmCondition.GE) goto B37;
        if (w8 != 0) goto B31;
        UnresolvedCall();
        goto B31;

    B13:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B15:
        if (w8 == 0) goto B23;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B36:

    B37:
        return Result();

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B25:
        UnresolvedCall();
    }

    public static int GetTotalPowerBy(MasterCard masterCard, UserCard userCard, CardParameterType cardParameterType, bool isIncludeCanvasBonus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B21;
        if (x21 == 0) goto B37;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B39;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        // cmp w19, #2
        if (ArmCondition.EQ) goto B42;
        // cmp w19, #1
        if (ArmCondition.EQ) goto B41;
        if (w19 != 0) goto B39;
        goto B40;

    B39:

    B40:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CardUtility.GetMasterRankBonusBy(/* … */);
        CardUtility.GetEpisodesReadBonusBy(/* … */);
        if (w22 == 0) goto B18;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CardUtility.GetCanvasBonusPowerBy(/* … */);

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CardUtility.GetDefaultParameterBy(/* … */);
        return Result();

    B21:
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B27:
        if (w8 == 0) goto B24;

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B41:
        goto B40;

    B42:
        goto B40;

    B37:
        UnresolvedCall();
    }

    public static int GetTotalPowerIncludeBuff(MasterCard masterCard, UserCard userCard, MasterCard[] masterCards, CardUtility.MultiUnitBonusEvaluation multiUnitEval = (CardUtility.MultiUnitBonusEvaluation)0)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        if (x19 == 0) goto B10;

    B4:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CardUtility.GetTotalPower(/* … */);
        CardUtility.GetAreaItemPower(/* … */);
        CardUtility.GetCharacterRankBonusPower(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CardUtility.GetFixtureBonusLimitRate(/* … */);
        CardUtility.GetFixtureBonus(/* … */);
        CardUtility.GetGateBonus(/* … */);
        return Result();

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        if (x19 != 0) goto B4;

    B10:
        UnresolvedCall();
    }

    public static int GetTotalPowerWithoutCanvasBonus(MasterCard masterCard, int cardLv)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CardUtility.GetDefaultParameter(/* … */);
        if (x19 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CardUtility.GetDefaultParameter(/* … */);
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static UnitType GetUnitTypeOf(MasterCard card)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (w0 == 0) goto B5;
        return Result();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();
    }

    public static UserCard GetUserCard(MasterCard masterCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x19 == 0) goto B20;
        // cmp w9, #1
        if (ArmCondition.LT) goto B13;

    B8:
        if (x0 == 0) goto B16;
        // cmp w10, w11
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B8;
        goto B13;

    B20:
        // cmp w9, #1
        if (ArmCondition.GE) goto B15;

    B13:

    B14:
        return Result();

    B15:

    B16:
        UnresolvedCall();
    }

    private static string GetValueByDataType(string dataType, string valueFormat, MasterSkill skill, List<KeyValuePair<int, MasterSkillEffectDetail>> skillEffectDetails, MasterSkillEffect[] skillEffects, int skillLv, bool isCharacterRankMax, int characterId, string matchStr, string skillEffectIdStr)
    {
        // Generated implementations: 4, 680 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        <PrivateImplementationDetails>.ComputeStringHash(/* … */);
        // cmp w0, w8
        if (ArmCondition.HI) goto B15;
        // cmp w0, w8
        if (ArmCondition.HI) goto B22;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B48;
        // cmp w0, w8
        if (ArmCondition.NE) goto B80;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B80;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x20 != 0) goto B13;
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        System.Single.ToString(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B104;
        goto B105;

    B15:
        // cmp w0, w8
        if (ArmCondition.HI) goto B41;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B56;
        // cmp w0, w8
        if (ArmCondition.NE) goto B80;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B80;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CardUtility.GetCurrentSumByUnitCountSkill(/* … */);
        goto B77;

    B22:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B60;
        // cmp w0, w8
        if (ArmCondition.NE) goto B80;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B80;
        if (x20 == 0) goto B109;
        // cmp w8, #1
        if (ArmCondition.LT) goto B106;
        goto B132;

    B124:

    B28:
        // cmp w8, w9
        if (ArmCondition.GE) goto B106;

    B132:
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass101_0>(/* … */);
        // cmp w8, w9
        if (ArmCondition.HS) goto B110;
        if (x23 == 0) goto B109;
        UnresolvedCall();
        if (x8 == 0) goto B109;
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B116;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B37;
        goto B126;

    B116:
        if ((w9 & (1UL << 0)) != 0) goto B126;

    B37:
        UnresolvedCall();

    B126:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B128;
        UnresolvedCall();

    B128:
        if (x23 == 0) goto B109;
        if (x22 == 0) goto B109;
        if (x0 == 0) goto B124;
        Core.Live.SkillEnhance.GetMaxEnhanceValue(/* … */);
        goto B124;

    B41:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B122;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B65;
        // cmp w0, w8
        if (ArmCondition.NE) goto B80;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B80;
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        CardUtility.GetScoreUpCharacterRankEffectValue(/* … */);
        goto B77;

    B48:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B80;
        if (x20 == 0) goto B109;
        // cmp w8, #1
        if (ArmCondition.LT) goto B107;
        goto B53;

    B52:
        if (ArmCondition.EQ) goto B108;

    B53:
        if (x12 == 0) goto B109;
        if (x12 == 0) goto B52;
        goto B52;

    B56:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B80;
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        CardUtility.GetCurrentSumByMaxOtherMemberReferenceRateSkill(/* … */);
        goto B77;

    B60:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B80;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B109;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B109;
        _ = MasterGameCharacter.FullName;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B104;
        goto B105;

    B65:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B80;
        if (w8 != 0) goto B121;
        UnresolvedCall();

    B121:
        CardUtility.GetCurrentSumByCharacterRankSkill(/* … */);
        goto B77;

    B122:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B80;
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        if (x20 != 0) goto B123;
        if (w9 != 0) goto B71;
        UnresolvedCall();

    B71:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B123:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);

    B77:

    B78:
        System.Int32.ToString(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B104;
        goto B105;

    B80:
        UnresolvedCall();
        if (x0 == 0) goto B109;
        if (x24 == 0) goto B83;
        UnresolvedCall();
        if (x0 == 0) goto B111;

    B83:
        if (w8 == 0) goto B110;
        UnresolvedCall();
        if (x23 == 0) goto B109;
        UnresolvedCall();
        if (x0 == 0) goto B87;
        UnresolvedCall();
        if (x0 == 0) goto B111;

    B87:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B110;
        UnresolvedCall();
        if (w8 == 0) goto B92;
        if (x24 == 0) goto B93;

    B90:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B96;
        goto B97;

    B92:
        UnresolvedCall();
        if (x24 != 0) goto B90;

    B93:
        if (w9 != 0) goto B95;
        UnresolvedCall();

    B95:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B97;

    B96:
        UnresolvedCall();
        if (x0 == 0) goto B111;

    B97:
        // cmp w8, #2
        if (ArmCondition.LS) goto B110;
        UnresolvedCall();
        if (x20 == 0) goto B100;
        UnresolvedCall();
        if (x0 == 0) goto B111;

    B100:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B110;
        UnresolvedCall();
        if (w8 != 0) goto B103;
        UnresolvedCall();

    B103:
        CP.LogUtility.LogError(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B105;

    B104:
        System.String.Format(/* … */);

    B105:
        return Result();

    B106:
        goto B78;

    B107:

    B108:
        goto B78;

    B109:
        UnresolvedCall();

    B110:
        UnresolvedCall();

    B111:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsAlreadyHaveFilteringTarget(MasterCard masterCard, CharaTicketItemFilterDialog.FilterAlreadyHave filterAlreadyHave)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        UserDataManager.GetCard(/* … */);
        if (w19 == 0) goto B6;
        // cmp w19, #1
        // ccmp x0, #0, #0, eq
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static bool IsAttributeFilteringTarget(MasterCard masterCard, CardList.FilterAttribute filterAttribute)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CardUtility.ConvertAttributeByte(/* … */);
        // cmp w19, #0
        // ccmp w0, w19, #4, ne
        return Result();

    B6:
        UnresolvedCall();
    }

    private static bool IsBloomLimited(MasterGachaDetail cardDetail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        // cmp w8, #2
        if (ArmCondition.NE) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterCardSupply(/* … */);
        if (x0 == 0) goto B9;
        _ = ApiData.MasterCardSupply.CardSupplyType;
        // cmp w0, #3

    B9:
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public static bool IsCardLvMax(UserCard userCard, MasterCard masterCard, bool isTrainig)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B11;
        if (x20 == 0) goto B11;
        if (w8 == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B6:
        if (w8 == 0) goto B10;

    B7:
        CardUtility.GetCardLvMax(/* … */);
        // cmp w0, w21
        return Result();

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B10:
        UnresolvedCall();
        goto B7;

    B11:
        UnresolvedCall();
    }

    public static bool IsCardLvMax(int cardLv, CardRarityType rarity, bool isTrainig)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CardUtility.GetCardLvMax(/* … */);
        // cmp w0, w19
        return Result();
    }

    public static bool IsCharacterFilteringTarget(MasterCard masterCard, int[] unCheckedCharacterIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        if (x20 == 0) goto B6;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private static bool IsColorfulLimited(MasterGachaDetail cardDetail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        // cmp w8, #2
        if (ArmCondition.NE) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterCardSupply(/* … */);
        if (x0 == 0) goto B9;
        _ = ApiData.MasterCardSupply.CardSupplyType;
        // cmp w0, #2

    B9:
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public static bool IsCostumeFilteringTarget(int cardId, CardList.FilterCostumeType[] targetCostumeTypes)
    {
        // Generated implementations: 3, 172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterCardCostume3DList(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x21 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B18;
        if (x23 != 0) goto B22;
        goto B19;

    B18:
        UnresolvedCall();
        if (x23 != 0) goto B22;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B32;
        if (w8 == 0) goto B29;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        if (w8 != 0) goto B27;

    B29:

    B30:
        return Result();

    B27:
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B30;

    B26:
        goto B30;

    B31:
        UnresolvedCall();
    }

    public static bool IsDefaultImage(string defaultImage)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(System.String.op_Inequality);
    }

    public static bool IsFilteringTarget(MasterGachaDetail cardDetail, CharaTicketItemFilterDialog.SettingData settingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B19;
        if (w8 == 0) goto B6;
        CardUtility.IsFilteringTarget(/* … */);
        if (w0 != 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        CardUtility.IsFilteringTarget(/* … */);
        if (w0 == 0) goto B5;

    B7:
        if (x20 == 0) goto B19;
        // cmp w8, #2
        if (ArmCondition.GT) goto B24;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #2
        if (ArmCondition.NE) goto B5;
        if (w8 == 0) goto B18;
        TailCall(Sekai.CardUtility.IsBloomLimited);

    B24:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B16;
        // cmp w8, #3
        if (ArmCondition.NE) goto B5;
        // cmp w8, #1
        return Result();

    B10:
        if (w8 == 0) goto B17;
        TailCall(Sekai.CardUtility.IsColorfulLimited);

    B16:
        // cmp w8, #4
        return Result();

    B18:
        UnresolvedCall();
        TailCall(Sekai.CardUtility.IsBloomLimited);

    B17:
        UnresolvedCall();
        TailCall(Sekai.CardUtility.IsColorfulLimited);

    B19:
        UnresolvedCall();
    }

    public static bool IsFilteringTarget(int cardId, CharaTicketItemFilterDialog.SettingData settingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B18;
        if (x19 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B20;
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        CardUtility.ConvertUnitByte(/* … */);
        CardUtility.ConvertUnitByte(/* … */);
        if (w23 == 0) goto B11;
        // cmp w23, w21
        // ccmp w23, w0, #4, ne
        if (ArmCondition.NE) goto B18;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CardUtility.ConvertAttributeByte(/* … */);
        if (w23 == 0) goto B15;
        // cmp w23, w0
        if (ArmCondition.NE) goto B18;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        UserDataManager.GetCard(/* … */);
        if (x0 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;

    B18:
        return Result();

    B26:
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        TailCall(Sekai.CardUtility.IsCostumeFilteringTarget);

    B20:
        UnresolvedCall();
    }

    public static bool IsMasterLvMax(UserCard userCard, MasterCard masterCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterMasterLesson(/* … */);
        if (x0 == 0) goto B18;
        // cmp w8, #1
        if (x20 == 0) goto B11;
        if (ArmCondition.LT) goto B15;
        goto B8;

    B22:
        // cmp w25, w8
        if (ArmCondition.GE) goto B13;

    B8:
        if (x22 == 0) goto B18;
        _ = MasterMasterLesson.CardRarityType;
        // cmp w0, w8
        if (ArmCondition.NE) goto B22;
        // cmp w24, w8
        goto B22;

    B11:
        if (ArmCondition.GE) goto B17;

    B13:
        if (x19 == 0) goto B18;

    B24:
        // cmp w8, w24
        return Result();

    B15:
        if (x19 != 0) goto B24;
        goto B18;

    B17:
        if (x0 != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        _ = MasterMasterLesson.CardRarityType;
        UnresolvedCall();
    }

    private static bool IsScoreUpEffectType(SkillEffectType type)
    {
        // cmp w0, #0
        // ccmp w8, #7, #0, ne
        return Result();
    }

    public static bool IsSkillLvMax(CardRarityType rarity, UserCard userCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if (w8 == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        CardUtility.GetSkillLvMax(/* … */);
        // cmp w0, w20
        return Result();

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        goto B6;

    B10:
        UnresolvedCall();
    }

    public static bool IsSkillLvMax(CardRarityType rarity, int skillLv)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CardUtility.GetSkillLvMax(/* … */);
        // cmp w0, w19
        return Result();
    }

    public static bool IsSkillLvMax(UserCard userCard, MasterCard masterCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x20 == 0) goto B11;
        if (w8 == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B6:
        if (w8 == 0) goto B10;

    B7:
        CardUtility.GetSkillLvMax(/* … */);
        // cmp w0, w20
        return Result();

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B10:
        UnresolvedCall();
        goto B7;

    B11:
        UnresolvedCall();
    }

    public static bool IsUnitFilteringTarget(MasterCard masterCard, CardList.FilterUnit filterUnit)
    {
        if (w1 == 0) goto B27;
        CharacterUtility.FilterTypeToUnitType(/* … */);
        if (x19 == 0) goto B9;
        CharacterUtility.GetCharacterUnitType(/* … */);
        // cmp w20, w0
        if (ArmCondition.NE) goto B28;

    B27:
        return Result();

    B28:
        // cmp w20, w8
        return Result();

    B9:
        UnresolvedCall();
    }

    private static int SkillFilterTypeToSortSkillEffect(SkillFilterType type)
    {
        // cmp w8, #2
        if (ArmCondition.HI) goto B2;
        return Result();

    B2:
        return Result();
    }

    public static IOrderedEnumerable<CardList.CellData> SortSkillEffectOrderBy(List<CardList.CellData> cellDatas, SkillFilterType[] unCheckedFilterSkillTypes)
    {
        // Generated implementations: 5, 800 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass86_0>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CardUtility.GenerateSkillSortData(/* … */);
        if (x19 == 0) goto B6;
        UnresolvedCall();
        CardUtility.SortSkillEffectPriority(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
    }

    public static IOrderedEnumerable<CardList.CellData> SortSkillEffectOrderByDescending(List<CardList.CellData> cellDatas, SkillFilterType[] unCheckedFilterSkillTypes)
    {
        // Generated implementations: 5, 800 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<CardUtility.<>c__DisplayClass87_0>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CardUtility.GenerateSkillSortData(/* … */);
        if (x19 == 0) goto B6;
        UnresolvedCall();
        CardUtility.SortSkillEffectPriority(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
    }

    private static int[] SortSkillEffectPriority(SkillFilterType[] unCheckedFilterSkillTypes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B50;
        if (x0 == 0) goto B13;
        // cmp w10, #1
        if (ArmCondition.LT) goto B24;
        if (w8 == 0) goto B59;

    B56:
        // cmp w12, #2
        if (ArmCondition.HI) goto B9;
        goto B57;

    B9:

    B57:
        // cmp x12, x9
        if (ArmCondition.HS) goto B51;
        // cmp x8, x10
        if (ArmCondition.LO) goto B56;
        goto B24;

    B13:
        // cmp w10, #1
        if (ArmCondition.LT) goto B24;
        if (w8 != 0) goto B50;
        UnresolvedCall();
        goto B50;

    B59:

    B17:
        if (w8 == 0) goto B20;
        // cmp w8, #2
        if (ArmCondition.HI) goto B21;

    B19:
        goto B22;

    B20:
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B19;

    B21:

    B22:
        // cmp x8, x9
        if (ArmCondition.HS) goto B51;
        // cmp x25, x8
        if (ArmCondition.LT) goto B17;

    B24:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B50;
        // cmp w8, #1
        if (ArmCondition.LT) goto B48;
        if (x20 == 0) goto B64;
        goto B63;

    B62:
        // cmp x22, w8, sxtw
        if (ArmCondition.GE) goto B36;

    B63:
        if ((w9 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        goto B62;

    B64:
        // cmp w9, #1
        if (ArmCondition.NE) goto B50;
        // cmp x9, #2
        if (ArmCondition.LO) goto B72;

    B67:
        // cmp w12, #1
        if (ArmCondition.NE) goto B50;
        // cmp x11, x9
        if (ArmCondition.LO) goto B67;

    B36:
        // cmp w8, #1
        if (ArmCondition.LT) goto B48;
        if (x20 == 0) goto B72;
        goto B71;

    B70:
        // cmp x22, w8, sxtw
        if (ArmCondition.GE) goto B48;

    B71:
        // cmp w9, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        goto B70;

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B50;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B50;

    B75:
        if ((w11 & (1UL << 0)) != 0) goto B50;
        // cmp x10, x8
        if (ArmCondition.LO) goto B75;

    B48:
        if (x20 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
    }

    public static bool UseDoubleSkill(int cardId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B8;
        goto B14;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;

    B8:
        MasterDataManager.GetMasterCard(/* … */);
        CardUtility.GetUserCard(/* … */);
        if (x20 == 0) goto B14;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (w0 == 0) goto B13;
        if (x19 == 0) goto B14;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 3.
}
