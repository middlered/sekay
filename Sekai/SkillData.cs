// Sekai.SkillData
namespace Sekai;

class SkillData
{
    public SkillData(IngameLotterySkill skill, LiveDeckData deck, bool isAuto)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B33;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Time.time;
        System.Single.ToString(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x28 == 0) goto B33;
        if (x24 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;
        goto B14;

    B41:
        MasterDataManager.GetMasterSkill(/* … */);
        UnresolvedCall();

    B13:
        // cmp w27, w8
        if (ArmCondition.GE) goto B21;

    B14:
        if (x25 == 0) goto B33;
        if (x0 == 0) goto B33;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (w0 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B33;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x26 != 0) goto B41;

    B33:
        UnresolvedCall();

    B21:

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (x22 == 0) goto B33;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B33;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterSkill(/* … */);
        if (x0 == 0) goto B33;
        _ = MasterSkill.SkillSpriteType;
        if (x8 == 0) goto B33;
        SkillData.Create(/* … */);
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        return Result();
    }

    public SkillData(MultiLivePartyMember member, string randomSeed)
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
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<LiveDeckData>(/* … */);
        UnresolvedCall();
        CallConstructor<MultiLivePartyMemberModel>(/* … */);
        if (x20 == 0) goto B59;
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        if (x1 != 0) goto B55;
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B55:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B59;
        MasterDataManager.GetMasterCard(/* … */);
        if (x24 == 0) goto B59;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B15;

    B56:
        MasterDataManager.GetMasterSkill(/* … */);
        UnresolvedCall();

    B14:
        // cmp w25, w8
        if (ArmCondition.GE) goto B22;

    B15:
        if (x22 == 0) goto B59;
        if (x0 == 0) goto B59;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (w0 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B59;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x23 != 0) goto B56;
        goto B59;

    B22:
        if (x19 == 0) goto B59;
        if (x23 == 0) goto B59;
        _ = MasterSkill.SkillSpriteType;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B59;
        if (x8 == 0) goto B59;
        if (x8 == 0) goto B59;
        System.Int64.ToString(/* … */);
        System.String.op_Inequality(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B59;
        MasterDataManager.GetMasterCard(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        SkillData.Create(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B59;
        UnresolvedCall();
        if (x9 == 0) goto B59;

    B31:
        if (x9 == 0) goto B59;
        // cmp w8, w9
        if (ArmCondition.GE) goto B48;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B59;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B59;
        if (x8 == 0) goto B59;
        // cmp w9, w10
        if (ArmCondition.HS) goto B50;
        if (x0 == 0) goto B59;
        MasterDataManager.GetMasterCard(/* … */);
        if (x26 == 0) goto B59;
        UnresolvedCall();
        if (x8 == 0) goto B59;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x10 == 0) goto B59;
        if (x9 == 0) goto B59;
        // cmp w8, w11
        if (ArmCondition.HS) goto B50;
        if (x10 == 0) goto B59;
        // cmp w8, w11
        if (ArmCondition.HS) goto B50;
        SkillData.Create(/* … */);
        if (x23 == 0) goto B59;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x9 != 0) goto B31;

    B59:
        UnresolvedCall();

    B48:
        if (x23 == 0) goto B59;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        return Result();

    B50:
        UnresolvedCall();
    }

