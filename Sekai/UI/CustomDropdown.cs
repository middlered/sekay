// Sekai.UI.CustomDropdown
namespace Sekai.UI;

class CustomDropdown
{
    public CustomDropdown()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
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

    public void ClearItemClickCallbacks()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
    }

    public bool Contains(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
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
        if ((w9 & (1UL << 0)) != 0) goto B3;
        UI.CustomDropdown.TargetScrollPosition(/* … */);

    B3:
        return Result();
    }

    protected override GameObject CreateDropdownList(GameObject template)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        TMPro.TMP_Dropdown.CreateDropdownList(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        UI.CustomDropdown.SetupItemClickEvents(/* … */);

    B10:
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
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        _ = TMPro.TMP_Dropdown.IsExpanded;
        if ((w0 & (1UL << 0)) != 0) goto B8;
        CallIndirect(x9);
        if (w0 == 0) goto B8;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        UI.CustomSelectableDefine.PlaySE(/* … */);
        TMPro.TMP_Dropdown.OnPointerClick(/* … */);
        UI.CustomDropdown.SetLayout(/* … */);
        UI.CustomDropdown.SetArrowObject(/* … */);
        UI.CustomDropdown.AdjustHeight(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;

    B18:
        UI.CustomDropdown.UpdateAllItemCallbacks(/* … */);
        if (x8 == 0) goto B8;

    B7:
        TailJumpIndirect(x2);

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B20:
        if (x8 == 0) goto B24;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        UI.CustomDropdown.TargetScrollPosition(/* … */);
        UI.CustomDropdown.UpdateAllItemCallbacks(/* … */);
        if (x8 != 0) goto B7;

    B8:
        return;

    B24:
        UnresolvedCall();
    }

    public override void OnSelect(BaseEventData eventData)
    {
        UnityEngine.UI.Selectable.OnSelect(/* … */);
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void Refresh(List<string> keys, int index)
    {
        TMPro.TMP_Dropdown.ClearOptions(/* … */);
        TMPro.TMP_Dropdown.AddOptions(/* … */);
        TailCall(TMPro.TMP_Dropdown.SetValueWithoutNotify);
    }

    public void RegisterOnValueChanged(Action<int> callback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B5:
        UnresolvedCall();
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

    public void SetDisabledLook(bool isDisabled)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        // fcmp s1, s2
        // fcmp s1, #0.0
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.GraphicExtensions.SetTintInChildren(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.GraphicExtensions.SetTintInChildren(/* … */);
        Extensions.GraphicExtensions.SetTintInChildren(/* … */);
        return;

    B10:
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x8 == 0) goto B34;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        _ = UnityEngine.RectTransform.rect;
        goto B38;

    B15:
        if (x20 == 0) goto B34;
        _ = UnityEngine.RectTransform.sizeDelta;

    B38:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B34;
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
        if (w9 == 0) goto B41;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B26;
        goto B33;

    B41:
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

    public void SetOnItemClick(int index, Action callback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x2 == 0) goto B5;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B5:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        return;

    B7:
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

    private void SetupItemClickEvents(TMP_Dropdown.DropdownItem[] items)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B7;

    B5:
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B6:
        // cmp w22, w8
        if (ArmCondition.GE) goto B17;

    B7:
        _ = TMPro.TMP_Dropdown.options;
        if (x0 == 0) goto B16;
        // cmp w22, w8
        if (ArmCondition.GE) goto B17;
        // cmp w22, w8
        if (ArmCondition.HS) goto B18;
        if (x21 == 0) goto B16;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;
        goto B15;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B15:
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B5;

    B16:
        UnresolvedCall();

    B17:
        return;

    B18:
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

    private void UpdateAllItemCallbacks()
    {
        // Generated implementations: 1, 28 bytes total.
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

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B42;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B42;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B42;

    B7:
        if (x0 == 0) goto B49;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w0 == 0) goto B42;
        if (x0 == 0) goto B49;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B42;
        if (x0 == 0) goto B49;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B13:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w9
        if (ArmCondition.GE) goto B13;
        // cmp w8, w9
        if (ArmCondition.HS) goto B43;
        if (x22 == 0) goto B45;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B32:
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B44;
        UnresolvedCall();
        goto B13;

    B40:

    B41:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B50;

    B42:
        return;

    B43:
        UnresolvedCall();
        goto B48;

    B44:
        UnresolvedCall();
        goto B48;

    B45:
        UnresolvedCall();
        goto B48;

    B46:
        UnresolvedCall();
        goto B48;

    B47:
        UnresolvedCall();

    B48:

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;

    B65:
        // cmp w1, #1
        if (ArmCondition.NE) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        goto B41;

    B68:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
