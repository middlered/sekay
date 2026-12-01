// Sekai.Mysekai.ScreenLayerMysekaiInventory
namespace Sekai.Mysekai;

class ScreenLayerMysekaiInventory
{
    public ScreenLayerMysekaiInventory()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void ApplyFixtureFilter()
    {
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B3;
        Mysekai.ContentList.InventoryContentListSelector.UpdateView(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.ContentList.InventoryContentListSelector.SelectFixtureFirstItem);

    B3:
        UnresolvedCall();
    }

    private UniTask ExecuteHarvestLogData()
    {
        // Async MoveNext: 996 bytes, 62 blocks, 26 conditional branches.
        // Async call: Sekai.Mysekai.HarvestUserDataManager.WaitHarvestSync x1
        // Async call: Sekai.Mysekai.HarvestUserDataManager.get_Instance x2
        // Async call: Sekai.ScreenLayer.ScreenBootDone x1
        // Generated implementations: 2, 1008 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private Color GetDenomTextColor(int have, int limit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        // cmp w20, w19
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        // cmp w11, w9
        if (ArmCondition.HS) goto B7;
        // cmp w11, w9
        if (ArmCondition.LO) goto B8;

    B5:
        // cmp x9, x8
        goto B16;

    B6:
        goto B16;

    B7:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B5;

    B8:

    B16:
        UnresolvedCall();
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        Mysekai.EventDispatcher.Register(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.MysekaiUtility.HideMysekaiMultiplayUI(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    private void OnChangedFixtureFilterSetting(MysekaiEventDataBase eventDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B5;

    B4:
        return;

    B5:
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        Mysekai.ContentList.InventoryContentListSelector.UpdateView(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.ContentList.InventoryContentListSelector.SelectFixtureFirstItem);

    B8:
        UnresolvedCall();
    }

    private void OnDisassemble(SuiteUser updatedResources)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B20;
        if (x0 == 0) goto B20;
        UI.ListView.GetContentPosition(/* … */);
        // cmp w9, w11
        if (ArmCondition.LO) goto B7;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B11;

    B7:
        // cmp w9, w11
        if (ArmCondition.LO) goto B9;
        // cmp x8, x10
        if (ArmCondition.EQ) goto B15;

    B9:
        Mysekai.ScreenLayerMysekaiInventory.UpdateLimitText(/* … */);
        if (x0 != 0) goto B18;
        goto B20;

    B11:
        if (x0 == 0) goto B20;
        Mysekai.ContentList.ContentListSelector.UpdateCellDataListAll(/* … */);
        if (x0 == 0) goto B20;
        Mysekai.ContentList.ContentListSelector.UpdateListViewAll(/* … */);
        Mysekai.ScreenLayerMysekaiInventory.OnFixtureContentDisassemble(/* … */);
        Mysekai.ScreenLayerMysekaiInventory.SetFixtureRecycleButton(/* … */);
        Mysekai.ScreenLayerMysekaiInventory.UpdateLimitText(/* … */);
        if (x0 != 0) goto B18;
        goto B20;

    B15:
        if (x0 == 0) goto B20;
        Mysekai.ContentList.ContentListSelector.UpdateCellDataListAll(/* … */);
        if (x0 == 0) goto B20;
        Mysekai.ContentList.ContentListSelector.UpdateListViewAll(/* … */);
        Mysekai.ScreenLayerMysekaiInventory.UserResourceContentDisassemble(/* … */);
        Mysekai.ScreenLayerMysekaiInventory.SetUserResourceRecycleButton(/* … */);
        Mysekai.ScreenLayerMysekaiInventory.UpdateLimitText(/* … */);
        if (x0 == 0) goto B20;

    B18:
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        Mysekai.ScreenLayerMysekaiInventory.SelectContent(/* … */);
        if (x0 == 0) goto B20;
        UI.ListView.SetContentPosition(/* … */);
        Mysekai.ContentList.ContentListBase.SetSelectedObjectAndIndex(/* … */);
        _ = Mysekai.Site.SiteManager.IsExistInstance;
        if (w0 == 0) goto B27;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B20;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B27;
        // cmp w11, w10
        if (ArmCondition.LO) goto B27;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B28;

    B27:
        return;

    B28:
        if (x0 == 0) goto B20;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        UnresolvedCall();
        CallConstructor<Mysekai.RefreshBulkHarvestAvailabilityEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B20:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B4:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        Mysekai.Inventory.InventoryPreview.Release(/* … */);
        Mysekai.MysekaiFixtureFilteredData.SaveToStorage(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        Mysekai.EventDispatcher.Remove(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.ContentList.InventoryContentListSelector.Dispose);

    B6:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B4:
        UnresolvedCall();
    }

    private object OnFixtureContentDisassemble(SuiteUser updatedResources, FixtureInventoryContentList fixtureInventoryContentList, object disassembleObj)
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B111;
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

    B111:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B106;
        if (x22 == 0) goto B16;
        // cmp w10, w8
        if (ArmCondition.LO) goto B110;
        // cmp x9, x1
        if (ArmCondition.NE) goto B110;
        // cmp w10, w8
        if (ArmCondition.LO) goto B110;
        // cmp x8, x1
        if (ArmCondition.NE) goto B110;
        UnresolvedCall();
        if (x20 == 0) goto B17;

    B9:
        if (x21 == 0) goto B106;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B115;
        goto B106;

    B16:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B17:
        if (x8 == 0) goto B43;
        if ((w8 & (1UL << 0)) != 0) goto B44;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B45;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B46;
        goto B47;

    B22:
        CallIndirect(x8);
        if (x0 == 0) goto B106;

    B115:
        if (x9 == 0) goto B116;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B117;
        if (ArmCondition.NE) goto B25;

    B116:
        UnresolvedCall();
        CallIndirect(x9);
        // cmp w0, #0
        if (ArmCondition.LE) goto B37;

    B28:
        if (x23 == 0) goto B106;
        if (w8 != 0) goto B95;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B120;
        goto B106;

    B117:
        CallIndirect(x9);
        // cmp w0, #0
        if (ArmCondition.GT) goto B28;

    B37:
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B51;
        goto B52;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B44:
        if (w8 == 0) goto B20;

    B45:
        if ((w8 & (1UL << 0)) != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        if (w8 != 0) goto B119;
        UnresolvedCall();

    B119:
        CP.LogUtility.LogError(/* … */);
        goto B109;

    B50:
        CallIndirect(x8);
        if (x8 == 0) goto B52;

    B51:
        // cmp w12, w11
        if (ArmCondition.HS) goto B54;

    B52:
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B57;
        goto B55;

    B54:
        // cmp x10, x9
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B57;

    B55:
        if (x0 == 0) goto B106;
        Mysekai.ContentList.InventoryContentListSelector.SelectFixtureFirstItem(/* … */);

    B57:
        goto B109;

    B58:
        CallIndirect(x8);
        if (x0 == 0) goto B106;

    B120:
        if (x9 == 0) goto B121;

    B61:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B122;
        if (ArmCondition.NE) goto B61;

    B121:
        UnresolvedCall();
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B66;

    B64:
        goto B94;

    B122:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B64;

    B66:
        if (x9 == 0) goto B70;

    B68:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B72;
        if (ArmCondition.NE) goto B68;

    B70:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B123;
        goto B106;

    B72:
        CallIndirect(x8);
        if (x0 == 0) goto B106;

    B123:
        if (x9 == 0) goto B124;

    B75:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B125;
        if (ArmCondition.NE) goto B75;

    B124:
        UnresolvedCall();
        CallIndirect(x9);
        // cmp w23, w0
        if (ArmCondition.GE) goto B80;
        goto B95;

    B125:
        CallIndirect(x9);
        // cmp w23, w0
        if (ArmCondition.LT) goto B95;

    B80:
        if (x9 == 0) goto B84;

    B82:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B85;
        if (ArmCondition.NE) goto B82;

    B84:
        UnresolvedCall();
        goto B86;

    B85:

    B86:
        CallIndirect(x8);
        if (x0 == 0) goto B106;
        if (x9 == 0) goto B127;

    B89:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B92;
        if (ArmCondition.NE) goto B89;

    B127:
        UnresolvedCall();
        goto B128;

    B92:

    B128:
        CallIndirect(x9);

    B94:

    B95:
        if (x9 == 0) goto B99;

    B97:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B105;
        if (ArmCondition.NE) goto B97;

    B99:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B106;

    B23:
        if (x9 == 0) goto B129;

    B102:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B107;
        if (ArmCondition.NE) goto B102;

    B129:
        UnresolvedCall();
        goto B130;

    B105:
        CallIndirect(x8);
        if (x0 != 0) goto B23;

    B106:
        UnresolvedCall();

    B107:

    B130:
        CallIndirect(x9);

    B109:
        return Result();

    B110:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 3, 304 bytes total.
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
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B22;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B22;
        Mysekai.ContentList.InventoryContentListSelector.SetSortOrderAction(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B22;
        Mysekai.ContentList.InventoryContentListSelector.SetSortDropDownAction(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        Mysekai.ContentList.ContentListSelector.SetTabClickSe(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B22;
        Mysekai.Inventory.InventoryPreview.SetRecycleButtonAction(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B22;
        Mysekai.Inventory.InventoryPreview.Setup(/* … */);
        if (x0 == 0) goto B22;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B22;
        Mysekai.ScreenLayerMysekaiInventory.UpdateLimitText(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.ContentList.InventoryContentListSelector.SelectFixtureFirstItem(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.ContentList.InventoryContentListSelector.SelectUserResourceFirstItem(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.ContentList.InventoryContentListSelector.SelectUserResourceFirstItem(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.ContentList.InventoryContentListSelector.SelectUserResourceFirstItem(/* … */);
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);

    B22:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnSearch()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Mysekai.MysekaiFixtureTagUtility.ShowMysekaiFixtureSearchDialog);
    }

    private void OnSelectContentType(int contentType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        if (x20 == 0) goto B34;
        // cmp w8, w21
        if (ArmCondition.LS) goto B35;
        // cmp w26, w8
        if (ArmCondition.NE) goto B6;

    B5:
        return;

    B6:
        if (x0 == 0) goto B34;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B34;
        if (x8 == 0) goto B34;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        if (x22 == 0) goto B34;
        // cmp w8, w21
        if (ArmCondition.LS) goto B35;
        if (x0 == 0) goto B34;
        // cmp w8, #8
        Mysekai.Inventory.InventoryPreview.SetRecycleButtonState(/* … */);
        if (x0 == 0) goto B34;
        // cmp w8, #6
        Mysekai.ContentList.InventoryContentListSelector.SetFixtureFilterToggleActive(/* … */);
        Mysekai.ScreenLayerMysekaiInventory.UpdateLimitText(/* … */);
        if (x0 == 0) goto B34;
        Mysekai.ContentList.InventoryContentListSelector.GetContentDataCount(/* … */);
        if (w0 == 0) goto B23;
        if (x20 == 0) goto B25;
        if (x0 == 0) goto B34;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B34;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B34;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiInventory.SelectContent);

    B23:
        if (x0 == 0) goto B34;
        TailCall(Sekai.Mysekai.Inventory.InventoryPreview.ShowEmpty);

    B25:
        if (x0 == 0) goto B34;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B34;
        // cmp w8, #6
        if (ArmCondition.NE) goto B30;
        if (x0 == 0) goto B34;
        TailCall(Sekai.Mysekai.ContentList.InventoryContentListSelector.SelectFixtureFirstItem);

    B30:
        // cmp w8, #3
        if (ArmCondition.HS) goto B5;
        if (x19 == 0) goto B34;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B34;
        TailCall(Sekai.Mysekai.ContentList.InventoryContentListSelector.SelectUserResourceFirstItem);

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
    }

    private void OnSelectTab(UIPartsLeftTabListCellBase.ViewData prev, UIPartsLeftTabListCellBase.ViewData next)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B52;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B55;

    B6:
        if (x0 == 0) goto B52;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.LO) goto B10;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B11;

    B10:
        return;

    B55:
        if (x22 == 0) goto B52;
        if (x9 == 0) goto B60;

    B58:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B58;

    B60:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B26;
        goto B10;

    B11:
        if (x22 == 0) goto B52;
        if (x9 == 0) goto B62;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B63;
        if (ArmCondition.NE) goto B14;

    B62:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B29;
        goto B10;

    B25:
        CallIndirect(x8);
        if (w0 == 0) goto B10;

    B26:
        Mysekai.FixtureInventoryContentList.GetSelected(/* … */);
        if (x0 == 0) goto B36;
        Mysekai.ScreenLayerMysekaiInventory.SelectContent(/* … */);
        return;

    B63:
        CallIndirect(x8);
        if (w0 == 0) goto B10;

    B29:
        Mysekai.ContentList.UserResourceContentList.GetSelected(/* … */);
        if (x0 == 0) goto B42;
        if (x20 == 0) goto B52;
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B51;

    B36:
        if (x20 == 0) goto B52;
        if (x9 == 0) goto B47;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B39;
        goto B47;

    B42:
        if (x20 == 0) goto B52;
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        goto B49;

    B48:

    B49:
        CallIndirect(x8);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiInventory.SelectContent);

    B50:

    B51:
        CallIndirect(x8);
        Mysekai.ScreenLayerMysekaiInventory.SelectContent(/* … */);
        return;

    B52:
        UnresolvedCall();
    }

    private void OnSortDropDown()
    {
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiInventory.UpdateSelectContent);
    }

    private void OnSortOrder()
    {
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiInventory.UpdateSelectContent);
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void SelectContent(ContentListBase contentListBase, object obj, int selectIndex)
    {
        // Generated implementations: 1, 268 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B19;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B21;
        Mysekai.Inventory.InventoryPreview.Setup(/* … */);
        if (x0 == 0) goto B21;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B21;
        CallIndirect(x9);
        if (x20 == 0) goto B21;
        // cmp w8, #6
        if (ArmCondition.NE) goto B18;
        // cmp w10, w9
        if (ArmCondition.LO) goto B22;
        // cmp x8, x1
        if (ArmCondition.NE) goto B22;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiInventory.SetFixtureRecycleButton);

    B18:
        // cmn w8, #3
        if (ArmCondition.HS) goto B20;

    B19:
        return;

    B20:
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiInventory.SetUserResourceRecycleButton);

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    private void SetFixtureRecycleButton(FixtureInventoryContentList fixtureInventoryContentList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        Mysekai.ContentList.InventoryContentListSelector.GetCellDataList(/* … */);
        if (x0 == 0) goto B19;
        // cmp w10, w9
        if (ArmCondition.LO) goto B23;
        // cmp x8, x1
        if (ArmCondition.NE) goto B23;
        if (w8 == 0) goto B16;
        if ((w1 & (1UL << 31)) != 0) goto B16;
        // cmp w1, w8
        if (ArmCondition.GE) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        if (x20 == 0) goto B19;
        // cmp w8, #0
        // ccmp w9, #2, #4, gt
        if (x0 == 0) goto B19;
        Mysekai.Inventory.InventoryPreview.SetRecycleButtonState(/* … */);
        if (x0 == 0) goto B19;
        Mysekai.Inventory.InventoryPreview.SetRecycleButtonEnable(/* … */);
        return;

    B16:
        if (x0 == 0) goto B19;
        Mysekai.Inventory.InventoryPreview.SetRecycleButtonState(/* … */);
        if (x0 == 0) goto B19;
        TailCall(Sekai.Mysekai.Inventory.InventoryPreview.SetRecycleButtonEnable);

    B19:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    private void SetRecycleButton(bool canDisassembled, bool buttonEnabled)
    {
        if (x0 == 0) goto B3;
        Mysekai.Inventory.InventoryPreview.SetRecycleButtonState(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.Inventory.InventoryPreview.SetRecycleButtonEnable);

    B3:
        UnresolvedCall();
    }

    private void SetUserResourceRecycleButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        Mysekai.ContentList.InventoryContentListSelector.GetCellDataList(/* … */);
        if (x0 == 0) goto B14;
        // cmp w10, w9
        if (ArmCondition.LO) goto B15;
        // cmp x8, x1
        if (ArmCondition.NE) goto B15;
        if (w8 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        Mysekai.Inventory.InventoryPreview.SetRecycleButtonState(/* … */);
        if (x0 == 0) goto B14;
        // cmp w20, #0
        Mysekai.Inventory.InventoryPreview.SetRecycleButtonEnable(/* … */);
        return;

    B11:
        if (x0 == 0) goto B14;
        Mysekai.Inventory.InventoryPreview.SetRecycleButtonState(/* … */);
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.Inventory.InventoryPreview.SetRecycleButtonEnable);

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private void SetupInventoryContent(object obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B4;
        TailCall(Sekai.Mysekai.Inventory.InventoryPreview.Setup);

    B4:
        UnresolvedCall();
    }

    private void UpdateLimitText(ContentListType contentListType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, #7
        if (ArmCondition.EQ) goto B12;
        // cmp w20, #6
        if (ArmCondition.NE) goto B23;
        MysekaiUserDataUtility.GetFixtureTotalCount(/* … */);
        MysekaiUserDataUtility.GetFixtureMaxCount(/* … */);
        if (x0 == 0) goto B25;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B34;
        if (w8 == 0) goto B32;

    B28:
        if (x20 != 0) goto B33;
        goto B25;

    B12:
        MysekaiUserDataUtility.GetTotalMaterialPossession(/* … */);
        MysekaiUserDataUtility.GetMaterialMaxCount(/* … */);
        if (x0 == 0) goto B25;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B36;
        if (w8 != 0) goto B28;

    B32:
        UnresolvedCall();
        if (x20 == 0) goto B25;

    B33:
        // cmp w21, w22
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B25;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B25;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B23:
        if (x0 == 0) goto B25;
        TailCall(UnityEngine.GameObject.SetActive);

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B28;
        goto B32;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B28;
        goto B32;

    B25:
        UnresolvedCall();
    }

    private void UpdateSelectContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B43;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B48;

    B6:
        if (x0 == 0) goto B43;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B40;
        // cmp w11, w10
        if (ArmCondition.LO) goto B40;
        // cmp x9, x8
        if (ArmCondition.NE) goto B40;
        if (x20 == 0) goto B43;
        if (x9 == 0) goto B47;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B13;

    B47:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B33;
        goto B40;

    B48:
        if (x20 == 0) goto B43;
        if (x9 == 0) goto B49;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B20;

    B49:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B25;
        goto B40;

    B50:
        CallIndirect(x8);
        if (w0 == 0) goto B40;

    B25:
        if (x0 == 0) goto B43;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x21 == 0) goto B43;
        if (x9 == 0) goto B39;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B29;
        goto B39;

    B52:
        CallIndirect(x8);
        if (w0 == 0) goto B40;

    B33:
        if (x0 == 0) goto B43;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x21 == 0) goto B43;
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B42;

    B40:
        return;

    B41:

    B42:
        CallIndirect(x8);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiInventory.SelectContent);

    B43:
        UnresolvedCall();
    }

