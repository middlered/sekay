// Sekai.UI.CustomScrollRect
namespace Sekai.UI;

class CustomScrollRect
{
    public CustomScrollRect()
    {
        TailCall(UnityEngine.UI.ScrollRect..ctor);
    }

    private bool CheckScrollableNeed(bool isVertical)
    {
        if (w1 == 0) goto B4;
        if (x0 == 0) goto B7;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B7;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s8, s3
        return Result();

    B4:
        if (x0 == 0) goto B7;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B7;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s8, s2
        return Result();

    B7:
        UnresolvedCall();
    }

    public CustomScrollRect.ReachedEdgeData GetReachedEdge()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.RectTransformUtility.CalculateRelativeRectTransformBounds(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.rect;
        UnresolvedCall();
        CallConstructor<UI.CustomScrollRect.ReachedEdgeData>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x20 == 0) goto B12;
        // fcmp s1, s0
        // fcmp s9, s0
        goto B16;

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x20 == 0) goto B12;
        // fcmp s8, s0
        // fcmp s0, s1

    B16:

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public override void LayoutComplete()
    {
        UnityEngine.UI.ScrollRect.LayoutComplete(/* … */);
        TailCall(Sekai.UI.CustomScrollRect.SetMask);
    }

    public override void OnBeginDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B17;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B5;
        goto B11;

    B16:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;

    B17:
        UI.CustomScrollRect.UpdateScrollableByAuto(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;

    B5:
        InputManager.EnableControledTouchCount(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        InputManager.RegisterTouchControl(/* … */);
        UnityEngine.UI.ScrollRect.OnBeginDrag(/* … */);
        if (x8 == 0) goto B10;
        TailJumpIndirect(x2);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    protected override void OnDisable()
    {
        TailCall(UnityEngine.UI.ScrollRect.OnDisable);
    }

    public override void OnDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        InputManager.EnableTouchControl(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;

    B5:
        UnityEngine.UI.ScrollRect.OnDrag(/* … */);
        if (x8 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public override void OnEndDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        InputManager.EnableTouchControl(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        InputManager.ReleaseTouchControl(/* … */);
        UnityEngine.UI.ScrollRect.OnEndDrag(/* … */);
        if (x8 == 0) goto B8;
        TailJumpIndirect(x2);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public override void Rebuild(CanvasUpdate executing)
    {
        UnityEngine.UI.ScrollRect.Rebuild(/* … */);
        // cmp w20, #2
        if (ArmCondition.NE) goto B2;

    B2:
        return;
    }

    protected override void SetContentAnchoredPosition(Vector2 position)
    {
        UnityEngine.UI.ScrollRect.SetContentAnchoredPosition(/* … */);
        TailCall(Sekai.UI.CustomScrollRect.SetMask);
    }

    public override void SetLayoutHorizontal()
    {
        UnityEngine.UI.ScrollRect.SetLayoutHorizontal(/* … */);
        TailCall(Sekai.UI.CustomScrollRect.SetMask);
    }

    public override void SetLayoutVertical()
    {
        UnityEngine.UI.ScrollRect.SetLayoutVertical(/* … */);
        TailCall(Sekai.UI.CustomScrollRect.SetMask);
    }

    private void SetMask()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B14;
        UI.ScrollMask.SetMaskEnabled(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B9:
        TailCall(Sekai.UI.CustomScrollRect.SetMaskByScroll);

    B17:
        UI.CustomScrollRect.CheckScrollableNeed(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B14;
        UI.ScrollMask.ResetMaskPadding(/* … */);
        TailCall(Sekai.UI.CustomScrollRect.SetMaskByScroll);

    B14:
        UnresolvedCall();
    }

    private void SetMaskByScroll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UI.CustomScrollRect.CheckScrollableNeed(/* … */);
        if (w0 == 0) goto B27;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B27;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B28;
        UnityEngine.RectTransform.GetWorldCorners(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x20 == 0) goto B28;
        if (w8 == 0) goto B29;
        if (x0 == 0) goto B28;
        ScreenManager.WorldToScreenPoint(/* … */);
        _ = ScreenManager.Instance;
        // cmp w8, #2
        if (ArmCondition.LS) goto B29;
        if (x0 == 0) goto B28;
        ScreenManager.WorldToScreenPoint(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B28;
        UnityEngine.RectTransform.GetWorldCorners(/* … */);
        _ = ScreenManager.Instance;
        if (x20 == 0) goto B28;
        if (w8 == 0) goto B29;
        if (x0 == 0) goto B28;
        ScreenManager.WorldToScreenPoint(/* … */);
        _ = ScreenManager.Instance;
        // cmp w8, #2
        if (ArmCondition.LS) goto B29;
        if (x0 == 0) goto B28;
        ScreenManager.WorldToScreenPoint(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B31;
        if (x0 == 0) goto B28;
        TailCall(Sekai.UI.ScrollMask.SetMaskVertical);

    B31:
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        if (x0 == 0) goto B28;
        TailCall(Sekai.UI.ScrollMask.SetMaskHorizontal);

    B27:
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
    }

    protected override void SetNormalizedPosition(float value, int axis)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.UI.CanvasUpdateRegistry.IsRebuildingLayout(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        UnityEngine.Canvas.ForceUpdateCanvases(/* … */);

    B8:
        UnityEngine.UI.ScrollRect.UpdateBounds(/* … */);
        _ = UnityEngine.UI.ScrollRect.viewRect;
        if (x0 == 0) goto B26;
        _ = UnityEngine.RectTransform.rect;
        _ = UnityEngine.UI.ScrollRect.viewRect;
        if (x0 == 0) goto B26;
        _ = UnityEngine.RectTransform.rect;
        // cmp w19, #2
        if (ArmCondition.EQ) goto B17;
        // cmp w19, #1
        if (ArmCondition.EQ) goto B15;
        if (w19 != 0) goto B28;
        if (x0 != 0) goto B18;
        goto B26;

    B15:
        if (x0 != 0) goto B18;
        goto B26;

    B17:
        if (x0 == 0) goto B26;

    B18:
        _ = UnityEngine.RectTransform.anchoredPosition;
        // cmp w19, #1
        if (ArmCondition.EQ) goto B21;
        if (w19 != 0) goto B27;
        goto B22;

    B21:

    B22:
        if (x0 == 0) goto B26;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // cmp w19, #0
        // fcmp s0, s1
        if (ArmCondition.LS) goto B25;

    B24:
        TailCall(UnityEngine.UI.ScrollRect.SetNormalizedPosition);

    B25:
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.IndexOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.IndexOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateScrollableByAuto()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B9;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B9;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s8, s3

    B11:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B9;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B9;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s8, s2

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public bool get_HasMask()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public Vector2 get_MaskSoftness()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ScrollMask.get_MaskSoftness);

    B5:
        UnresolvedCall();
    }

    public bool get_Scrollable()
    {
        TailCall(Sekai.UI.CustomScrollRect.CheckScrollableNeed);
    }

    public float get_Velocity()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B15;
        return Result();

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        return Result();
    }

}
