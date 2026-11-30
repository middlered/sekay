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
        if (w20 == 0) goto B5;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public static void SetAnchor(RectTransform source, AnchorPresets preset)
    {
        // cmp w1, #0x10
        if (ArmCondition.HI) goto B28;
        TailJumpIndirect(x10);
        if (x19 == 0) goto B37;
        goto B35;
        if (x19 != 0) goto B36;
        goto B37;
        if (x19 == 0) goto B37;
        goto B36;
        if (x19 == 0) goto B37;
        goto B35;
        if (x19 == 0) goto B37;
        goto B36;
        if (x19 == 0) goto B37;
        goto B35;
        if (x19 == 0) goto B37;
        goto B36;
        if (x19 == 0) goto B37;
        goto B35;
        if (x19 == 0) goto B37;
        goto B36;
        if (x19 != 0) goto B36;
        goto B37;
        if (x19 != 0) goto B36;
        goto B37;
        if (x19 == 0) goto B37;
        goto B36;
        if (x19 == 0) goto B37;
        goto B36;

    B28:
        return;
        if (x19 == 0) goto B37;
        goto B36;
        if (x19 == 0) goto B37;
        goto B36;
        if (x19 == 0) goto B37;

    B35:

    B36:
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        TailCall(UnityEngine.RectTransform.set_anchorMax);

    B37:
        UnresolvedCall();
    }

    public static void SetPivot(RectTransform source, PivotPresets preset)
    {
        // cmp w1, #8
        if (ArmCondition.HI) goto B5;
        TailJumpIndirect(x10);
        if (x0 == 0) goto B22;

    B4:
        TailCall(UnityEngine.RectTransform.set_pivot);

    B5:
        return;
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.RectTransform.set_pivot);
        if (x0 != 0) goto B4;
        goto B22;
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.RectTransform.set_pivot);
        if (x0 != 0) goto B4;
        goto B22;
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.RectTransform.set_pivot);
        if (x0 != 0) goto B4;
        goto B22;
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.RectTransform.set_pivot);
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.RectTransform.set_pivot);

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
