// Sekai.BottomAlignedFlowLayoutGroup
namespace Sekai;

class BottomAlignedFlowLayoutGroup
{
    public BottomAlignedFlowLayoutGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(UnityEngine.UI.LayoutGroup..ctor);
    }

    public override void CalculateLayoutInputHorizontal()
    {
        TailCall(UnityEngine.UI.LayoutGroup.CalculateLayoutInputHorizontal);
    }

    public override void CalculateLayoutInputVertical()
    {
        return;
    }

    private void SetChildrenAlongAxis()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B60;
        if (w8 == 0) goto B55;
        _ = UnityEngine.UI.LayoutGroup.rectTransform;
        if (x0 == 0) goto B60;
        _ = UnityEngine.RectTransform.rect;
        _ = UnityEngine.UI.LayoutGroup.rectTransform;
        if (x0 == 0) goto B60;
        _ = UnityEngine.RectTransform.rect;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B60;
        if (x22 == 0) goto B56;
        goto B12;

    B9:

    B10:

    B11:
        UnresolvedCall();
        // fcmp s12, s11
        if (x0 == 0) goto B60;

    B12:
        // cmp w23, w8
        if (ArmCondition.GE) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B60;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B60;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B60;
        _ = UnityEngine.RectTransform.rect;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        if (x0 == 0) goto B60;
        _ = UnityEngine.RectOffset.horizontal;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B24;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B60;
        UnresolvedCall();
        if (x21 == 0) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B9;
        // cmp w2, #1
        if (ArmCondition.LT) goto B10;
        System.Array.Clear(/* … */);

    B24:
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B11;

    B26:
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;
        if (x20 == 0) goto B60;
        UnresolvedCall();
        if (x21 == 0) goto B60;
        UnresolvedCall();
        goto B32;

    B30:
        if (x20 == 0) goto B60;
        if (x21 == 0) goto B38;

    B32:
        // cmp w8, #1
        if (ArmCondition.LT) goto B37;
        goto B35;

    B34:
        // cmp w22, w8
        if (ArmCondition.GE) goto B39;

    B35:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w22, w9
        if (ArmCondition.GE) goto B34;
        goto B34;

    B37:
        goto B39;

    B38:
        // cmp w8, #0
        if (ArmCondition.GT) goto B60;

    B39:
        if (x0 == 0) goto B60;
        _ = UnityEngine.RectOffset.bottom;
        // cmp w8, #1
        if (ArmCondition.LT) goto B55;
        goto B43;

    B42:
        // cmp w22, w8
        if (ArmCondition.GE) goto B55;

    B43:
        if (x0 == 0) goto B60;
        _ = UnityEngine.RectOffset.left;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B60;

    B46:
        // cmp w23, w8
        if (ArmCondition.GE) goto B52;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B60;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B60;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B60;
        _ = UnityEngine.RectTransform.rect;
        UnityEngine.UI.LayoutGroup.SetChildAlongAxis(/* … */);
        _ = UnityEngine.RectTransform.rect;
        UnityEngine.UI.LayoutGroup.SetChildAlongAxis(/* … */);
        _ = UnityEngine.RectTransform.rect;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B46;
        goto B60;

    B52:
        if (x21 == 0) goto B60;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w22, w9
        if (ArmCondition.GE) goto B42;
        goto B42;

    B55:
        return;

    B56:
        // cmp w8, #1
        if (ArmCondition.LT) goto B60;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B60;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B60;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 != 0) goto B61;

    B60:
        UnresolvedCall();

    B61:
        _ = UnityEngine.RectTransform.rect;
        UnresolvedCall();
    }

    public override void SetLayoutHorizontal()
    {
        TailCall(Sekai.BottomAlignedFlowLayoutGroup.SetChildrenAlongAxis);
    }

    public override void SetLayoutVertical()
    {
        TailCall(Sekai.BottomAlignedFlowLayoutGroup.SetChildrenAlongAxis);
    }

    public Vector2 get_spacing()
    {
        return Result();
    }

    public void set_spacing(Vector2 value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.UI.LayoutGroup.SetProperty<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

}
