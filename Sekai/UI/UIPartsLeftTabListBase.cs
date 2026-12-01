// Sekai.UI.UIPartsLeftTabListBase
namespace Sekai.UI;

class UIPartsLeftTabListBase
{
    protected UIPartsLeftTabListBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
    }

    private UIPartsLeftTabListCellBase.ViewData GetSelectTabViewData(UIPartsLeftTabListCellBase.ViewData viewData)
    {
        // Generated implementations: 2, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (x8 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B38;
        if (x26 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;
        goto B25;

    B23:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B17;

    B24:
        // cmp w27, w8
        if (ArmCondition.GE) goto B38;

    B25:
        if (x22 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        if (x23 != 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B23;

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    public virtual void Initialize(UIPartsLeftTabListCellBase.ViewData[] dataList, int selectedId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        CallIndirect(x9);
        return;

    B4:
        UnresolvedCall();
    }

    public virtual void Initialize(UIPartsLeftTabListCellBase.ViewData[] datas, UIPartsLeftTabListCellBase.ViewData selectedViewData)
    {
        UI.UIPartsLeftTabListBase.SetCellData(/* … */);
        UI.UIPartsLeftTabListBase.SetScroller(/* … */);
        TailCall(Sekai.UI.UIPartsLeftTabListBase.SetScrollRect);
    }

    private void OnCreateCell(int dataIndex, int itemIndex, GameObject instance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B12;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B12;
        // cmp w9, w19
        if (ArmCondition.LS) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        // cmp w9, w19
        if (ArmCondition.LS) goto B13;
        if (x21 == 0) goto B12;
        UnresolvedCall();
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    private void OnSelect(UIPartsLeftTabListCellBase.ViewData viewData)
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B6;
        if (w8 == 0) goto B8;
        if (x22 != 0) goto B12;
        goto B9;

    B6:
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B7:
        CP.SystemUtility.SafeCallback(/* … */);
        goto B15;

    B8:
        UnresolvedCall();
        if (x22 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B13:
        UI.UIPartsLeftTabListBase.SetSelected(/* … */);
        if (x0 == 0) goto B16;
        FixedSizeReuseScroller.Refresh(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void Refresh(bool resetContentPosition = false)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.FixedSizeReuseScroller.Refresh);

    B5:
        UnresolvedCall();
    }

    private void SetCellData(UIPartsLeftTabListCellBase.ViewData[] datas, UIPartsLeftTabListCellBase.ViewData selectedViewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UI.UIPartsLeftTabListBase.SetSelected(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B5;
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void SetScrollRect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        _ = UI.CustomScrollRect.Scrollable;
        if (x0 == 0) goto B9;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UI.CustomImage.SetActive(/* … */);
        if (w20 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B9;
        TailCall(Unresolved);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void SetScrollableIcon()
    {
        if (x0 == 0) goto B5;
        UI.CustomScrollRect.GetReachedEdge(/* … */);
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B5;
        // cmp w8, #0
        UI.CustomImage.set_Alpha(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #0
        TailCall(Sekai.UI.CustomImage.set_Alpha);

    B5:
        UnresolvedCall();
    }

    private void SetScroller()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.FixedSizeReuseScroller.Refresh);

    B9:
        UnresolvedCall();
    }

    public void SetSelected(UIPartsLeftTabListCellBase.ViewData viewData)
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x22 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x22 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        UI.UIPartsLeftTabListBase.GetSelectTabViewData(/* … */);
        if (x0 == 0) goto B11;
        return;

    B11:
        UnresolvedCall();
    }

    public Action<UIPartsLeftTabListCellBase.ViewData> get_OnSelectCell()
    {
        return Result();
    }

    public Action get_OnSelectedCell()
    {
        return Result();
    }

    public void set_OnSelectCell(Action<UIPartsLeftTabListCellBase.ViewData> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnSelectedCell(Action value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 1.
}
