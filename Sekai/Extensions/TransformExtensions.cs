// Sekai.Extensions.TransformExtensions
namespace Sekai.Extensions;

class TransformExtensions
{
    public static void DestroyAllChildren(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B53:
        if (x0 == 0) goto B40;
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

    B55:
        if (x9 == 0) goto B56;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B56:
        UnresolvedCall();
        goto B57;

    B31:

    B57:
        CallIndirect(x9);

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
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B55;
        goto B33;

    B60:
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

    B10:
        _ = UnityEngine.Transform.parent;
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        _ = UnityEngine.Transform.parent;
        if (x0 != 0) goto B10;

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

    public static void HideAllChildren(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B40;
        UnityEngine.Transform.GetEnumerator(/* … */);

    B4:
        if (x19 == 0) goto B35;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if (x19 == 0) goto B36;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if (x0 == 0) goto B38;
        // cmp w10, w9
        if (ArmCondition.LO) goto B34;
        // cmp x8, x1
        if (ArmCondition.NE) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B4;

    B24:
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B25:
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x9);

    B32:
        if (x19 != 0) goto B41;
        return;

    B34:
        UnresolvedCall();
        goto B39;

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
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;

    B47:
        // cmp w1, #1
        if (ArmCondition.NE) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B25;
        goto B32;

    B50:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsRectInner(RectTransform self, RectTransform target)
    {
        Extensions.TransformExtensions.GetWorldRect(/* … */);
        Extensions.TransformExtensions.GetWorldRect(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B109;
        if (w8 == 0) goto B110;

    B108:
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.GE) goto B7;

    B3:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B115;
        goto B111;

    B109:
        UnresolvedCall();
        if (w8 != 0) goto B108;

    B110:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.LT) goto B3;

    B7:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B116;

    B111:
        // tst x8, #1
        if ((w8 & (1UL << 0)) != 0) goto B113;

    B112:
        UnresolvedCall();

    B113:
        if (w8 != 0) goto B11;
        UnresolvedCall();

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

    B115:
        if ((w8 & (1UL << 0)) == 0) goto B112;
        goto B113;

    B116:
        if ((w8 & (1UL << 0)) != 0) goto B113;
        goto B112;

    B22:
        goto B24;

    B23:

    B24:
        // fcmp d0, d1
        // fcmp d11, d1
        // ccmp w8, w21, #0, ne
        if (ArmCondition.LT) goto B79;
        if ((w8 & (1UL << 0)) == 0) goto B30;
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
        goto B119;

    B35:
        goto B119;

    B36:

    B119:
        // fcmp d0, d1
        if ((w8 & (1UL << 0)) == 0) goto B42;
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
        goto B120;

    B48:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B51;
        goto B120;

    B50:
        // fcmp d0, d1
        if (ArmCondition.EQ) goto B120;

    B51:
        // cmp w21, w8
        if (ArmCondition.LT) goto B79;

    B120:
        if ((w8 & (1UL << 0)) == 0) goto B57;
        if (w8 == 0) goto B58;

    B54:
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.GE) goto B59;

    B55:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B122;
        goto B121;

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
        if (ArmCondition.NE) goto B123;

    B121:
        // tst x8, #1
        if ((w8 & (1UL << 0)) != 0) goto B63;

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

    B122:
        if ((w8 & (1UL << 0)) == 0) goto B62;
        goto B63;

    B123:
        if ((w8 & (1UL << 0)) != 0) goto B63;
        goto B62;

    B75:
        goto B77;

    B76:

    B77:
        // fcmp d0, d1
        // fcmp d12, d1
        if (ArmCondition.EQ) goto B124;
        // cmp w8, w9
        if (ArmCondition.GE) goto B124;

    B79:

    B80:
        return Result();

    B124:
        if ((w8 & (1UL << 0)) == 0) goto B86;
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
        goto B125;

    B91:
        goto B125;

    B92:

    B125:
        // fcmp d0, d1
        if ((w8 & (1UL << 0)) == 0) goto B98;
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
