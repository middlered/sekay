// Sekai.Live.CharacterRankScoreUpSkillEffect
namespace Sekai.Live;

class CharacterRankScoreUpSkillEffect
{
    public CharacterRankScoreUpSkillEffect(int charaRank, float factor = 1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Live.BaseSkillEffect>(/* … */);
        return Result();
    }

    public void AddCondition(MasterSkillEffect skillEffect, int level)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<Live.CharacterRankScoreUpSkillEffect.SkillCondition>(/* … */);
        if (x21 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B19;
        if (x20 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LE) goto B26;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B30;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #4
        if (ArmCondition.NE) goto B18;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B17;
        goto B18;

    B26:
        if (w8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        // cmp w8, w9
        if (ArmCondition.GT) goto B17;
        goto B18;

    B30:
        // cmp w8, w9
        if (ArmCondition.GT) goto B18;

    B17:
        Live.CharacterRankScoreUpSkillEffect.UpdateSkillConditions(/* … */);

    B18:
        return;

    B14:
        // cmp w8, w9
        if (ArmCondition.LT) goto B17;
        goto B18;

    B8:
        // cmp w8, w9
        if (ArmCondition.GE) goto B17;
        goto B18;

    B19:
        UnresolvedCall();
    }

    public override float CalculateAdditiveScore(INote note, LiveScore score)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.GE) goto B10;

    B8:
        return Result();

    B9:
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.LT) goto B8;

    B10:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B14;
        if (x8 == 0) goto B15;

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public override float CalculateRawScoreFactor(INote note, LiveScore score)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.GE) goto B10;
        goto B14;

    B9:
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.LT) goto B14;

    B10:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B14;
        if (x8 == 0) goto B15;

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public override float CalculateScoreFactor(INote note, LiveScore score)
    {
        CallIndirect(x9);
        return Result();
    }

    public override float GetRawScoreFactor(LiveScore score)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        if (x8 == 0) goto B7;

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public override float GetScoreFactor(LiveScore score)
    {
        CallIndirect(x9);
        return Result();
    }

    private void UpdateSkillConditions(CharacterRankScoreUpSkillEffect.SkillCondition skillCondition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B11;

    B7:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B10;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public override SkillType get_Type()
    {
        return Result();
    }

}
