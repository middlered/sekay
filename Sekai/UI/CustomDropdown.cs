// Sekai.UI.CustomDropdown
namespace Sekai.UI;

class CustomDropdown
{
    public CustomDropdown()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(TMPro.TMP_Dropdown..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(TMPro.TMP_Dropdown..ctor);
    }

    private void AdjustHeight()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B6:
        if (x0 == 0) goto B15;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.position;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x21 == 0) goto B15;
        ScreenManager.WorldToScreenPoint(/* … */);
        if (x19 == 0) goto B15;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s10, #0.0
        if (ArmCondition.MI) goto B14;
        _ = UnityEngine.Device.Screen.width;
        _ = UnityEngine.Device.Screen.height;
        SafeAreaUtility.GetSafeAreaRect(/* … */);
        _ = UnityEngine.RectTransform.rect;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s9, s0
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public bool Contains(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = TMPro.TMP_Dropdown.options;
        if (x0 == 0) goto B4;
        // cmp w8, w19
        return Result();

    B4:
        UnresolvedCall();
    }

    protected override GameObject CreateBlocker(Canvas rootCanvas)
    {
        TMPro.TMP_Dropdown.CreateBlocker(/* … */);
        UI.CustomDropdown.TargetScrollPosition(/* … */);
        return Result();
    }

    protected override GameObject CreateDropdownList(GameObject template)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        TMPro.TMP_Dropdown.CreateDropdownList(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    protected override void DestroyDropdownList(GameObject dropdownList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UI.CustomDropdown.SetArrowObject(/* … */);
        Extensions.GameObjectExtensions.RemoveComponentIfExists<object>(/* … */);
        TailCall(TMPro.TMP_Dropdown.DestroyDropdownList);
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        _ = TMPro.TMP_Dropdown.IsExpanded;
        if ((w0 & (1UL << 0)) == 0) goto B4;
        goto B8;

    B3:
        UnresolvedCall();
        UnresolvedCall();
        _ = TMPro.TMP_Dropdown.IsExpanded;
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UI.CustomSelectableDefine.PlaySE(/* … */);
        TMPro.TMP_Dropdown.OnPointerClick(/* … */);
        UI.CustomDropdown.SetLayout(/* … */);
        UI.CustomDropdown.SetArrowObject(/* … */);
        UI.CustomDropdown.AdjustHeight(/* … */);
        if (x8 == 0) goto B8;
        TailJumpIndirect(x2);

    B8:
        return;
    }

    public override void OnSelect(BaseEventData eventData)
    {
        UnityEngine.UI.Selectable.OnSelect(/* … */);
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void SetArrowObject(bool isSelected)
    {
        // cmp w1, #0
        if (x0 == 0) goto B7;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B7;
        UnityEngine.Transform.set_localEulerAngles(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B7;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Transform.localPosition;
        if (x21 == 0) goto B7;
        // cmp w19, #0
        TailCall(UnityEngine.Transform.set_localPosition);

    B7:
        UnresolvedCall();
    }

    public void SetDropDownLayout(Vector2 anchorMin, Vector2 anchorMax, int anchoredPositionY, Vector2 pivot)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B5;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        UnityEngine.RectTransform.set_pivot(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void SetLayout()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B33;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;

    B6:
        if (x0 == 0) goto B34;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B15;
        if (x8 == 0) goto B34;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        _ = UnityEngine.RectTransform.rect;
        _ = UnityEngine.Component.transform;
        if (x0 != 0) goto B17;
        goto B34;

    B15:
        if (x20 == 0) goto B34;
        _ = UnityEngine.RectTransform.sizeDelta;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B34;

    B17:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B34;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        UnityEngine.RectTransform.set_offsetMax(/* … */);
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B26;
        goto B33;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B33;

    B26:
        if (x0 == 0) goto B34;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.ComponentExtensions.AddComponent<object>(/* … */);
        if (w8 == 0) goto B30;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B31;
        goto B33;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B33;

    B31:
        if (x19 == 0) goto B34;
        _ = UnityEngine.Canvas.sortingOrder;
        UnityEngine.Canvas.set_sortingOrder(/* … */);

    B33:
        return;

    B34:
        UnresolvedCall();
    }

    public void SetOnPointerClick(Action onPointerClick)
    {
        TailCall(Unresolved);
    }

    public void SetOnSelectCallback(Action onSelect)
    {
        TailCall(Unresolved);
    }

    public void Setup(List<string> keys, int index, Action<int> onSelect)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B6;
        UnresolvedCall();
        TMPro.TMP_Dropdown.ClearOptions(/* … */);
        TMPro.TMP_Dropdown.AddOptions(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        TMPro.TMP_Dropdown.set_value(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B6:
        UnresolvedCall();
    }

    private void TargetScrollPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.rect;
        _ = TMPro.TMP_Dropdown.options;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B12;
        if (x19 == 0) goto B12;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s8, s10
        // fcmp s8, #0.0
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B12:
        UnresolvedCall();
    }

}