    private List<BaseSkillEffect> Create(MasterSkill skill, int cardId, int level, LiveDeckData deck, int characterRank, bool isOthers, bool isAuto, bool isSubCard = false, int scoreGroupIndex = 0)
    {
        // Generated implementations: 2, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B103;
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

    B103:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x27 == 0) goto B72;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B72;
        SkillData.GetExcludeSpecifiedTypeUnitCount(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w22, #0
        if (x20 == 0) goto B72;
        if (x22 == 0) goto B72;
        // cmp w8, #1
        if (ArmCondition.LT) goto B50;
        goto B109;

    B8:
        if (x0 == 0) goto B123;

    B9:
        Live.CharacterRankScoreUpSkillEffect.AddCondition(/* … */);

    B108:
        // cmp w24, w8
        if (ArmCondition.GE) goto B55;

    B109:
        if (x20 == 0) goto B72;
        UnresolvedCall();
        CallConstructor<Core.Live.SkillEnhance>(/* … */);
        _ = MasterSkillEffect.SkillEffectType;
        // cmp w0, #4
        if (ArmCondition.GT) goto B81;
        // cmp w0, #1
        if (ArmCondition.LE) goto B86;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B16;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B92;
        // cmp w0, #4
        if (ArmCondition.NE) goto B108;
        if (x0 != 0) goto B25;
        UnresolvedCall();
        CallConstructor<Live.LifeConditionScoreSkillEffect>(/* … */);
        if (x25 == 0) goto B72;

    B25:
        Live.LifeConditionScoreSkillEffect.AddCondition(/* … */);
        goto B108;

    B81:
        // cmp w0, #6
        if (ArmCondition.LE) goto B88;
        // cmp w0, #7
        if (ArmCondition.EQ) goto B28;
        // cmp w0, #8
        if (ArmCondition.EQ) goto B32;
        // cmp w0, #9
        if (ArmCondition.NE) goto B108;
        SkillData.IsMatchUnitCountSkillCondition(/* … */);
        if (w0 == 0) goto B108;
        UnresolvedCall();
        CallConstructor<Live.ScoreSkillEffect>(/* … */);
        if (x0 == 0) goto B72;
        goto B118;

    B86:
        if (w0 == 0) goto B116;
        // cmp w0, #1
        if (ArmCondition.NE) goto B108;
        if ((w8 & (1UL << 0)) != 0) goto B108;
        UnresolvedCall();
        CallConstructor<Live.JudgmentSkillEffect>(/* … */);
        if (x21 != 0) goto B115;
        goto B72;

    B88:
        // cmp w0, #5
        if (ArmCondition.EQ) goto B8;
        // cmp w0, #6
        if (ArmCondition.NE) goto B108;
        if (w8 == 0) goto B108;
        goto B116;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B108;
        UnresolvedCall();
        CallConstructor<Live.LifeSkillEffect>(/* … */);
        if (x21 == 0) goto B72;

    B115:
        UnresolvedCall();
        goto B108;

    B28:
        if (w8 == 0) goto B108;

    B116:
        UnresolvedCall();
        CallConstructor<Live.ScoreSkillEffect>(/* … */);
        if (x21 == 0) goto B72;

    B118:
        UnresolvedCall();
        goto B108;

    B92:
        if (x0 != 0) goto B22;
        UnresolvedCall();
        CallConstructor<Live.KeepScoreSkillEffect>(/* … */);
        if (x25 == 0) goto B72;

    B22:
        Live.KeepScoreSkillEffect.AddCondition(/* … */);
        goto B108;

    B32:
        if (x26 != 0) goto B34;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B34:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B72;
        // cmp w8, #2
        if (ArmCondition.LT) goto B108;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B72;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Random>(/* … */);
        if (x25 == 0) goto B72;
        if (x26 == 0) goto B72;
        CallIndirect(x9);
        CallIndirect(x9);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<Live.OtherMemberScoreUpReferenceRateSkillEffect>(/* … */);
        if (x21 == 0) goto B72;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B47;
        goto B108;

    B123:
        UnresolvedCall();
        CallConstructor<Live.CharacterRankScoreUpSkillEffect>(/* … */);
        if (x25 != 0) goto B9;
        goto B72;

    B47:
        if (x26 == 0) goto B72;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x25 == 0) goto B72;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B108;

    B50:

    B55:
        if (x1 == 0) goto B127;
        if (x21 == 0) goto B72;
        UnresolvedCall();
        if (x19 != 0) goto B99;
        goto B129;

    B127:
        if (x19 == 0) goto B129;
        if (x21 == 0) goto B72;

    B99:
        UnresolvedCall();

    B129:
        if (x20 == 0) goto B133;
        if (x21 == 0) goto B72;
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B62;
        goto B141;

    B133:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B135;

    B62:
        if (w8 == 0) goto B137;
        if (x1 != 0) goto B139;
        goto B66;

    B135:
        if (x21 != 0) goto B141;
        goto B72;

    B137:
        UnresolvedCall();
        if (x1 != 0) goto B139;

    B66:
        if (w9 != 0) goto B138;
        UnresolvedCall();

    B138:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B139:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B72;
        UnresolvedCall();