    private void UpdateSelectContent(ListViewItem cell, int selectIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w9, w11
        if (ArmCondition.LO) goto B5;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B8;

    B5:
        // cmp w9, w11
        if (ArmCondition.LO) goto B7;
        // cmp x8, x10
        if (ArmCondition.EQ) goto B9;

    B7:
        return;

    B8:
        // cmp w8, w20
        TailCall(Sekai.UI.FixtureSelectCell.SetSelected);

    B9:
        // cmp w8, w20
        TailCall(Sekai.Mysekai.ContentList.UIPartsItemThumbnailListViewItem.SetSelected);
    }

    private object UserResourceContentDisassemble(SuiteUser suiteUser, UserResourceContentList userResourceContentList, object disassembleObj)
    {
        // Generated implementations: 2, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B133;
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

    B133:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B11;
        if (x23 == 0) goto B128;
        if (x22 == 0) goto B16;
        // cmp w10, w8
        if (ArmCondition.LO) goto B132;
        // cmp x9, x1
        if (ArmCondition.NE) goto B132;
        // cmp w10, w8
        if (ArmCondition.LO) goto B132;
        // cmp x8, x1
        if (ArmCondition.NE) goto B132;
        UnresolvedCall();
        if (x0 != 0) goto B17;
        goto B128;

