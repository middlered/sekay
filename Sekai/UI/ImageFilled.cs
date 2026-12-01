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
        // Generated implementations: 2, 256 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B133;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B133:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B127;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B134;
        System.Array.Clear(/* … */);
        goto B134;

    B6:

    B134:
        if (x19 == 0) goto B127;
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
        // cmp w23, #0
        // fcmp s1, s2
        // fcmp s1, #0.0
        if (x0 == 0) goto B127;
        goto B12;

    B11:
        if (x0 == 0) goto B127;

    B12:
        // cmp w22, w8
        if (ArmCondition.GE) goto B204;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #1
        if (ArmCondition.GT) goto B142;
        if (w8 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B129;
        goto B18;

    B142:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B17;
        // cmp w8, #3
        if (ArmCondition.NE) goto B129;
        goto B18;

    B16:
        goto B18;

    B17:

    B18:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #1
        if (ArmCondition.GT) goto B148;
        if (w8 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.NE) goto B129;
        goto B24;

    B148:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B23;
        // cmp w8, #3
        if (ArmCondition.NE) goto B129;
        goto B24;

    B22:
        goto B24;

    B23:

    B24:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B30;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B29;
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
        if (ArmCondition.EQ) goto B37;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B36;
        if (w8 != 0) goto B128;
        goto B38;

    B36:
        goto B38;

    B37:

    B38:
        goto B41;

    B39:

    B150:
        // cmp w28, #6
        if (ArmCondition.EQ) goto B190;

    B41:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #1
        if (ArmCondition.GT) goto B155;
        if (w8 == 0) goto B158;
        // cmp w8, #1
        if (ArmCondition.NE) goto B129;
        // fcmp s13, s0
        if (ArmCondition.GT) goto B49;
        goto B55;

    B155:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B160;
        // cmp w8, #3
        if (ArmCondition.NE) goto B129;
        // fcmp s13, s0
        if (ArmCondition.GT) goto B49;
        goto B55;

    B158:
        // fcmp s13, s0
        if (ArmCondition.GT) goto B49;
        goto B55;

    B160:
        // fcmp s13, s0
        if (ArmCondition.LE) goto B55;

    B49:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #1
        if (ArmCondition.GT) goto B165;
        if (w8 == 0) goto B53;
        // cmp w8, #1
        if (ArmCondition.NE) goto B129;
        goto B55;

    B165:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B54;
        // cmp w8, #3
        if (ArmCondition.NE) goto B129;
        goto B55;

    B53:
        goto B55;

    B54:

    B55:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #1
        if (ArmCondition.GT) goto B171;
        if (w8 == 0) goto B175;
        // cmp w8, #1
        if (ArmCondition.NE) goto B129;
        // fcmp s12, s0
        if (ArmCondition.MI) goto B61;
        goto B69;

    B171:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B177;
        // cmp w8, #3
        if (ArmCondition.NE) goto B129;
        // fcmp s12, s0
        if (ArmCondition.MI) goto B61;
        goto B69;

    B175:
        // fcmp s12, s0
        if (ArmCondition.MI) goto B61;
        goto B69;

    B177:
        // fcmp s12, s0
        if (ArmCondition.PL) goto B69;

    B61:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #1
        if (ArmCondition.GT) goto B181;
        if (w8 == 0) goto B67;
        // cmp w8, #1
        if (ArmCondition.NE) goto B129;
        goto B69;

    B181:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B68;
        // cmp w8, #3
        if (ArmCondition.NE) goto B129;
        goto B69;

    B67:
        goto B69;

    B68:

    B69:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B186;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B185;
        // cmp w8, #1
        if (ArmCondition.NE) goto B128;
        // fcmp s15, s0
        if (ArmCondition.GT) goto B78;
        goto B85;

    B185:
        // fcmp s15, s0
        if (ArmCondition.GT) goto B78;
        goto B85;

    B186:
        // fcmp s15, s0
        if (ArmCondition.LE) goto B85;

    B78:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B84;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B83;
        // cmp w8, #1
        if (ArmCondition.NE) goto B128;
        goto B85;

    B83:
        goto B85;

    B84:

    B85:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B189;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B188;
        // cmp w8, #1
        if (ArmCondition.NE) goto B128;
        // fcmp s10, s0
        if (ArmCondition.PL) goto B150;
        goto B94;

    B188:
        // fcmp s10, s0
        if (ArmCondition.PL) goto B150;
        goto B94;

    B189:
        // fcmp s10, s0
        if (ArmCondition.PL) goto B150;

    B94:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B99;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B39;
        // cmp w8, #1
        if (ArmCondition.NE) goto B128;
        goto B150;

    B99:
        goto B150;

    B190:
        // cmp w23, #0
        goto B102;

    B191:

    B124:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);

    B193:
        // cmp w28, #6
        if (ArmCondition.EQ) goto B11;

    B102:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B195;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B195;
        // cmp w8, #1
        if (ArmCondition.NE) goto B128;

    B195:
        // fcmp s18, s17
        if (ArmCondition.EQ) goto B109;
        // fcmp s16, s17
        // fcmp s16, #0.0
        // fcmp s7, s16
        if (ArmCondition.PL) goto B193;
        goto B110;

    B109:
        // fcmp s7, s16
        if (ArmCondition.PL) goto B193;

    B110:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B198;
        // cmp w8, #1
        if (ArmCondition.NE) goto B201;
        // fcmp s10, s15
        if (ArmCondition.NE) goto B199;
        goto B202;

    B198:
        // fcmp s10, s15
        if (ArmCondition.EQ) goto B202;

    B199:
        // fcmp s4, s5
        // fcmp s4, #0.0
        // fcmp s4, #0.0
        if (w8 != 0) goto B203;
        goto B191;

    B201:
        // fcmp s10, s15
        if (ArmCondition.NE) goto B199;

    B202:
        // fcmp s4, #0.0
        if (w8 == 0) goto B191;

    B203:
        // cmp w8, #2
        if (ArmCondition.NE) goto B122;
        goto B124;

    B122:
        goto B124;

    B204:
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