    B141:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B142:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B150;
        if ((w9 & (1UL << 0)) != 0) goto B146;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B147;
        goto B148;

    B146:
        if ((w9 & (1UL << 0)) != 0) goto B148;

    B147:
        UnresolvedCall();

    B148:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B151;
        goto B142;

    B150:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B71:
        return Result();

    B72:
        UnresolvedCall();

    B151:
        UnresolvedCall();
        goto B153;
        goto B153;

    B153:
        // cmp w1, #1
        if (ArmCondition.NE) goto B156;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B71;
        UnresolvedCall();

    B156:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private int GetExcludeSpecifiedTypeUnitCount(int cardId, LiveDeckMember[] members)
    {
        // Generated implementations: 5, 196 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B52;
        if (x19 == 0) goto B13;
        if (w8 == 0) goto B9;
        if (x21 == 0) goto B10;

    B6:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B13;

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B53;

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B6;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B7;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B53;

    B14:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B55;

    B54:
        if ((w9 & (1UL << 0)) != 0) goto B55;

    B20:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B35;

    B22:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B25:
        UnresolvedCall();
        goto B28;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B27:
        if (w8 == 0) goto B25;

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        CP.LogUtility.LogError(/* … */);

    B33:

    B34:
        return Result();

    B35:
        if (x19 == 0) goto B38;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B38;
        CardViewDataBase.GetUnit(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B39;

    B38:

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B43;
        goto B44;

    B56:
        if ((w9 & (1UL << 0)) != 0) goto B44;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        if (x20 != 0) goto B51;
        if (w9 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B51:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        goto B34;

    B52:
        UnresolvedCall();
    }

    private bool IsMatchUnitCountSkillCondition(MasterSkillEffect skillEffect, int unitCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B22;
        _ = MasterSkillEffect.ConditionType;
        // cmp w0, #1
        if (ArmCondition.LE) goto B28;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B5;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B6;
        // cmp w0, #4
        if (ArmCondition.NE) goto B8;
        // cmp w8, w19
        return Result();

    B28:
        if (w0 == 0) goto B7;
        // cmp w0, #1
        if (ArmCondition.NE) goto B8;
        // cmp w8, w19
        return Result();

    B5:
        // cmp w8, w19
        return Result();

    B6:
        // cmp w8, w19
        return Result();

    B7:
        // cmp w8, w19
        return Result();

    B8:
        _ = MasterSkillEffect.ConditionType;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B10:
        if (w8 == 0) goto B20;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B22:
        UnresolvedCall();
    }

    public int get_CardId()
    {
        return Result();
    }

    public int get_Index()
    {
        return Result();
    }

    public bool get_IsReferenceTargetIllustNormal()
    {
        return Result();
    }

    public bool get_IsReferenceTargetIllustNormalForEncore()
    {
        return Result();
    }

    public int get_Level()
    {
        return Result();
    }

    public string get_RandomSeedStr()
    {
        return Result();
    }

    public Nullable<int> get_ReferenceTargetCardId()
    {
        return Result();
    }

    public Nullable<int> get_ReferenceTargetCardIdForEncore()
    {
        return Result();
    }

    public BaseSkillEffect[] get_SkillEffects()
    {
        return Result();
    }

    public SkillSpriteType get_Type()
    {
        return Result();
    }

    public string get_UserId()
    {
        return Result();
    }

    protected void set_CardId(int value)
    {
        return;
    }

    protected void set_Index(int value)
    {
        return;
    }

    protected void set_IsReferenceTargetIllustNormal(bool value)
    {
        return;
    }

    protected void set_IsReferenceTargetIllustNormalForEncore(bool value)
    {
        return;
    }

    protected void set_Level(int value)
    {
        return;
    }

    protected void set_RandomSeedStr(string value)
    {
        TailCall(Unresolved);
    }

    protected void set_ReferenceTargetCardId(Nullable<int> value)
    {
        return;
    }

    protected void set_ReferenceTargetCardIdForEncore(Nullable<int> value)
    {
        return;
    }

    protected void set_SkillEffects(BaseSkillEffect[] value)
    {
        TailCall(Unresolved);
    }

    protected void set_Type(SkillSpriteType value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 7.
}