    B11:
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B34;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B35;
        goto B36;

    B16:
        UnresolvedCall();
        if (x0 == 0) goto B128;

    B17:
        _ = UserResource.ResourceType;
        // cmp w0, #0x29
        if (ArmCondition.EQ) goto B22;
        // cmp w0, #0x2a
        if (ArmCondition.EQ) goto B137;
        // cmp w0, #0x2b
        if (ArmCondition.NE) goto B46;
        if (x21 == 0) goto B128;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B24;

    B137:
        if (x8 == 0) goto B39;
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B139:
        UnresolvedCall();
        if (w8 != 0) goto B41;

    B140:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B22:
        if (x21 == 0) goto B128;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B24:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B128;
        if (x9 != 0) goto B47;
        goto B50;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B33:
        if (w8 == 0) goto B14;

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        CP.LogUtility.LogError(/* … */);
        goto B131;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B139;

    B40:
        if (w8 == 0) goto B140;

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        CP.LogUtility.LogError(/* … */);

    B46:
        if (x9 == 0) goto B50;

    B47:

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B142;
        goto B128;

    B52:
        CallIndirect(x8);
        if (x0 == 0) goto B128;

    B142:
        if (x9 == 0) goto B143;

    B55:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B144;
        if (ArmCondition.NE) goto B55;

