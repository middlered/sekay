// Sekai.ScreenLayerLiveArchiveShop
namespace Sekai;

class ScreenLayerLiveArchiveShop
{
    public ScreenLayerLiveArchiveShop()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private IUIPartsCharacterIconConfiguration[] CreateCharacterIconConfigurations(MasterPaidVirtualLive[] paidVirtualLives)
    {
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B47;
        if (x21 == 0) goto B23;
        // cmp w8, #1
        if (x22 == 0) goto B32;
        if (ArmCondition.LT) goto B45;
        goto B8;

    B51:
        // cmp w25, w8
        if (ArmCondition.GE) goto B45;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B47;
        if (x0 == 0) goto B47;
        MasterDataManager.GetMasterVirtualLive(/* … */);
        if (x0 == 0) goto B47;
        if (x19 == 0) goto B47;
        // cmp w8, #1
        if (ArmCondition.LT) goto B51;
        goto B15;

    B53:
        // cmp w24, w8
        if (ArmCondition.GE) goto B51;

    B15:
        if (x23 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B53;
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        goto B21;

    B20:

    B21:
        UnresolvedCall();
        UIPartsCharacterIconConfigurationFactory.CreateVirtualLiveCharacterIcon(/* … */);
        if (x20 == 0) goto B47;
        UnresolvedCall();
        goto B53;

    B23:
        // cmp w8, #1
        if (ArmCondition.LT) goto B45;

    B56:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B47;
        if (x0 == 0) goto B47;
        MasterDataManager.GetMasterVirtualLive(/* … */);
        if (x0 == 0) goto B47;
        if (x8 == 0) goto B47;
        // cmp w9, #1
        if (ArmCondition.GE) goto B48;
        // cmp w19, w8
        if (ArmCondition.LT) goto B56;
        goto B45;

    B32:
        if (ArmCondition.LT) goto B45;
        goto B35;

    B34:
        // cmp w19, w8
        if (ArmCondition.GE) goto B45;

    B35:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B47;
        if (x0 == 0) goto B47;
        MasterDataManager.GetMasterVirtualLive(/* … */);
        if (x0 == 0) goto B47;
        if (x24 == 0) goto B47;
        // cmp w8, #1
        if (ArmCondition.LT) goto B34;

    B41:
        if (x8 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        // cmp w25, w8
        if (ArmCondition.LT) goto B41;
        goto B34;

    B45:
        if (x20 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
    }

    private LiveArchiveShopListItemViewData CreateLiveArchiveShopListItemViewData(MasterPaidVirtualLiveShopItem item, ReadHistoryData readHistory)
    {
        // Generated implementations: 3, 284 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B45;
        if (x0 == 0) goto B45;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B45;
        if (w8 == 0) goto B48;
        if (x1 != 0) goto B50;
        goto B9;

    B48:
        UnresolvedCall();
        if (x1 != 0) goto B50;

    B9:
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B50:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        if (x1 != 0) goto B55;
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B55:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B45;
        if (x8 == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B46;
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        MasterDataManager.GetMasterVirtualLive(/* … */);
        _ = MasterPaidVirtualLiveShopItem.PurchaseType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B46;
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        UserDataManager.HasUserPaidVirtualLive(/* … */);
        goto B37;

    B28:
        goto B44;

    B29:
        if (w8 == 0) goto B57;
        if (x1 != 0) goto B59;
        goto B33;

    B57:
        UnresolvedCall();
        if (x1 != 0) goto B59;

    B33:
        if (w9 != 0) goto B58;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B59:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);

    B37:
        UnresolvedCall();
        CallConstructor<LiveArchiveShopListItemViewData>(/* … */);
        if (x24 == 0) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B45;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        goto B43;

    B41:
        if (x0 == 0) goto B45;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);

    B43:

    B44:
        return Result();

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
    }

    private void CreateViewData()
    {
        // Generated implementations: 2, 40 bytes total.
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
        if (x20 == 0) goto B6;
        UnresolvedCall();
        ReadHistoryData.LoadFromStorage(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterPaidVirtualLiveShopItems(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B6;
        _ = AreaShopUnitSelector.CurrentSelectedIndex;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        PaidVirtualLiveUtility.GetFilteredPaidVirtualLiveShopItems(/* … */);
        PaidVirtualLiveUtility.GetPaidVirtualLiveShopItemsWithRemovedGroupChild(/* … */);
        ScreenLayerLiveArchiveShop.GetSortedPaidVirtualLiveShopItems(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x1 != 0) goto B23;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private APIErrorHandleActionAssign ErrorHandledShopAPI()
    {
        // Generated implementations: 1, 144 bytes total.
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
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B6;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    private void ExecuteUserPaidVirtualLiveShopAPI(LiveArchiveShopListItemViewData data, int paidVirtualLiveShopCostId)
    {
        // Generated implementations: 2, 108 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<POSTUserPaidVirtualLiveShopAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B7;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        TailCall(CP.API.APIUtility.SetErrorHandlingMessageChangeHandler);

    B7:
        UnresolvedCall();
    }

    private List<MasterPaidVirtualLiveShopItem> GetSortedPaidVirtualLiveShopItems(List<MasterPaidVirtualLiveShopItem> masterList)
    {
        // Generated implementations: 6, 1576 bytes total.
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

    B2:
        if (x8 == 0) goto B34;
        // cmp w9, #1
        if (ArmCondition.NE) goto B7;
        if (w8 == 0) goto B10;
        if (x20 != 0) goto B14;
        goto B11;

    B7:
        if (w8 == 0) goto B17;
        if (x20 != 0) goto B21;
        goto B18;

    B10:
        UnresolvedCall();
        if (x20 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B24;
        if (x20 != 0) goto B28;
        goto B25;

    B17:
        UnresolvedCall();
        if (x20 != 0) goto B21;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B29;
        if (x20 != 0) goto B33;
        goto B30;

    B24:
        UnresolvedCall();
        if (x20 != 0) goto B28;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B29:
        UnresolvedCall();
        if (x20 != 0) goto B33;

    B30:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B33:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B34:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B3:
        if (x8 == 0) goto B10;
        // cmp w12, w10
        if (ArmCondition.HS) goto B11;
        // cmp w12, w10
        if (ArmCondition.LO) goto B12;

    B6:
        // cmp x10, x9
        goto B13;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B9:
        UnresolvedCall();

    B10:
        goto B13;

    B11:
        // cmp x11, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B6;

    B12:

    B13:
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnClickCell(LiveArchiveShopListItemViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x21 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        TailCall(Sekai.ScreenLayerLiveArchiveShop.ShowPaidVirtualLiveShopItemSelectDialog);

    B14:
        TailCall(Sekai.ScreenLayerLiveArchiveShop.ShowPaidVirtualLiveBuyConfirmDialog);

    B9:
        UnresolvedCall();
    }

    private void OnClickGuideline(Action reOpen)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = PaidVirtualLiveUtility.PaidVirtualLiveUseGuideLinePath;
        if (x19 == 0) goto B10;
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 2, 8 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B23;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B14;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B10:
        if (x0 == 0) goto B23;
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.set_EnableScreenShot(/* … */);
        if (x0 == 0) goto B23;
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.set_EnablePaidJewelIcon(/* … */);
        if (x0 == 0) goto B23;
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.ChangeToShopHeader(/* … */);

    B14:
        ScreenLayer.OnInitComponent(/* … */);
        UnresolvedCall();
        CallConstructor<PaidVirtualLiveShopItemFilterData>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B23;
        AreaShopUnitSelector.Setup(/* … */);
        goto B19;

    B17:
        if (x0 == 0) goto B23;
        AreaShopUnitSelector.Setup(/* … */);

    B19:
        ScreenLayerLiveArchiveShop.SetupTabList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B23;
        AreaShopUnitSelector.set_OnSelectCell(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B23;
        UIPartsFilterButton.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B23;
        UIPartsSortOrder.Setup(/* … */);
        TailCall(Sekai.ScreenLayerLiveArchiveShop.SetupShopItemList);

    B23:
        UnresolvedCall();
    }

    private void OnSelectCellTabList(ScreenLayerLiveArchiveShop.TabCellData tabCellData)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        TailCall(Sekai.ScreenLayerLiveArchiveShop.SetupShopItemList);

    B5:
        UnresolvedCall();
    }

    private void OnTabSelectedIndexChanged()
    {
        TailCall(Sekai.ScreenLayerLiveArchiveShop.SetupShopItemList);
    }

    public override void OnWillExit()
    {
        // Generated implementations: 1, 132 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        ReadHistoryData.LoadFromStorage(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        if (x21 == 0) goto B14;
        if (x8 != 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterPaidVirtualLiveShopItems(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        ReadHistoryData.SaveToStorage(/* … */);
        if (w9 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B13;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B11:
        if (x0 == 0) goto B14;
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.ChangeToNormalHeader(/* … */);

    B13:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B14:
        UnresolvedCall();
    }

    private void SetupShopItemList()
    {
        // Generated implementations: 1, 268 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerLiveArchiveShop.CreateViewData(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        FixedSizeReuseScroller.Refresh(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.FixedSizeReuseScroller.UpdateAllItem);

    B12:
        UnresolvedCall();
    }

    private void SetupTabList()
    {
        // Generated implementations: 3, 324 bytes total.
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
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B35;
        if (w8 == 0) goto B33;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B35;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B33;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B35;
        // cmp w8, #2
        if (ArmCondition.LS) goto B33;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B35;
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B34;
        UnresolvedCall();
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x23 != 0) goto B28;
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B34;
        // cmp w9, w10
        if (ArmCondition.HS) goto B33;
        if (x8 == 0) goto B34;
        if (x20 == 0) goto B34;
        TailJumpIndirect(x4);

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ShowCompleteDialog(LiveArchiveShopListItemViewData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x20 == 0) goto B12;
        TailCall(Sekai.LiveArchiveShopResultSubWindowDialog.Setup);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private UniTask ShowGoToTitleDialog()
    {
        // Async MoveNext: 1628 bytes, 93 blocks, 37 conditional branches.
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.SuperVirtualLive.LobbyControllerBase.TitleExit x1
        // Async call: Sekai.SuperVirtualLive.MultiplayControllerBase.ExitRoom x1
        // Async call: System.Action..ctor x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 3, 1728 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ShowPaidVirtualLiveBuyConfirmDialog(LiveArchiveShopListItemViewData data)
    {
        // Generated implementations: 5, 908 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x1 != 0) goto B44;
        if (w9 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B44:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if ((w21 & (1UL << 0)) == 0) goto B16;
        if (x0 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
        goto B20;

    B16:
        if (x0 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        _ = ChargedCurrency.Total;

    B20:
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (w9 == 0) goto B40;
        if (x8 == 0) goto B39;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;
        ScreenManager.ShowMultiButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<PaidVirtualLiveBuyConfirmDialogSetting>(/* … */);
        if (x8 == 0) goto B39;
        ScreenLayerLiveArchiveShop.CreateCharacterIconConfigurations(/* … */);
        if (x23 == 0) goto B39;
        UnresolvedCall();
        if (x8 == 0) goto B39;
        UnresolvedCall();
        if (x8 == 0) goto B39;
        UnresolvedCall();
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (w9 == 0) goto B40;
        if (x0 == 0) goto B39;
        _ = MasterPaidVirtualLive.PaidVirtualLiveType;
        if (x22 == 0) goto B39;
        TailCall(Sekai.PaidVirtualLiveBuyConfirmDialog.Setup);

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
    }

    private void ShowPaidVirtualLiveShopItemFilterDialog()
    {
        // Generated implementations: 1, 128 bytes total.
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
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        _ = AreaShopUnitSelector.CurrentSelectedIndex;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B9;
        // cmp w22, #1
        TailCall(Sekai.PaidVirtualLiveShopItemFilterDialog.Setup);

    B9:
        UnresolvedCall();
    }

    private void ShowPaidVirtualLiveShopItemSelectDialog(LiveArchiveShopListItemViewData data)
    {
        // Generated implementations: 2, 644 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        PaidVirtualLiveShopItemSelectDialog.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private ScreenLayerLiveArchiveShop.TabCellData get_CurrentTabCellData()
    {
        if (x8 == 0) goto B3;
        // cmp w9, w10
        if (ArmCondition.HS) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

}
