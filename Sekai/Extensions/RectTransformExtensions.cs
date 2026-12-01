// Sekai.Extensions.RectTransformExtensions
namespace Sekai.Extensions;

class RectTransformExtensions
{
    public static void InitializeAnchor(RectTransform rectTransform, Vector2 data, bool withPos = false)
    {
        if (x0 == 0) goto B6;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        UnityEngine.RectTransform.set_pivot(/* … */);
        if (w20 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B10:
        return;

    B6:
        UnresolvedCall();
    }

    public static void SetAnchor(RectTransform source, AnchorPresets preset)
    {
        // cmp w1, #0x10
        if (ArmCondition.HI) goto B28;
        TailJumpIndirect(x10);
        if (x0 == 0) goto B37;
        goto B35;
        if (x0 == 0) goto B37;
        goto B36;
        if (x0 == 0) goto B37;
        goto B35;
        if (x0 == 0) goto B37;
        goto B35;
        if (x0 != 0) goto B36;
        goto B37;
        if (x0 == 0) goto B37;
        goto B36;
        if (x0 == 0) goto B37;
        goto B36;
        if (x0 == 0) goto B37;
        goto B35;
        if (x0 != 0) goto B36;
        goto B37;
        if (x0 == 0) goto B37;
        goto B36;
        if (x0 == 0) goto B37;
        goto B36;
        if (x0 == 0) goto B37;

    B35:

    B36:
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        TailCall(UnityEngine.RectTransform.set_anchorMax);
        if (x0 == 0) goto B37;
        goto B36;
        if (x0 != 0) goto B36;
        goto B37;
        if (x0 == 0) goto B37;
        goto B36;
        if (x0 == 0) goto B37;
        goto B36;

    B28:
        return;

    B37:
        UnresolvedCall();
    }

    public static void SetPivot(RectTransform source, PivotPresets preset)
    {
        // cmp w1, #3
        if (ArmCondition.LE) goto B28;
        // cmp w1, #5
        if (ArmCondition.LE) goto B37;
        // cmp w1, #6
        if (ArmCondition.EQ) goto B41;
        // cmp w1, #7
        if (ArmCondition.EQ) goto B14;
        // cmp w1, #8
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B22;

    B4:
        TailCall(UnityEngine.RectTransform.set_pivot);

    B28:
        // cmp w1, #1
        if (ArmCondition.GT) goto B33;
        if (w1 == 0) goto B6;
        // cmp w1, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.RectTransform.set_pivot);

    B33:
        // cmp w1, #2
        if (ArmCondition.EQ) goto B8;
        // cmp w1, #3
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.RectTransform.set_pivot);

    B37:
        // cmp w1, #4
        if (ArmCondition.EQ) goto B12;
        // cmp w1, #5
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.RectTransform.set_pivot);

    B6:
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.RectTransform.set_pivot);

    B8:
        if (x0 != 0) goto B4;
        goto B22;

    B41:
        if (x0 != 0) goto B4;
        goto B22;

    B12:
        if (x0 != 0) goto B4;
        goto B22;

    B14:
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.RectTransform.set_pivot);

    B5:
        return;

    B22:
        UnresolvedCall();
    }

    public static void Stretch(RectTransform rectTransform)
    {
        if (x0 == 0) goto B2;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        UnityEngine.RectTransform.set_offsetMin(/* … */);
        TailCall(UnityEngine.RectTransform.set_offsetMax);

    B2:
        UnresolvedCall();
    }

}
