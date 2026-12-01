// Sekai.ScreenLayerCostumeShop
namespace Sekai;

class ScreenLayerCostumeShop
{
    public ScreenLayerCostumeShop()
    {
        TailCall(Sekai.ScreenLayerAreaShopBase..ctor);
    }

    private void ChangePurchaseStep(ScreenLayerCostumeShop.PurchaseStepType nextStep)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B33;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x1 != 0) goto B34;
        goto B33;

    B9:
        CallIndirect(x8);
        if (x1 == 0) goto B33;

    B34:
        if (x21 == 0) goto B17;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B26;
        if (w20 != 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B33;
        UIParts3DCharacterViewer.ChangeCostumeParts(/* … */);
        if (x0 == 0) goto B33;
        UI.CostumeShopSelectView.UpdateSelectedCostumeInfo(/* … */);
        if (x21 != 0) goto B19;
        goto B33;

    B17:
        UnresolvedCall();

    B18:
        if (x21 == 0) goto B33;

    B19:
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        ScreenLayerCostumeShop.UpdateView(/* … */);
        return;

    B26:
        UnresolvedCall();
        CostumeShopCell.ViewData.SelectColors(/* … */);
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B33;
        UI.CostumeShopColorSelectView.SetSelectedCellData(/* … */);
        ScreenLayerCostumeShop.UpdateSelectedColorInfo(/* … */);
        if (x0 == 0) goto B33;
        UI.CostumeShopColorSelectView.CreateViewItem(/* … */);
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        UIParts3DCharacterViewer.ChangeCostumeParts(/* … */);
        if (x21 != 0) goto B19;

    B33:
        UnresolvedCall();
    }

    private void InitializeModelCostume()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UserDataManager.GetCharacterCostume3D(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        return;

    B6:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.LogUtility.LogError);

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B18:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        ScreenLayerAreaShopBase.OnBoot(/* … */);
        if (x0 == 0) goto B2;
        UIParts3DViewerBase.Initialize(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B2:
        UnresolvedCall();
    }

    private void OnChangeModel(CharacterModelRenderStudio studio)
    {
        // cmp x9, x8
        if (ArmCondition.EQ) goto B3;
        if (x1 == 0) goto B5;
        CharacterModelRenderStudio.PlayMotion(/* … */);
        TailCall(Unresolved);

    B3:
        if (x1 == 0) goto B5;
        TailCall(Sekai.CharacterModelRenderStudio.PlayMotion);

    B5:
        UnresolvedCall();
    }

    private void OnChangeUnitType(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, w20
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        UnresolvedCall();
        ScreenLayerCostumeShop.InitializeModelCostume(/* … */);
        TailCall(Sekai.ScreenLayerCostumeShop.RefreshModel);

    B7:
        UnresolvedCall();
    }

    private void OnChangedSortCategory(CostumeSelectSortDropdown.CostumeSortKey sortKey)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        TailCall(Sekai.ScreenLayerCostumeShop.Refresh);
    }

    private void OnChangedSortOrder(SortOrderBy sortOrder)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        TailCall(Sekai.ScreenLayerCostumeShop.Refresh);
    }

    private void OnClickColorItem(bool isChanged, CostumeShopColorCell.ViewData viewData)
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        CostumeShopCell.ViewData.SelectColors(/* … */);
        ScreenLayerCostumeShop.UpdateSelectedColorInfo(/* … */);
        if (w20 == 0) goto B4;
        TailCall(Sekai.ScreenLayerCostumeShop.RefreshModel);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void OnClickDecideButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B13;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B14;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B9:
        if (x8 == 0) goto B14;
        if (x20 == 0) goto B14;
        TailCall(Sekai.CostumeShopDetailDialog.Setup);

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void OnClickItem(bool isChanged, CostumeShopCell.ViewData viewData)
    {
        if (w1 == 0) goto B3;
        if (x0 == 0) goto B4;
        UI.CostumeShopSelectView.UpdateSelectedCostumeInfo(/* … */);
        TailCall(Sekai.ScreenLayerCostumeShop.RefreshModel);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void OnClickNextButton()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B7;
        TailCall(Sekai.ScreenLayerCostumeShop.ChangePurchaseStep);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void OnClickTryOnToggleOff()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        ScreenLayerCostumeShop.ChangePurchaseStep(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B19;
        UI.CostumeShopSelectView.SelectFirstCell(/* … */);
        ScreenLayerCostumeShop.RefreshModel(/* … */);
        if (x0 == 0) goto B19;
        UI.CostumeShopSelectView.CreateViewItem(/* … */);
        if (w8 != 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B14;
        if (w8 != 0) goto B17;
        if (x0 == 0) goto B19;
        goto B16;

    B14:
        if (x0 == 0) goto B19;

    B16:
        CallIndirect(x9);

    B17:
        if (x0 == 0) goto B19;
        // cmp w8, #1
        TailCall(UnityEngine.GameObject.SetActive);

    B19:
        UnresolvedCall();
    }

    public void OnClickTryOnToggleOn()
    {
        if (x0 == 0) goto B15;
        UI.CostumeShopSelectView.CreateViewItem(/* … */);
        if (w8 != 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B9;
        if (x0 == 0) goto B15;
        goto B8;

    B6:
        if (x0 == 0) goto B15;

    B8:
        CallIndirect(x9);

    B9:
        ScreenLayerCostumeShop.UpdateDecideButtonView(/* … */);
        if (x0 == 0) goto B15;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        TailCall(Sekai.UI.CostumeShopColorSelectView.CreateViewItem);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void OnCloseColorSelect()
    {
        TailCall(Sekai.ScreenLayerCostumeShop.ChangePurchaseStep);
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B37;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B37;

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        ScreenLayer.CreateSlideAnimation(/* … */);
        if (x0 == 0) goto B37;
        if (x9 == 0) goto B41;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B12;

    B41:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B43;
        goto B37;

    B42:
        CallIndirect(x9);
        if (x0 == 0) goto B37;

    B43:
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        ScreenLayer.CreateSlideAnimation(/* … */);
        if (x0 == 0) goto B37;
        if (x9 == 0) goto B45;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B22;

    B45:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B47;
        goto B37;

    B46:
        CallIndirect(x9);
        if (x0 == 0) goto B37;

    B47:
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        ScreenLayer.CreateSlideAnimation(/* … */);
        if (x0 == 0) goto B37;
        if (x9 == 0) goto B49;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B49:
        UnresolvedCall();
        goto B50;

    B35:

    B50:
        TailJumpIndirect(x3);

    B37:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        // Async MoveNext: 824 bytes, 47 blocks, 19 conditional branches.
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 836 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnFinishPurchase()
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

    B2:
        if (x8 == 0) goto B40;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B40;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B40;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B44;
        goto B13;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B44:
        if (x20 == 0) goto B40;
        CostumeShopWearDialog.Setup(/* … */);

    B13:
        if (x0 == 0) goto B40;
        UI.CostumeShopSelectView.CreateItemListAll(/* … */);
        if (x0 == 0) goto B40;
        UI.CostumeShopSelectView.CreateViewList(/* … */);
        if (x0 == 0) goto B40;
        UI.CostumeShopColorSelectView.CancelCheckTapSource(/* … */);
        if (x0 == 0) goto B40;
        UI.ListView.GetContentPosition(/* … */);
        if (x20 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        UI.CostumeShopSelectView.SetSelectedCellData(/* … */);
        _ = CostumeShopCell.ViewData.SelectedColorIndex;
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B36;
        CostumeShopCell.ViewData.SelectColors(/* … */);
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B40;
        UI.CostumeShopColorSelectView.SetSelectedCellData(/* … */);
        if (x0 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        UI.CostumeShopSelectView.CreateViewItem(/* … */);
        if (x0 == 0) goto B40;
        UI.CostumeShopSelectView.SetContentPosition(/* … */);
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        UI.CostumeShopColorSelectView.CreateViewItem(/* … */);
        if (x0 == 0) goto B40;
        UI.CostumeShopSelectView.UpdateSelectedCostumeInfo(/* … */);
        ScreenLayerCostumeShop.UpdateSelectedColorInfo(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 != 0) goto B37;
        goto B40;

    B36:
        ScreenLayerCostumeShop.Refresh(/* … */);
        ScreenLayerCostumeShop.UpdateView(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B40;

    B37:
        if (x8 == 0) goto B40;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B40;
        AdjustManager.TrackEvent(/* … */);
        return;

    B40:
        UnresolvedCall();
    }

    private void OnFinishResultOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B8;
        ScreenLayerCostumeShop.InitializeModelCostume(/* … */);
        ScreenLayerCostumeShop.ChangePurchaseStep(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenLayerInsertNoti.Execute);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        TailCall(Sekai.ScreenLayerCostumeShop.RefreshModel);
    }

    private void OnFinishWearDialogCancel()
    {
        TailCall(Sekai.ScreenLayerCostumeShop.OnFinishResultOK);
    }

    private void OnFinishWearDialogOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B11;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B7:
        if (x20 == 0) goto B11;
        TailCall(Sekai.CostumeShopWearResultDialog.Setup);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B15:
        return;

    B11:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        ScreenLayerAreaShopBase.OnInitComponent(/* … */);
        if (x0 == 0) goto B11;
        UnresolvedCall();
        ScreenLayerCostumeShop.OnInitView(/* … */);
        ScreenLayerCostumeShop.SetCallback(/* … */);
        ScreenLayerCostumeShop.UpdateDecideButtonView(/* … */);
        if (w8 != 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B9;
        if (x0 == 0) goto B11;
        goto B8;

    B6:
        if (x0 == 0) goto B11;

    B8:
        CallIndirect(x9);

    B9:
        if (x0 == 0) goto B11;
        // cmp w8, #1
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

    private void OnInitView()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        UI.CostumeShopSelectView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 == 0) goto B12;
        UI.CostumeShopSelectView.SetContentPosition(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerAreaShopBase.OnScreenStart(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        ScreenLayer.CreateSlideAnimation(/* … */);
        if (x0 == 0) goto B33;
        if (x9 == 0) goto B37;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B8;

    B37:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B39;
        goto B33;

    B38:
        CallIndirect(x9);
        if (x0 == 0) goto B33;

    B39:
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        ScreenLayer.CreateSlideAnimation(/* … */);
        if (x0 == 0) goto B33;
        if (x9 == 0) goto B41;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B18;

    B41:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B43;
        goto B33;

    B42:
        CallIndirect(x9);
        if (x0 == 0) goto B33;

    B43:
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        ScreenLayer.CreateSlideAnimation(/* … */);
        if (x0 == 0) goto B33;
        if (x9 == 0) goto B45;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B45:
        UnresolvedCall();
        goto B46;

    B31:

    B46:
        TailJumpIndirect(x3);

    B33:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if (x0 == 0) goto B2;
        UI.CostumeShopSelectView.SaveReadHistory(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B2:
        UnresolvedCall();
    }

    private void Refresh()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        UI.CostumeShopSelectView.CreateViewList(/* … */);
        if (x0 == 0) goto B8;
        UI.CostumeShopSelectView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x19 == 0) goto B8;
        TailCall(Sekai.UI.CostumeShopSelectView.SetContentPosition);

    B8:
        UnresolvedCall();
    }

    private void RefreshModel(ScreenLayerCostumeShop.RefreshType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        UserDataManager.GetCharacterCostume3D(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B12;
        if (w8 != 0) goto B18;
        if (x8 == 0) goto B34;
        if (x9 == 0) goto B19;
        if (x0 == 0) goto B23;
        _ = MasterCostume3DDataModel.Id;
        if (x8 == 0) goto B34;
        if (x8 != 0) goto B35;
        goto B34;

    B12:
        if (x8 == 0) goto B34;
        if (x9 == 0) goto B19;
        if (x0 == 0) goto B29;
        _ = MasterCostume3DDataModel.Id;
        if (x8 == 0) goto B34;
        if (x8 != 0) goto B25;
        goto B34;

    B18:
        return;

    B19:
        if (x8 == 0) goto B34;
        if (x21 == 0) goto B34;
        if (x0 == 0) goto B34;
        TailCall(Sekai.UIParts3DCharacterViewer.SetupCurrentEquipCostume);

    B23:
        if (x9 == 0) goto B34;
        if (x8 == 0) goto B34;

    B35:
        if (x0 == 0) goto B37;

    B36:
        _ = MasterCostume3DDataModel.Id;
        if (x21 != 0) goto B33;
        goto B34;

    B29:
        if (x9 == 0) goto B34;
        if (x8 == 0) goto B34;

    B25:
        if (x0 != 0) goto B36;

    B37:
        if (x8 == 0) goto B34;
        if (x21 == 0) goto B34;

    B33:
        TailCall(Sekai.ScreenLayerCostumeShop.UpdateEquipCostume);

    B34:
        UnresolvedCall();
    }

    private void SetCallback()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B5:
        UnresolvedCall();
    }

    public void Setup(MasterGameCharacter masterCharacter)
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

    B2:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B20;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B11;
        CostumeUtility.IsChangeableUnit(/* … */);
        if (w8 == 0) goto B12;

    B6:
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        UIPartsCostumeUnitChanger.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        goto B15;

    B11:
        UnresolvedCall();
        CostumeUtility.IsChangeableUnit(/* … */);
        if (w8 != 0) goto B6;

    B12:
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);

    B15:
        ScreenLayerCostumeShop.InitializeModelCostume(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        UI.CostumeSelectSortDropdown.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        UIPartsSortOrder.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B20;
        TailCall(Sekai.UIPartsFilterButton.Initialize);

    B20:
        UnresolvedCall();
    }

    private void ShowFilterDialog()
    {
        // Generated implementations: 1, 64 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B9;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B9:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B8;
        TailCall(Sekai.CostumeShopFilterDialog.Initialize);

    B8:
        UnresolvedCall();
    }

    private void UpdateDecideButtonView()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B12;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        // cmp w8, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void UpdateEquipCostume(ScreenLayerCostumeShop.RefreshType type, int bodyId, int accessoryId, int hairId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w24 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.UIParts3DCharacterViewer.ChangeCostumeParts);

    B5:
        if (x8 == 0) goto B8;
        if (x20 == 0) goto B8;
        TailCall(Sekai.UIParts3DCharacterViewer.SetupCurrentEquipCostume);

    B8:
        UnresolvedCall();
    }

    private void UpdateSelectedColorInfo()
    {
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = UserCostume3DShopItem.Status;
        if (x0 == 0) goto B9;
        // cmp w8, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.CostumeShopSelectView.UpdateSelectedCostumeInfo);

    B9:
        UnresolvedCall();
    }

    private void UpdateSelectedCostumeInfo()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CostumeShopSelectView.UpdateSelectedCostumeInfo);

    B5:
        UnresolvedCall();
    }

    private void UpdateTryOnBackGround()
    {
        if (x0 == 0) goto B5;
        // cmp w8, #1
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    private void UpdateTryOnButton()
    {
        if (w8 == 0) goto B2;

    B1:
        return;

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B1;
        if (x0 == 0) goto B8;
        TailJumpIndirect(x3);

    B6:
        if (x0 == 0) goto B8;
        TailJumpIndirect(x3);

    B8:
        UnresolvedCall();
    }

    private void UpdateView()
    {
        ScreenLayerCostumeShop.UpdateDecideButtonView(/* … */);
        if (w8 != 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;
        if (w8 != 0) goto B8;
        if (x0 == 0) goto B10;
        goto B7;

    B5:
        if (x0 == 0) goto B10;

    B7:
        CallIndirect(x9);

    B8:
        if (x0 == 0) goto B10;
        // cmp w8, #1
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

}
