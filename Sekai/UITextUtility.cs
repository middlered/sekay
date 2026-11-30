// Sekai.UITextUtility
namespace Sekai;

class UITextUtility
{
    public UITextUtility()
    {
        TailCall(System.Object..ctor);
    }

    public static string ChangeNonBreakingSpace(string str)
    {
        TailCall(CP.Extensions.StringExtensions.ChangeNonBreakingSpace);
    }

    public static void UpdateFittingShowAreaText(string str, CustomTextMesh text, RectTransform showArea)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B22;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B44;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B12:
        if (w8 == 0) goto B41;
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B15:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B41;
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:

    B19:
        CP.LogUtility.LogError(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B22:
        if (x19 == 0) goto B44;
        CallIndirect(x9);
        if (x20 == 0) goto B44;
        _ = UnityEngine.RectTransform.rect;
        CallIndirect(x9);
        // fcmp s8, s0
        if (ArmCondition.PL) goto B20;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B36;
        UnresolvedCall();
        _ = UnityEngine.RectTransform.rect;
        UnresolvedCall();
        if (x21 == 0) goto B44;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B29:
        if (w8 == 0) goto B41;
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B32:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B41;
        UnresolvedCall();
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        goto B19;

    B36:
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x21 == 0) goto B44;
        if (x23 == 0) goto B43;

    B39:
        _ = System.String.Chars;
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        _ = UnityEngine.RectTransform.rect;
        CallIndirect(x9);
        // fcmp s9, s0
        if (ArmCondition.PL) goto B39;
        System.Text.StringBuilder.Remove(/* … */);
        System.String.Concat(/* … */);
        CallIndirect(x9);
        System.String.Format(/* … */);
        TailJumpIndirect(x3);

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();

    B43:
        _ = System.String.Chars;

    B44:
        UnresolvedCall();
    }

    public static void UpdateFittingShowAreaText(string str, Text text, RectTransform showArea)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B22;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B44;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B12:
        if (w8 == 0) goto B41;
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B15:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B41;
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:

    B19:
        CP.LogUtility.LogError(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B22:
        if (x19 == 0) goto B44;
        CallIndirect(x9);
        if (x20 == 0) goto B44;
        _ = UnityEngine.RectTransform.rect;
        CallIndirect(x9);
        // fcmp s8, s0
        if (ArmCondition.PL) goto B20;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B36;
        UnresolvedCall();
        _ = UnityEngine.RectTransform.rect;
        UnresolvedCall();
        if (x21 == 0) goto B44;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B29:
        if (w8 == 0) goto B41;
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B32:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B41;
        UnresolvedCall();
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        goto B19;

    B36:
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x21 == 0) goto B44;
        if (x23 == 0) goto B43;

    B39:
        _ = System.String.Chars;
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        _ = UnityEngine.RectTransform.rect;
        CallIndirect(x9);
        // fcmp s9, s0
        if (ArmCondition.PL) goto B39;
        System.Text.StringBuilder.Remove(/* … */);
        System.String.Concat(/* … */);
        CallIndirect(x9);
        System.String.Format(/* … */);
        TailJumpIndirect(x3);

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();

    B43:
        _ = System.String.Chars;

    B44:
        UnresolvedCall();
    }

}
