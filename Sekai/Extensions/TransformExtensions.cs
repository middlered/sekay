// Sekai.Extensions.TransformExtensions
namespace Sekai.Extensions;

class TransformExtensions
{
    public static void DestroyAllChildren(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B40;
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B5;

    B4:
        UnityEngine.Object.Destroy(/* … */);

    B5:
        if (x19 == 0) goto B36;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if (x19 == 0) goto B37;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if (x0 == 0) goto B38;
        // cmp w10, w9
        if (ArmCondition.LO) goto B35;
        // cmp x8, x1
        if (ArmCondition.NE) goto B35;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B25:
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B26:
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);

    B33:
        if (x19 != 0) goto B41;
        return;

    B35:
        UnresolvedCall();
        goto B39;

    B36:
        UnresolvedCall();
        goto B39;

    B37:
        UnresolvedCall();
        goto B39;

    B38:
        UnresolvedCall();

    B39:

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;

    B46:
        // cmp w1, #1
        if (ArmCondition.NE) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B26;
        goto B33;

    B50:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static Transform FindDeep(Transform self, string name, bool includeInactive = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return Result();

    B6:
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B12;

    B8:
        UnityEngine.Transform.GetChild(/* … */);
        Extensions.TransformExtensions.FindDeep(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        _ = UnityEngine.Transform.childCount;
        // cmp w22, w0
        if (ArmCondition.LT) goto B8;

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public static int GetHierarchyDepth(Transform transform)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;

    B4:
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        _ = UnityEngine.Transform.parent;
        if (x0 != 0) goto B4;

    B8:
        UnresolvedCall();

    B9:
        return Result();
    }

    public static Rect GetWorldRect(RectTransform rectTransform)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x19 == 0) goto B7;
        UnityEngine.RectTransform.GetWorldCorners(/* … */);
        if (x20 == 0) goto B7;
        if (w8 == 0) goto B8;
        // cmp w8, #2
        if (ArmCondition.LS) goto B8;
        return Result();

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public static bool IsRectInner(RectTransform self, RectTransform target)
    {
        Extensions.TransformExtensions.GetWorldRect(/* … */);
        Extensions.TransformExtensions.GetWorldRect(/* … */);
        if (w8 == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnresolvedCall();
        // fcmp s11, #0.0
        if (ArmCondition.GE) goto B7;

    B3:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B17;
        goto B9;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s11, #0.0
        if (ArmCondition.LT) goto B3;

    B7:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B19;

    B9:
        // tst x8, #1
        if (w8 == 0) goto B20;

    B10:
        if (w8 == 0) goto B21;

    B11:
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.GE) goto B14;
        // fcmp d0, d1
        if (ArmCondition.NE) goto B22;
        goto B16;

    B14:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B23;

    B16:
        // tst x8, #1
        goto B24;

    B17:
        if (w8 != 0) goto B10;
        goto B20;

    B19:
        if (w8 != 0) goto B10;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B21:
        UnresolvedCall();
        goto B11;

    B22:
        goto B24;

    B23:

    B24:
        // fcmp d0, d1
        // fcmp d11, d1
        // ccmp w8, w21, #0, ne
        if (ArmCondition.LT) goto B79;
        if (w8 == 0) goto B30;
        if (w8 == 0) goto B31;

    B27:
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.GE) goto B32;

    B28:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B35;
        goto B34;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B31:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.LT) goto B28;

    B32:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B36;

    B34:
        // tst x8, #1
        goto B37;

    B35:
        goto B37;

    B36:

    B37:
        // fcmp d0, d1
        if (w8 == 0) goto B42;
        if (w8 == 0) goto B43;

    B39:
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.GE) goto B44;

    B40:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B48;
        goto B46;

    B42:
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B43:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.LT) goto B40;

    B44:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B50;

    B46:
        // tst x8, #1
        // fcmp d0, d1
        if (ArmCondition.NE) goto B51;
        goto B52;

    B48:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B51;
        goto B52;

    B50:
        // fcmp d0, d1
        if (ArmCondition.EQ) goto B52;

    B51:
        // cmp w21, w8
        if (ArmCondition.LT) goto B79;

    B52:
        if (w8 == 0) goto B57;
        if (w8 == 0) goto B58;

    B54:
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.GE) goto B59;

    B55:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B71;
        goto B61;

    B57:
        UnresolvedCall();
        if (w8 != 0) goto B54;

    B58:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.LT) goto B55;

    B59:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B73;

    B61:
        // tst x8, #1
        if (w8 != 0) goto B63;

    B62:
        UnresolvedCall();

    B63:
        if (w8 == 0) goto B67;
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.GE) goto B68;

    B65:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B75;
        goto B70;

    B67:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.LT) goto B65;

    B68:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B76;

    B70:
        // tst x8, #1
        goto B77;

    B71:
        if (w8 != 0) goto B63;
        goto B62;

    B73:
        if (w8 != 0) goto B63;
        goto B62;

    B75:
        goto B77;

    B76:

    B77:
        // fcmp d0, d1
        // fcmp d12, d1
        if (ArmCondition.EQ) goto B81;
        // cmp w8, w9
        if (ArmCondition.GE) goto B81;

    B79:

    B80:
        return Result();

    B81:
        if (w8 == 0) goto B86;
        if (w8 == 0) goto B87;

    B83:
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.GE) goto B88;

    B84:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B91;
        goto B90;

    B86:
        UnresolvedCall();
        if (w8 != 0) goto B83;

    B87:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.LT) goto B84;

    B88:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B92;

    B90:
        // tst x8, #1
        goto B93;

    B91:
        goto B93;

    B92:

    B93:
        // fcmp d0, d1
        if (w8 == 0) goto B98;
        if (w8 == 0) goto B99;

    B95:
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.GE) goto B100;

    B96:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B103;
        goto B102;

    B98:
        UnresolvedCall();
        if (w8 != 0) goto B95;

    B99:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.LT) goto B96;

    B100:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B104;

    B102:
        // tst x8, #1
        goto B105;

    B103:
        goto B105;

    B104:

    B105:
        // fcmp d0, d1
        // ccmp w21, w8, #0, ne
        goto B80;
    }

    public static bool IsRectOverlapping(RectTransform self, RectTransform target)
    {
        Extensions.TransformExtensions.GetWorldRect(/* … */);
        Extensions.TransformExtensions.GetWorldRect(/* … */);
        // fcmp s2, s10
        if (ArmCondition.GT) goto B2;
        return Result();

    B2:
        // fcmp s1, s0
        return Result();
    }

}
