// Sekai.UIPartsTabList
namespace Sekai;

class UIPartsTabList
{
    public UIPartsTabList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.RectOffset>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = UnityEngine.RectOffset.top;
        if (x20 == 0) goto B15;
        UnityEngine.RectOffset.set_top(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = UnityEngine.RectOffset.left;
        if (x20 == 0) goto B15;
        UnityEngine.RectOffset.set_left(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = UnityEngine.RectOffset.right;
        if (x20 == 0) goto B15;
        UnityEngine.RectOffset.set_right(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = UnityEngine.RectOffset.bottom;
        if (x19 == 0) goto B15;
        TailCall(UnityEngine.RectOffset.set_bottom);

    B15:
        UnresolvedCall();
    }

    public void CreateBackFilter(Transform targetTransform)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B22;

    B4:
        UnresolvedCall();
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
        if (w0 == 0) goto B22;

    B6:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B22;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B10:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (w9 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;
        goto B22;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B17:
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B25;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);

    B22:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        TailCall(UnityEngine.GameObject.SetActive);

    B25:
        UnresolvedCall();
    }

    public void DefaultPadding()
    {
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UnityEngine.RectOffset.top;
        if (x20 == 0) goto B13;
        UnityEngine.RectOffset.set_top(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UnityEngine.RectOffset.left;
        if (x20 == 0) goto B13;
        UnityEngine.RectOffset.set_left(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UnityEngine.RectOffset.right;
        if (x20 == 0) goto B13;
        UnityEngine.RectOffset.set_right(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UnityEngine.RectOffset.bottom;
        if (x19 == 0) goto B13;
        TailCall(UnityEngine.RectOffset.set_bottom);

    B13:
        UnresolvedCall();
    }

    private UIPartsTabListCellBase.ViewData GetSelectTabViewData(UIPartsTabListCellBase.ViewData data)
    {
        // Generated implementations: 3, 844 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);

    B28:
        return Result();

    B8:
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B13:
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B22;
        if (w10 == 0) goto B23;
        if (x9 == 0) goto B22;
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (w9 == 0) goto B23;
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    private void HideSubTabList()
    {
        // Generated implementations: 3, 276 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x0 == 0) goto B16;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B11;
        // cmp x9, x8
        // cmp x9, x8
        UnresolvedCall();
        if (x21 != 0) goto B12;
        goto B16;

    B11:
        UnresolvedCall();
        if (x21 == 0) goto B16;

    B12:
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B16:
        UnresolvedCall();
    }

    private void InitSubTab()
    {
        // Generated implementations: 1, 136 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B6:
        if (x0 == 0) goto B25;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B25;
        // cmp x9, x8
        if (ArmCondition.NE) goto B25;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 == 0) goto B29;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if (x20 == 0) goto B21;

    B14:
        if (x19 != 0) goto B24;
        goto B25;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B17:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        if (x20 != 0) goto B14;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B25;

    B24:
        TailCall(Sekai.UI.ListView.OnExcuteAllCell);

    B25:
        UnresolvedCall();
    }

    public void Initialize(UIPartsTabListCellBase.ViewData[] datas, UIPartsTabListCellBase.ViewData selectData)
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x21 == 0) goto B5;
        goto B6;

    B5:

    B6:
        UnresolvedCall();
        UIPartsTabList.GetSelectTabViewData(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B18;
        UnresolvedCall();
        if (w8 == 0) goto B21;
        if (x1 == 0) goto B12;

    B20:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B16;
        goto B18;

    B21:
        UnresolvedCall();
        if (x1 != 0) goto B20;

    B12:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B18;

    B16:
        if (x0 == 0) goto B18;
        UI.ListView.CreateViewItem(/* … */);
        TailCall(Sekai.UIPartsTabList.InitSubTab);

    B18:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        // cmp w10, w9
        if (ArmCondition.LO) goto B8;
        // cmp x8, x1
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B9;
        // cmp w9, w10
        if (ArmCondition.HS) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        CallIndirect(x9);
        UIPartsTabList.OnUpdateSelectedDisplay(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public void OnExcuteAllCell(Action<ListViewItem, int> onExcuteAllCell)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ListView.OnExcuteAllCell);

    B5:
        UnresolvedCall();
    }

    public void OnSelect(UIPartsTabListCellBase.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp x8, x20
        if (ArmCondition.EQ) goto B10;
        UIPartsTabList.GetSelectTabViewData(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        UI.ListView.OnExcuteAllCell(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x1 == 0) goto B11;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B8;

    B7:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);

    B8:
        UIPartsTabList.OnTapSubTabList(/* … */);
        if (x8 == 0) goto B11;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnTapSubTabList(UIPartsTabListCellBase.ViewData data)
    {
        // Generated implementations: 3, 876 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        if (x0 == 0) goto B49;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B49;
        // cmp w9, w8
        if (ArmCondition.EQ) goto B14;

    B12:
        if (x8 == 0) goto B49;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B15;

    B14:
        UIPartsTabList.HideSubTabList(/* … */);
        TailCall(Sekai.UIPartsTabList.SetSubTabListArrowRotationAll);

    B15:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B49;
        UnresolvedCall();
        if (x0 == 0) goto B49;
        UnresolvedCall();
        if (x8 == 0) goto B49;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B49;
        UIPartsSubTabList.Initialize(/* … */);
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        UI.ListView.EnableScroll(/* … */);
        if (w8 == 0) goto B36;
        if (x0 == 0) goto B49;
        UIPartsSubTabList.DefaultPadding(/* … */);
        if (x8 == 0) goto B49;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B49;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x8 == 0) goto B49;
        if (x22 == 0) goto B49;
        if (x0 == 0) goto B49;
        _ = UnityEngine.RectOffset.top;
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        CallIndirect(x9);
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        UI.ListView.SetContentPosition(/* … */);
        if (x21 == 0) goto B49;
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B49;
        goto B43;

    B36:
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        UIPartsSubTabList.SetupMiddleAlign(/* … */);
        if (x21 == 0) goto B49;
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B49;

    B43:
        if (x8 == 0) goto B49;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UIPartsSubTabList.Initialize(/* … */);
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B49;
        UI.ListView.OnExcuteAllCell(/* … */);
        TailCall(Sekai.UIPartsTabList.ShowSubTabList);

    B49:
        UnresolvedCall();
    }

    private void OnUpdateSelectedDisplay(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        // cmp w10, w9
        if (ArmCondition.LO) goto B11;
        // cmp x8, x1
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B12;
        // cmp w9, w10
        if (ArmCondition.HS) goto B13;
        UIPartsTabList.GetSelectTabViewData(/* … */);
        // cmp x0, x8
        if (ArmCondition.EQ) goto B15;
        goto B16;

    B15:
        UnresolvedCall();

    B16:
        TailJumpIndirect(x2);

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    private void SetSubTabListArrowRotation(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w10, w9
        if (ArmCondition.LO) goto B11;
        // cmp x8, x1
        if (ArmCondition.NE) goto B11;

    B5:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B7:
        if (x19 == 0) goto B12;
        TailCall(Sekai.UIPartsTabListCellBase.SetSubTabListArrowRotation);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B10:
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    private void SetSubTabListArrowRotationAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        UI.ListView.OnExcuteAllCell(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B9;
        TailCall(Sekai.UIPartsTabListCellBase.ReverseSubTabListArrowRotation);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void SetupMiddleAlign(int cellCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        if (x20 == 0) goto B8;
        // fcmp s0, s1
        TailCall(UnityEngine.RectOffset.set_top);

    B8:
        UnresolvedCall();
    }

    private void ShowSubTabList()
    {
        // Generated implementations: 2, 56 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B26:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;

    B6:
        if (x0 == 0) goto B24;
        _ = UnityEngine.GameObject.transform;
        if (x19 == 0) goto B24;
        if (x0 == 0) goto B11;
        // cmp x9, x8
        // cmp x9, x8
        UnresolvedCall();
        UIPartsTabList.SetSubTabListArrowRotationAll(/* … */);
        if (x0 != 0) goto B27;
        goto B24;

    B11:
        UnresolvedCall();
        UIPartsTabList.SetSubTabListArrowRotationAll(/* … */);
        if (x0 == 0) goto B24;

    B27:
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 == 0) goto B29;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B19;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B16:
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);

    B19:
        if (x20 == 0) goto B24;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        DG.Tweening.DOTween.To(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B24:
        UnresolvedCall();
    }

    public ListView get_ListView()
    {
        return Result();
    }

    public bool get_VisibleBackPanel()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B9:
        UnresolvedCall();
    }

    public void set_ListView(ListView value)
    {
        TailCall(Unresolved);
    }

    public void set_VisibleBackPanel(bool value)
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
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

}
