// Sekai.UI.CostumeShopColorSelectView
namespace Sekai.UI;

class CostumeShopColorSelectView
{
    public CostumeShopColorSelectView()
    {
        TailCall(Sekai.UI.CostumeShopViewBase..ctor);
    }

    public void CancelCheckTapSource()
    {
        if (x0 == 0) goto B2;
        TailCall(System.Threading.CancellationTokenSource.Cancel);

    B2:
        return;
    }

    private UniTaskVoid CheckTapAsync(CancellationToken token)
    {
        // Async MoveNext: 2084 bytes, 147 blocks, 55 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x2
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x2
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: UnityEngine.Camera.ScreenPointToRay x1
        // Async call: UnityEngine.Camera.get_main x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.Input.GetMouseButtonDown x1
        // Async call: UnityEngine.Input.GetMouseButtonUp x1
        // Async call: UnityEngine.Input.GetTouch x1
        // Async call: UnityEngine.Object.GetInstanceID x2
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Physics2D.Raycast x1
        // Async call: UnityEngine.RaycastHit2D.get_collider x2
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Async call: UnityEngine.Touch.get_position x1
        // Generated implementations: 2, 2096 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void CreateViewItem(CostumeShopCell.ViewData viewData, TweenRotation newIconTween, ScreenLayerCostumeShop.ShopMode mode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UI.ListView.CreateViewItem(/* … */);
        if (x20 == 0) goto B7;
        TailCall(Sekai.UI.CostumeShopColorSelectView.SetDesigner);

    B7:
        UnresolvedCall();
    }

    private void OnClickColorItem(CostumeShopColorCell cell)
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if (w8 == 0) goto B8;
        if (x23 == 0) goto B9;

    B6:
        if (x22 != 0) goto B17;
        goto B16;

    B8:
        UnresolvedCall();
        if (x23 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B16;

    B17:
        UI.ListView.OnExcuteAllCell(/* … */);
        CostumeShopColorCell.set_IsSelected(/* … */);
        UnresolvedCall();
        if (x2 == 0) goto B16;
        if (x8 == 0) goto B15;
        CallIndirect(x9);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        HeaderUtility.ShowHeader(/* … */);
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if (x0 == 0) goto B4;
        TailCall(System.Threading.CancellationTokenSource.Cancel);

    B4:
        return;
    }

    public override void OnInit(MasterGameCharacter masterCharacter, UnitType selectUnitType, CostumeSelectSortDropdown.CostumeSortKey sortKey, SortOrderBy sortOrderBy, ScreenLayerCostumeShop.FilterType filterType, Action<int> onFinishCreateViewList)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UI.CostumeShopViewBase.OnInit(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x20 == 0) goto B18;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x22 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;

    B13:
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B18;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B13;

    B25:
        return;

    B18:
        UnresolvedCall();
    }

    private void OnInstantiateColorCell(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void OnSetupColorCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B8;
        // cmp w11, w10
        if (ArmCondition.LO) goto B8;
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        CostumeShopColorCell.Setup(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public override void OnStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        HeaderUtility.HideHeader(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public void ResetSelected()
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        if (x19 == 0) goto B10;

    B4:
        TailCall(Sekai.UI.ListView.OnExcuteAllCell);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B4;

    B10:
        UnresolvedCall();
    }

    public void SetContentPosition(Vector2 pos)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B5:
        UnresolvedCall();
    }

    private void SetDesigner(MasterCostume3DShopItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CostumeUtility.GetDesigner(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w21 & (1UL << 0)) == 0) goto B7;
        return;

    B7:
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B9:
        UnresolvedCall();
    }

    public void SetSelectedCellData(CostumeShopColorCell.ViewData viewData)
    {
        TailCall(Unresolved);
    }

    public CostumeShopColorCell.ViewData get_SelectedColorCellData()
    {
        return Result();
    }

    private void set_SelectedColorCellData(CostumeShopColorCell.ViewData value)
    {
        TailCall(Unresolved);
    }

}
