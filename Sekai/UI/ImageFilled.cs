// Sekai.UI.ImageFilled
namespace Sekai.UI;

class ImageFilled
{
    public ImageFilled()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.UI.BaseMeshEffect..ctor);
    }

    public override void ModifyMesh(VertexHelper helper)
    {
        // Generated implementations: 2, 288 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B127;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x22 == 0) goto B127;
        UnityEngine.UI.VertexHelper.GetUIVertexStream(/* … */);
        if (x21 == 0) goto B127;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Min(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Max(/* … */);
        // cmp w8, #0
        // fcmp s0, s1
        // fcmp s0, #0.0
        if (x0 == 0) goto B127;
        goto B12;

    B11:
        if (x0 == 0) goto B127;

    B12:
        // cmp w22, w8
        if (ArmCondition.GE) goto B126;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #3
        if (ArmCondition.HI) goto B129;
        TailJumpIndirect(x9);
        goto B18;
        goto B18;

    B18:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #3
        if (ArmCondition.HI) goto B129;
        TailJumpIndirect(x9);
        goto B24;
        goto B24;

    B24:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B29;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B30;
        // cmp w8, #1
        if (ArmCondition.NE) goto B128;
        goto B31;

    B29:
        goto B31;

    B30:

    B31:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B36;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B37;
        if (w8 != 0) goto B128;
        goto B38;

    B36:
        goto B38;

    B37:

    B38:
        goto B41;

    B39:

    B40:
        // cmp w26, #6
        if (ArmCondition.EQ) goto B100;

    B41:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #3
        if (ArmCondition.HI) goto B129;
        TailJumpIndirect(x9);
        // fcmp s14, s0
        if (ArmCondition.GT) goto B49;
        goto B55;
        // fcmp s14, s0
        if (ArmCondition.GT) goto B49;
        goto B55;
        // fcmp s14, s0
        if (ArmCondition.LE) goto B55;

    B49:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #3
        if (ArmCondition.HI) goto B129;
        TailJumpIndirect(x9);
        goto B55;
        goto B55;

    B55:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #3
        if (ArmCondition.HI) goto B129;
        TailJumpIndirect(x9);
        // fcmp s15, s0
        if (ArmCondition.MI) goto B61;
        goto B69;
        // fcmp s15, s0
        if (ArmCondition.PL) goto B69;

    B61:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #3
        if (ArmCondition.HI) goto B129;
        TailJumpIndirect(x9);
        goto B69;
        // fcmp s15, s0
        if (ArmCondition.MI) goto B61;
        goto B69;
        goto B69;

    B69:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B75;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B77;
        // cmp w8, #1
        if (ArmCondition.NE) goto B128;
        // fcmp s12, s0
        if (ArmCondition.GT) goto B78;
        goto B85;

    B75:
        // fcmp s12, s0
        if (ArmCondition.GT) goto B78;
        goto B85;

    B77:
        // fcmp s12, s0
        if (ArmCondition.LE) goto B85;

    B78:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B83;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B84;
        // cmp w8, #1
        if (ArmCondition.NE) goto B128;
        goto B85;

    B83:
        goto B85;

    B84:

    B85:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B91;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B93;
        // cmp w8, #1
        if (ArmCondition.NE) goto B128;
        // fcmp s11, s0
        if (ArmCondition.PL) goto B40;
        goto B94;

    B91:
        // fcmp s11, s0
        if (ArmCondition.PL) goto B40;
        goto B94;

    B93:
        // fcmp s11, s0
        if (ArmCondition.PL) goto B40;

    B94:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B39;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B99;
        // cmp w8, #1
        if (ArmCondition.NE) goto B128;
        goto B40;

    B99:
        goto B40;

    B100:
        // cmp w8, #0
        goto B102;

    B101:
        // cmp w26, #6
        if (ArmCondition.EQ) goto B11;

    B102:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B106;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B106;
        // cmp w8, #1
        if (ArmCondition.NE) goto B128;

    B106:
        // fcmp s9, s17
        if (ArmCondition.EQ) goto B109;
        // fcmp s16, s17
        // fcmp s16, #0.0
        // fcmp s7, s16
        if (ArmCondition.PL) goto B101;
        goto B110;

    B109:
        // fcmp s7, s16
        if (ArmCondition.PL) goto B101;

    B110:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B115;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B118;
        if (w8 != 0) goto B130;
        // fcmp s14, s11
        if (ArmCondition.NE) goto B119;
        goto B116;

    B115:
        // fcmp s14, s11
        if (ArmCondition.NE) goto B119;

    B116:
        // fcmp s4, #0.0
        if (w8 != 0) goto B120;

    B117:
        goto B124;

    B118:
        // fcmp s14, s11
        if (ArmCondition.EQ) goto B116;

    B119:
        // fcmp s4, s5
        // fcmp s4, #0.0
        // fcmp s4, #0.0
        if (w8 == 0) goto B117;

    B120:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B123;
        // cmp w8, #1
        if (ArmCondition.NE) goto B131;
        goto B124;

    B123:

    B124:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B101;

    B126:
        UnityEngine.UI.VertexHelper.Clear(/* … */);
        UnityEngine.UI.VertexHelper.AddUIVertexTriangleStream(/* … */);
        return;

    B127:
        UnresolvedCall();

    B128:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.IndexOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B129:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.IndexOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B130:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.IndexOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B131:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.IndexOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public float get_FillAmount()
    {
        return Result();
    }

    public void set_FillAmount(float value)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        _ = UnityEngine.UI.BaseMeshEffect.graphic;
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

}