    B143:
        UnresolvedCall();
        CallIndirect(x9);
        // cmp w0, #0
        if (ArmCondition.LE) goto B66;

    B58:
        if (w24 != 0) goto B117;
        if (x9 == 0) goto B63;

    B61:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B80;
        if (ArmCondition.NE) goto B61;

    B63:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B145;
        goto B128;

    B144:
        CallIndirect(x9);
        // cmp w0, #0
        if (ArmCondition.GT) goto B58;

    B66:
        if (x9 == 0) goto B70;

    B68:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B72;
        if (ArmCondition.NE) goto B68;

    B70:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B73;
        goto B74;

    B72:
        CallIndirect(x8);
        if (x8 == 0) goto B74;

    B73:
        // cmp w12, w11
        if (ArmCondition.HS) goto B76;

    B74:
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B79;
        goto B77;

    B76:
        // cmp x10, x9
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B79;

    B77:
        if (x0 == 0) goto B128;
        Mysekai.ContentList.InventoryContentListSelector.SelectUserResourceFirstItem(/* … */);

    B79:
        goto B131;

    B80:
        CallIndirect(x8);
        if (x0 == 0) goto B128;

    B145:
        if (x9 == 0) goto B146;

    B83:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B147;
        if (ArmCondition.NE) goto B83;

