// Sekai.Live.LifeConditionScoreSkillEffect
namespace Sekai.Live;

class LifeConditionScoreSkillEffect
{
    public LifeConditionScoreSkillEffect(float factor = 1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Live.BaseSkillEffect>(/* … */);
        return Result();
    }

    public override void Activate()
    {
        return;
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<Live.LifeConditionScoreSkillEffect.SkillCondition>(/* … */);
        if (x23 == 0) goto B7;
        UnresolvedCall();
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B7;
        return;

    B7:
        UnresolvedCall();
    }

    public override float CalculateAdditiveScore(INote note, LiveScore score)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B44;
        // cmn w9, #1
        if (x20 == 0) goto B44;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.GE) goto B11;
        goto B61;

    B10:
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.LT) goto B61;

    B11:
        if (x0 == 0) goto B44;
        goto B14;

    B13:
        if (x0 == 0) goto B44;

    B14:
        // cmp w20, w8
        if (ArmCondition.GE) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B44;
        if (w8 != 0) goto B13;
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B44;
        // cmp w8, #1
        if (ArmCondition.LE) goto B53;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B25;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B29;
        // cmp w8, #4
        if (ArmCondition.NE) goto B13;
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B44;
        // cmp w22, w8
        if (ArmCondition.NE) goto B13;
        goto B40;

    B53:
        if (w8 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B44;
        // cmp w22, w8
        if (ArmCondition.LE) goto B13;
        goto B40;

    B25:
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B44;
        // cmp w22, w8
        if (ArmCondition.GT) goto B13;
        goto B40;

    B29:
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B44;
        // cmp w22, w8
        if (ArmCondition.GE) goto B13;
        goto B40;

    B33:
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B44;
        // cmp w22, w8
        if (ArmCondition.LT) goto B13;

    B40:
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B44;

    B61:
        return Result();

    B44:
        UnresolvedCall();
    }

    public override float CalculateRawScoreFactor(INote note, LiveScore score)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B48;
        // cmn w9, #1
        if (x20 == 0) goto B48;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.GE) goto B11;
        goto B47;

    B10:
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.LT) goto B47;

    B11:
        if (x0 == 0) goto B48;
        goto B14;

    B13:
        if (x0 == 0) goto B48;

    B14:
        // cmp w20, w8
        if (ArmCondition.GE) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B48;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B48;
        // cmp w8, #1
        if (ArmCondition.LE) goto B27;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B33;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B37;
        // cmp w8, #4
        if (ArmCondition.NE) goto B13;
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B48;
        // cmp w22, w8
        if (ArmCondition.NE) goto B13;
        goto B44;

    B27:
        if (w8 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B48;
        // cmp w22, w8
        if (ArmCondition.LE) goto B13;
        goto B44;

    B33:
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B48;
        // cmp w22, w8
        if (ArmCondition.GT) goto B13;
        goto B44;

    B37:
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B48;
        // cmp w22, w8
        if (ArmCondition.GE) goto B13;
        goto B44;

    B41:
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B48;
        // cmp w22, w8
        if (ArmCondition.LT) goto B13;

    B44:
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B48;

    B47:
        return Result();

    B48:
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
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B39;
        goto B5;

    B4:
        if (x0 == 0) goto B39;

    B5:
        // cmp w19, w8
        if (ArmCondition.GE) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LE) goto B18;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B24;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B28;
        // cmp w8, #4
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B39;
        // cmp w21, w8
        if (ArmCondition.NE) goto B4;
        goto B35;

    B18:
        if (w8 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B39;
        // cmp w21, w8
        if (ArmCondition.LE) goto B4;
        goto B35;

    B24:
        if (x0 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B39;
        // cmp w21, w8
        if (ArmCondition.GT) goto B4;
        goto B35;

    B28:
        if (x0 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B39;
        // cmp w21, w8
        if (ArmCondition.GE) goto B4;
        goto B35;

    B32:
        if (x0 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B39;
        // cmp w21, w8
        if (ArmCondition.LT) goto B4;

    B35:
        if (x0 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B39;
        return Result();

    B38:
        return Result();

    B39:
        UnresolvedCall();
    }

    public override float GetScoreFactor(LiveScore score)
    {
        CallIndirect(x9);
        return Result();
    }

    public override SkillType get_Type()
    {
        return Result();
    }

}
