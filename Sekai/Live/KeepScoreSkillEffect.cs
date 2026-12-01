// Sekai.Live.KeepScoreSkillEffect
namespace Sekai.Live;

class KeepScoreSkillEffect
{
    public KeepScoreSkillEffect(float factor = 1)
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
        if (x21 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<Live.KeepScoreSkillEffect.SkillCondition>(/* … */);
        if (x8 == 0) goto B6;
        if (x23 != 0) goto B7;
        goto B11;

    B6:
        if (x23 == 0) goto B11;

    B7:
        // cmp w9, w10
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x20 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B11;
        return;

    B11:
        UnresolvedCall();
    }

    public override float CalculateAdditiveScore(INote note, LiveScore score)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B70;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.NE) goto B10;
        goto B48;

    B9:
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.EQ) goto B48;

    B10:
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.NE) goto B17;
        goto B48;

    B16:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.EQ) goto B48;

    B17:
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B24;
        goto B48;

    B23:
        CallIndirect(x8);
        if (w0 == 0) goto B48;

    B24:
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w8
        if (ArmCondition.LT) goto B31;
        goto B48;

    B30:
        CallIndirect(x8);
        // cmp w0, w8
        if (ArmCondition.GE) goto B48;

    B31:
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);
        // cmp w0, #5
        // cmp w0, #6
        if (ArmCondition.LT) goto B43;
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B45;

    B43:
        goto B46;

    B44:

    B45:
        CallIndirect(x8);

    B46:
        if (x21 == 0) goto B70;

    B48:
        if (x0 == 0) goto B70;
        goto B71;

    B50:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.NE) goto B72;
        goto B66;

    B71:
        // cmp w21, w8
        if (ArmCondition.GE) goto B69;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B70;
        if (w8 == 0) goto B57;

    B72:
        if (x0 != 0) goto B71;
        goto B70;

    B57:
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B70;
        // cmp w8, w9
        if (ArmCondition.LE) goto B66;
        if (x9 == 0) goto B50;

    B62:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B65;
        if (ArmCondition.NE) goto B62;
        goto B50;

    B65:
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.NE) goto B72;

    B66:
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B70;
        return Result();

    B69:
        return Result();

    B70:
        UnresolvedCall();
    }

    public override float CalculateRawScoreFactor(INote note, LiveScore score)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B65;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.NE) goto B10;
        goto B48;

    B9:
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.EQ) goto B48;

    B10:
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.NE) goto B17;
        goto B48;

    B16:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.EQ) goto B48;

    B17:
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B24;
        goto B48;

    B23:
        CallIndirect(x8);
        if (w0 == 0) goto B48;

    B24:
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w8
        if (ArmCondition.LT) goto B31;
        goto B48;

    B30:
        CallIndirect(x8);
        // cmp w0, w8
        if (ArmCondition.GE) goto B48;

    B31:
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);
        // cmp w0, #5
        // cmp w0, #6
        if (ArmCondition.LT) goto B43;
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B45;

    B43:
        goto B46;

    B44:

    B45:
        CallIndirect(x8);

    B46:
        if (x21 == 0) goto B65;

    B48:
        if (x0 == 0) goto B65;
        goto B52;

    B50:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.NE) goto B64;
        goto B67;

    B52:
        // cmp w21, w8
        if (ArmCondition.GE) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B65;
        // cmp w8, #1
        if (ArmCondition.NE) goto B64;
        if (x0 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B65;
        // cmp w8, w9
        if (ArmCondition.LE) goto B67;
        if (x9 == 0) goto B50;

    B60:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B63;
        if (ArmCondition.NE) goto B60;
        goto B50;

    B63:
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.EQ) goto B67;

    B64:
        if (x0 != 0) goto B52;

    B65:
        UnresolvedCall();

    B66:
        return Result();

    B67:
        if (x0 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B65;
        return Result();
    }

    public override float CalculateScoreFactor(INote note, LiveScore score)
    {
        CallIndirect(x9);
        return Result();
    }

    public override float GetRawScoreFactor(LiveScore score)
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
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