    B146:
        UnresolvedCall();
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B88;

    B86:
        goto B116;

    B147:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B86;

    B88:
        if (x9 == 0) goto B92;

    B90:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B94;
        if (ArmCondition.NE) goto B90;

    B92:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B148;
        goto B128;

    B94:
        CallIndirect(x8);
        if (x0 == 0) goto B128;

    B148:
        if (x9 == 0) goto B149;

    B97:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B150;
        if (ArmCondition.NE) goto B97;

    B149:
        UnresolvedCall();
        CallIndirect(x9);
        // cmp w24, w0
        if (ArmCondition.GE) goto B102;
        goto B117;

    B150:
        CallIndirect(x9);
        // cmp w24, w0
        if (ArmCondition.LT) goto B117;

    B102:
        if (x9 == 0) goto B106;

    B104:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B107;
        if (ArmCondition.NE) goto B104;

    B106:
        UnresolvedCall();
        goto B108;

    B107:

    B108:
        CallIndirect(x8);
        if (x0 == 0) goto B128;
        if (x9 == 0) goto B152;

    B111:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B114;
        if (ArmCondition.NE) goto B111;

    B152:
        UnresolvedCall();
        goto B153;

    B114:

    B153:
        CallIndirect(x9);

    B116:

    B117:
        if (x9 == 0) goto B121;

    B119:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B127;
        if (ArmCondition.NE) goto B119;

    B121:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B128;

    B154:
        if (x9 == 0) goto B155;

    B124:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B129;
        if (ArmCondition.NE) goto B124;

    B155:
        UnresolvedCall();
        goto B156;

    B127:
        CallIndirect(x8);
        if (x0 != 0) goto B154;

    B128:
        UnresolvedCall();

    B129:

    B156:
        CallIndirect(x9);

    B131:
        return Result();

    B132:
        UnresolvedCall();
    }

    private static ContentListType[] get_ContentListTypes()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        return Result();
    }

}
