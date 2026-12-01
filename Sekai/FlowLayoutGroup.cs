// Sekai.FlowLayoutGroup
namespace Sekai;

class FlowLayoutGroup
{
    public FlowLayoutGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.UI.LayoutGroup..ctor);
    }

    public override void CalculateLayoutInputHorizontal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.UI.LayoutGroup.CalculateLayoutInputHorizontal(/* … */);
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B8;

    B5:
        if (x0 != 0) goto B9;
        goto B11;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B9:
        _ = UnityEngine.RectOffset.horizontal;
        if (x0 == 0) goto B11;
        _ = UnityEngine.RectOffset.horizontal;
        TailCall(UnityEngine.UI.LayoutGroup.SetLayoutInputForAxis);

    B11:
        UnresolvedCall();
    }

    public override void CalculateLayoutInputVertical()
    {
        _ = UnityEngine.UI.LayoutGroup.rectTransform;
        if (x0 == 0) goto B8;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B8;
        _ = UnityEngine.RectOffset.horizontal;
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B7;

    B4:
        if (x0 == 0) goto B8;

    B12:
        _ = UnityEngine.RectOffset.vertical;
        TailCall(UnityEngine.UI.LayoutGroup.SetLayoutInputForAxis);

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        if (x0 != 0) goto B12;

    B8:
        UnresolvedCall();
    }

    public void ForceUpdateLayoutImmediately()
    {
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        TailCall(UnityEngine.Canvas.ForceUpdateCanvases);
    }

    private void SetCellsAlongAxis(int axis)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.UI.LayoutGroup.rectTransform;
        if (x0 == 0) goto B50;
        _ = UnityEngine.RectTransform.rect;
        _ = UnityEngine.UI.LayoutGroup.rectTransform;
        if (x0 == 0) goto B50;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B10;
        if (x0 == 0) goto B50;
        _ = UnityEngine.RectOffset.horizontal;
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmp w8, #1
        // fcmp s0, s1
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B11;

    B9:
        goto B15;

    B10:
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B9;

    B11:
        if (x0 == 0) goto B50;
        _ = UnityEngine.RectOffset.vertical;
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();

    B57:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        // cmp w8, #1
        // fcmp s0, s1

    B15:
        if (x8 == 0) goto B50;
        // cmp w21, w8
        if ((w8 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();

    B61:
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        // fcmp s0, s1
        // cmp w22, w8
        UnityEngine.UI.LayoutGroup.GetStartOffset(/* … */);
        UnityEngine.UI.LayoutGroup.GetStartOffset(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B50;
        goto B24;

    B22:

    B23:
        if (x0 == 0) goto B50;

    B24:
        // cmp w20, w8
        if (ArmCondition.GE) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B50;
        _ = UnityEngine.RectTransform.rect;
        UnityEngine.UI.LayoutGroup.SetChildAlongAxis(/* … */);
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B50;
        _ = UnityEngine.RectTransform.rect;
        UnityEngine.UI.LayoutGroup.SetChildAlongAxis(/* … */);
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B50;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B50;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s3, s0
        if (ArmCondition.LE) goto B38;
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B50;
        _ = UnityEngine.RectTransform.rect;

    B38:
        if (x0 == 0) goto B50;
        // cmp w20, w8
        if (ArmCondition.GE) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B50;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s0, s8
        if (ArmCondition.LE) goto B23;
        goto B23;

    B43:
        FlowLayoutGroup.UpdateLayoutElement(/* … */);
        return;

    B50:
        UnresolvedCall();
    }

    public override void SetLayoutHorizontal()
    {
        TailCall(Sekai.FlowLayoutGroup.SetCellsAlongAxis);
    }

    public override void SetLayoutVertical()
    {
        TailCall(Sekai.FlowLayoutGroup.SetCellsAlongAxis);
    }

    private void Update()
    {
        CallIndirect(x9);
        TailJumpIndirect(x2);
    }

    private void UpdateLayoutElement()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B6:
        if (x0 == 0) goto B19;
        _ = UnityEngine.RectOffset.top;
        if (x0 == 0) goto B19;
        _ = UnityEngine.RectOffset.bottom;
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        // fcmp s0, s8
        if (ArmCondition.EQ) goto B13;
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (w9 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        goto B13;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B15:
        UnityEngine.Canvas.ForceUpdateCanvases(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.UI.ScrollRect.set_verticalNormalizedPosition(/* … */);
        if (x8 == 0) goto B19;
        if (w9 == 0) goto B27;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B26:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.UI.Scrollbar.set_value);

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;

    B13:
        return;

    B19:
        UnresolvedCall();
    }

    public Vector2 get_cellSize()
    {
        return Result();
    }

    public Vector2 get_spacing()
    {
        return Result();
    }

    public void set_cellSize(Vector2 value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.UI.LayoutGroup.SetProperty<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void set_spacing(Vector2 value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.UI.LayoutGroup.SetProperty<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

}
