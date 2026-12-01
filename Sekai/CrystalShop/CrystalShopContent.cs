// Sekai.CrystalShop.CrystalShopContent
namespace Sekai.CrystalShop;

class CrystalShopContent
{
    static CrystalShopContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public CrystalShopContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Service.CrystalShopDataService>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Service.BillingDataService>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Service.UserDataService>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private UniTask Cache()
    {
        // Async MoveNext: 1024 bytes, 63 blocks, 26 conditional branches.
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x1
        // Generated implementations: 2, 1036 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void CheckReadHistory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B25;
        CrystalShop.ShopBaseView.LoadReadHistory(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        goto B4;

    B23:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
        goto B27;

    B26:
        UnresolvedCall();

    B27:

    B28:
        UnresolvedCall();
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B24;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private CrystalShopContent.TabCellData CreateTabCellData(MasterBillingShopTabParentsModel parentTab, List<CrystalShopContent.TabCellData> subTabDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B9;
        goto B7;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);

    B7:
        if (x19 == 0) goto B9;
        _ = MasterBillingShopTabParentsModel.Name;
        _ = MasterBillingShopTabParentsModel.Seq;
        UnresolvedCall();
        CallConstructor<CrystalShop.CrystalShopContent.TabCellData>(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    private List<CrystalShopContent.TabCellData> CreateTabCellDataFromParents(List<MasterBillingShopTabParentsModel> parentTabs, List<MasterBillingShopTabChildrenModel> childTabs)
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B4:
        if (w8 == 0) goto B26;

    B5:
        CP.LogUtility.LogError(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        CrystalShop.CrystalShopContent.GetSubTabDataForParent(/* … */);
        if (x0 == 0) goto B29;
        if (w8 == 0) goto B16;
        CrystalShop.CrystalShopContent.CreateTabCellData(/* … */);
        if (x19 == 0) goto B30;
        UnresolvedCall();
        goto B6;

    B16:
        if (x21 == 0) goto B31;
        _ = MasterBillingShopTabParentsModel.Id;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B26:
        UnresolvedCall();
        goto B5;

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B28:
        return Result();

    B29:
        UnresolvedCall();
        goto B32;

    B30:
        UnresolvedCall();
        goto B32;

    B31:
        UnresolvedCall();

    B32:

    B33:
        UnresolvedCall();
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private List<CrystalShopContent.TabCellData> CreateTabCellDataList()
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B124;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B124:
        CrystalShop.CrystalShopContent.GetFilteredChildTabs(/* … */);
        CrystalShop.CrystalShopContent.GetValidParentIds(/* … */);
        CrystalShop.CrystalShopContent.GetFilteredParentTabs(/* … */);
        CrystalShop.CrystalShopContent.CreateTabCellDataFromParents(/* … */);
        if (w8 == 0) goto B69;
        if (x20 == 0) goto B70;

    B126:
        if (x19 == 0) goto B76;

    B127:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        return Result();

    B69:
        UnresolvedCall();
        if (x20 != 0) goto B126;

    B70:
        if (w9 != 0) goto B128;
        UnresolvedCall();

    B128:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B127;

    B76:
        UnresolvedCall();
    }

    private UniTask Execute()
    {
        // Async MoveNext: 1052 bytes, 50 blocks, 18 conditional branches.
        // Async call: Sekai.Service.CrystalShopDataService.Load x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Generated implementations: 3, 1264 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ExecuteAppealReadAPI()
    {
        // Async MoveNext: 796 bytes, 33 blocks, 12 conditional branches.
        // Async call: Sekai.AppealUtility.FilterForReadAPI x1
        // Async call: Sekai.AppealUtility.GetAppealListByTargetType x1
        // Async call: Sekai.AppealUtility.GetUserAppealRequestAsync x1
        // Generated implementations: 2, 808 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ExecuteBillingShopItemExchangeAPI(ShopBaseItemData.Setting data)
    {
        // Async MoveNext: 2024 bytes, 116 blocks, 45 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.CrystalShop.CrystalShopContent.ForceLoad x1
        // Async call: Sekai.Purchase.PurchaseManager.ShowSuccessDialog x1
        // Async call: Sekai.PutUserBillingShopItemExchangeAPI..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 2232 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ExecuteCancelBillingAPI(ShopBaseItemData.Setting data)
    {
        // Async MoveNext: 780 bytes, 42 blocks, 16 conditional branches.
        // Async call: Sekai.Service.BillingDataService.CancelBilling x1
        // Generated implementations: 2, 792 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ForceLoad(Action<APICore<EmptyRequest, UserShopItemResponse>> onFinish)
    {
        // Async MoveNext: 988 bytes, 47 blocks, 17 conditional branches.
        // Async call: Sekai.Service.CrystalShopDataService.Load x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private string[] GetCancelBillingProductIds()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterBillingProductList(/* … */);
        if (x0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        _ = Purchase.PurchaseManager.NotPurchaseReceipts;
        if (x0 == 0) goto B9;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        System.Linq.Enumerable.Except<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B8;
        return Result();

    B8:
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    private List<MasterBillingShopTabChildrenModel> GetFilteredChildTabs()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetBillingShopTabChildren(/* … */);
        if (x0 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        // cmp w8, #8
        if (x20 == 0) goto B18;
        if (ArmCondition.EQ) goto B10;
        goto B15;

    B28:
        // cmp x25, x8
        if (ArmCondition.GE) goto B22;

    B10:
        UnresolvedCall();
        CallConstructor<MasterBillingShopTabChildrenModel>(/* … */);
        if (x22 == 0) goto B27;
        MasterBillingShopTabChildrenModel.IsPublished(/* … */);
        if (w0 == 0) goto B28;
        // cmp w8, #3
        if (ArmCondition.LO) goto B28;
        UnresolvedCall();
        goto B28;

    B29:
        // cmp x25, x8
        if (ArmCondition.GE) goto B22;

    B15:
        UnresolvedCall();
        CallConstructor<MasterBillingShopTabChildrenModel>(/* … */);
        if (x22 == 0) goto B27;
        MasterBillingShopTabChildrenModel.IsPublished(/* … */);
        if (w0 == 0) goto B29;
        UnresolvedCall();
        goto B29;

    B18:
        if (ArmCondition.EQ) goto B24;

    B30:
        UnresolvedCall();
        CallConstructor<MasterBillingShopTabChildrenModel>(/* … */);
        if (x23 == 0) goto B27;
        MasterBillingShopTabChildrenModel.IsPublished(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        // cmp x25, x8
        if (ArmCondition.LT) goto B30;

    B22:
        return Result();

    B32:
        // cmp x25, x8
        if (ArmCondition.GE) goto B22;

    B24:
        UnresolvedCall();
        CallConstructor<MasterBillingShopTabChildrenModel>(/* … */);
        if (x22 == 0) goto B27;
        MasterBillingShopTabChildrenModel.IsPublished(/* … */);
        if (w0 == 0) goto B32;
        // cmp w8, #2
        if (ArmCondition.LS) goto B32;

    B27:
        UnresolvedCall();
    }

    private List<MasterBillingShopTabParentsModel> GetFilteredParentTabs(HashSet<int> validParentIds)
    {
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        MasterDataManager.GetBillingShopTabParents(/* … */);
        if (x0 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        if (x19 == 0) goto B45;
        if (x20 == 0) goto B46;
        goto B9;

    B40:
        // cmp w25, w8
        if (ArmCondition.GE) goto B24;

    B9:
        if (x22 == 0) goto B35;
        if (x0 == 0) goto B15;
        if (w9 == 0) goto B44;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B40;
        goto B15;

    B44:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B40;

    B15:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        UnresolvedCall();
        CallConstructor<MasterBillingShopTabParentsModel>(/* … */);
        UnresolvedCall();
        goto B40;

    B45:

    B18:
        if (x8 == 0) goto B35;
        if (x19 == 0) goto B35;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        TimeUtility.IsPassedCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;
        // cmp w22, w8
        if (ArmCondition.LT) goto B18;

    B24:
        return Result();

    B46:
        goto B28;

    B26:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 != 0) goto B36;

    B47:
        // cmp w23, w8
        if (ArmCondition.GE) goto B24;

    B28:
        if (x22 == 0) goto B35;
        if (x0 == 0) goto B26;
        if (w9 == 0) goto B51;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 != 0) goto B26;
        goto B47;

    B51:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 != 0) goto B26;
        goto B47;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<MasterBillingShopTabParentsModel>(/* … */);
        UnresolvedCall();
    }

    private List<CrystalShopContent.TabCellData> GetSubTabDataForParent(MasterBillingShopTabParentsModel parentTab, List<MasterBillingShopTabChildrenModel> childTabs)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B18;

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B51:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B30;
        _ = MasterBillingShopTabChildrenModel.BillingShopTabParentId;
        _ = MasterBillingShopTabParentsModel.Id;
        // cmp w22, w0
        if (ArmCondition.NE) goto B5;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = MasterBillingShopTabChildrenModel.Name;
        _ = MasterBillingShopTabChildrenModel.Seq;
        UnresolvedCall();
        CallConstructor<CrystalShop.CrystalShopContent.TabCellData>(/* … */);
        if (x19 == 0) goto B22;
        UnresolvedCall();
        goto B5;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B24;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();
        goto B32;

    B22:
        UnresolvedCall();
        goto B32;

    B23:
        UnresolvedCall();

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B31;

    B30:
        UnresolvedCall();
        goto B32;

    B31:
        _ = MasterBillingShopTabChildrenModel.BillingShopTabParentId;
        UnresolvedCall();

    B32:
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;

    B53:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private HashSet<int> GetValidParentIds(List<MasterBillingShopTabChildrenModel> childTabs)
    {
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
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B13;

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;
        _ = MasterBillingShopTabChildrenModel.BillingShopTabParentId;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B17;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B24;

    B23:
        UnresolvedCall();
        goto B25;

    B24:
        _ = MasterBillingShopTabChildrenModel.BillingShopTabParentId;
        UnresolvedCall();

    B25:
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void HideNetworkIndicatorScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.ReleaseNetworkIndicatorScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenManager.EnableTapScreen);

    B8:
        UnresolvedCall();
    }

    public UniTask Initialize(CrystalShopContent.PageType page)
    {
        // Async MoveNext: 2376 bytes, 135 blocks, 52 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener x3
        // Async call: Sekai.MasterDataManager.GetMasterBillingShopItemsByType x1
        // Async call: Sekai.MissionUtility.LiveMissionInSession x1
        // Async call: Sekai.Purchase.PurchaseManager.Initialize x1
        // Async call: Sekai.Purchase.PurchaseManager.get_IsInitialized x2
        // Async call: Sekai.TimeUtility.GetCurrentTimestamp x1
        // Async call: System.Action..ctor x3
        // Async call: System.Exception..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 4, 2640 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void InitializeHeader()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B11:
        return;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        TailCall(Sekai.ScreenLayerHeader.UpdateExtensionHeader);

    B17:
        UnresolvedCall();
    }

    private void InitializeReadHistory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B5;
        CrystalShop.ValueShopView.CreateData(/* … */);
        if (x0 == 0) goto B5;
        CrystalShop.LiveMissionPathView.CreateData(/* … */);
        if (x0 == 0) goto B5;
        CrystalShop.MysekaiMissionPassView.CreateData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        // cmp w8, #8
        if (ArmCondition.EQ) goto B15;
        if (x0 == 0) goto B5;
        CrystalShop.ArchivePremiumPassClothShopView.CreateData(/* … */);

    B15:
        if (x0 == 0) goto B5;
        CrystalShop.MysekaiFixtureShopView.CreateData(/* … */);
        CrystalShop.CrystalShopContent.CheckReadHistory(/* … */);
        TailCall(Sekai.CrystalShop.CrystalShopContent.UpdateTabReadHistory);

    B5:
        UnresolvedCall();
    }

    private void InitializeTab()
    {
        // Generated implementations: 4, 672 bytes total.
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
        CrystalShop.CrystalShopContent.CreateTabCellDataList(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B10;
        if (w8 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 != 0) goto B34;
        if (x21 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B8;
        CrystalShop.CrystalShopContent.TabCellData.GetSubTab(/* … */);
        if (x0 != 0) goto B34;

    B8:
        if (x0 == 0) goto B33;
        goto B25;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x22 != 0) goto B18;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B18:
        if (x19 == 0) goto B38;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B24:

    B25:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        goto B34;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B27:
        if (w8 == 0) goto B22;

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        TailCall(CP.LogUtility.LogError);

    B33:

    B34:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 == 0) goto B38;
        UI.UIPartsLeftTabListController.Initialize(/* … */);
        return;

    B38:
        UnresolvedCall();
    }

    private void InitializeViews()
    {
        // Generated implementations: 1, 176 bytes total.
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

    B2:
        if (x0 == 0) goto B82;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (w8 == 0) goto B118;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B119;

    B116:
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B8;
        goto B82;

    B118:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B116;

    B119:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B82;

    B8:
        System.Array.GetEnumerator(/* … */);
        if (x0 == 0) goto B111;
        goto B13;

    B120:
        if (w8 == 0) goto B54;

    B11:
        CP.LogUtility.LogError(/* … */);

    B12:
        if (x20 == 0) goto B111;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B55;
        if (x20 == 0) goto B72;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (x0 == 0) goto B71;
        // cmp x8, x9
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        // cmp w8, #3
        if (ArmCondition.LE) goto B128;
        // cmp w8, #5
        if (ArmCondition.LE) goto B133;
        // cmp w8, #6
        if (ArmCondition.EQ) goto B39;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B43;
        // cmp w8, #8
        if (ArmCondition.NE) goto B45;
        if (x0 == 0) goto B73;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B12;

    B128:
        // cmp w8, #1
        if (ArmCondition.GT) goto B131;
        if (w8 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B45;
        if (x0 == 0) goto B74;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B12;

    B131:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B37;
        // cmp w8, #3
        if (ArmCondition.NE) goto B45;
        if (x0 == 0) goto B78;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B12;

    B133:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B108;
        // cmp w8, #5
        if (ArmCondition.NE) goto B45;
        if (x0 == 0) goto B75;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B12;

    B37:
        if (x0 == 0) goto B79;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B12;

    B39:
        if (x0 == 0) goto B76;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B12;

    B108:
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B12;

    B43:
        if (x0 == 0) goto B80;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B12;

    B45:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B48;
        if ((w8 & (1UL << 0)) == 0) goto B49;
        goto B50;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B50;

    B49:
        UnresolvedCall();

    B50:
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        if ((w8 & (1UL << 0)) != 0) goto B120;
        UnresolvedCall();
        goto B120;

    B54:
        UnresolvedCall();
        goto B11;

    B55:

    B56:
        UnresolvedCall();
        if (x0 == 0) goto B64;
        if (x9 == 0) goto B136;

    B59:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B62;
        if (ArmCondition.NE) goto B59;

    B136:
        UnresolvedCall();
        goto B137;

    B62:

    B137:
        CallIndirect(x9);

    B64:
        if (x20 != 0) goto B83;
        // cmp w22, #0xe
        if (ArmCondition.EQ) goto B67;
        if (w22 != 0) goto B69;

    B67:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B82;
        UnresolvedCall();

    B69:
        return;

    B111:
        UnresolvedCall();
        goto B81;

    B70:
        UnresolvedCall();
        goto B81;

    B71:
        UnresolvedCall();
        goto B81;

    B72:
        UnresolvedCall();
        goto B81;

    B73:
        UnresolvedCall();
        goto B81;

    B74:
        UnresolvedCall();
        goto B81;

    B75:
        UnresolvedCall();
        goto B81;

    B76:
        UnresolvedCall();
        goto B81;

    B77:
        UnresolvedCall();
        goto B81;

    B78:
        UnresolvedCall();
        goto B81;

    B79:
        UnresolvedCall();
        goto B81;

    B80:
        UnresolvedCall();

    B81:

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;

    B104:
        // cmp w1, #1
        if (ArmCondition.NE) goto B106;
        UnresolvedCall();
        UnresolvedCall();
        goto B56;

    B106:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool IsCostumeTab(BillingShopItemType itemType)
    {
        // cmp w8, #3
        return Result();
    }

    private bool IsProductUpdate(DateTime cacheTime)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 == 0) goto B6;

    B3:
        _ = System.DateTime.Year;
        _ = System.DateTime.Month;
        _ = System.DateTime.Year;
        _ = System.DateTime.Month;
        // cmp w19, w21
        // ccmp w20, w0, #0, le
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        goto B3;
    }

    private void OnAgeCheckCallBack(bool ret)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B8:
        UnresolvedCall();
    }

    public void OnClickFundSettlementActButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    public void OnClickPurchaseInformation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.PurchaseInformationDialog.Setup);

    B8:
        UnresolvedCall();
    }

    public void OnClickServiceButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    public void OnClickSpecifiedCommercialTransactionLawArticle12()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    public void OnClickSpecifiedCommercialTransactionLawButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    public void OnClickV1ColorfulPassUser()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    public void OnExited()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CrystalShop.ColorfulPassView.OnExited);

    B5:
        UnresolvedCall();
    }

    private UniTask OnFinishedCompletedReward()
    {
        // Async MoveNext: 940 bytes, 57 blocks, 24 conditional branches.
        // Async call: Sekai.CrystalShop.CrystalShopContent.ForceLoad x1
        // Generated implementations: 2, 952 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnInitializeCrystalShopHeader(HeaderExtensionBase extention)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        // cmp w11, w9
        if (ArmCondition.HS) goto B9;
        // cmp w11, w9
        if (ArmCondition.LO) goto B10;

    B5:
        // cmp x9, x8
        UnresolvedCall();
        if (x0 != 0) goto B8;
        goto B11;

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B8:
        TailCall(Sekai.CrystalShop.CrystalShopHeaderExtension.Setup);

    B9:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B5;

    B10:
        UnresolvedCall();
        if (x0 != 0) goto B8;

    B11:
        UnresolvedCall();
    }

    private void OnSelectCellTabList(CrystalShopContent.TabCellData data)
    {
        // Async MoveNext: 2012 bytes, 131 blocks, 55 conditional branches.
        // Async call: Sekai.CrystalShop.CrystalShopContent.CheckReadHistory x1
        // Async call: Sekai.CrystalShop.CrystalShopContent.Execute x2
        // Async call: Sekai.CrystalShop.CrystalShopContent.ForceLoad x1
        // Async call: Sekai.CrystalShop.CrystalShopContent.IsProductUpdate x1
        // Async call: Sekai.CrystalShop.CrystalShopContent.SaveReadHistory x1
        // Async call: Sekai.CrystalShop.CrystalShopContent.SelectedViews x1
        // Async call: Sekai.CrystalShop.CrystalShopContent.UpdateTabReadHistory x1
        // Generated implementations: 2, 2024 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnShopDataReady(APICore<EmptyRequest, UserShopItemResponse> apiCore)
    {
        // Generated implementations: 1, 200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp w8, #0x1d
        if (ArmCondition.NE) goto B6;
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    private UniTask OnShopItemBuyCallBack(ShopBaseItemData.Setting data)
    {
        // Async MoveNext: 7140 bytes, 480 blocks, 182 conditional branches.
        // Async call: CP.LogUtility.LogError x7
        // Async call: CP.LogUtility.LogException x5
        // Async call: CP.LogUtility.WriteLog x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x17
        // Async call: Sekai.CrystalShop.CrystalShopContent.ExecuteBillingShopItemExchangeAPI x1
        // Async call: Sekai.CrystalShop.CrystalShopContent.ExecuteCancelBillingAPI x1
        // Async call: Sekai.CrystalShop.CrystalShopContent.ForceLoad x1
        // Async call: Sekai.CrystalShop.CrystalShopContent.HideNetworkIndicatorScreen x11
        // Async call: Sekai.CrystalShop.CrystalShopContent.IsProductUpdate x1
        // Async call: Sekai.CrystalShop.CrystalShopContent.ShowNetworkIndicatorScreen x1
        // Async call: Sekai.CrystalShop.Data.ShopBaseItemData.Setting.get_IsLiveMissionPass x1
        // Async call: Sekai.CrystalShop.Data.ShopBaseItemData.Setting.ExtensionSetting.UpdateUserColorfulPass x1
        // Async call: Sekai.CrystalShop.Data.ShopBaseItemData.Setting.ExtensionSetting.UpdateUserMysekaiColorfulPass x1
        // Async call: Sekai.Purchase.PurchaseManager.BuyProduct x1
        // Async call: Sekai.Purchase.PurchaseManager.SetEnableColorfulPassExpiredCheck x1
        // Async call: Sekai.Purchase.PurchaseManager.SetEnableMysekaiColorfulPassExpiredCheck x1
        // Async call: Sekai.Purchase.PurchaseManager.ShowCancelDialog x1
        // Async call: Sekai.Purchase.PurchaseManager.ShowDeferredDialog x1
        // Async call: Sekai.Purchase.PurchaseManager.ShowErrorDialog x6
        // Async call: Sekai.Purchase.PurchaseManager.ShowProductUpdateDialog x2
        // Async call: Sekai.Purchase.PurchaseManager.ShowPurchaseLimitOverDialog x1
        // Async call: Sekai.Purchase.PurchaseManager.get_CanMakePayments x1
        // Async call: Sekai.Service.BillingDataService.BeforeBilling x1
        // Async call: Sekai.TimeUtility.GetCurrentTime x1
        // Async call: System.Action..ctor x3
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.DateTime.op_GreaterThan x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Concat x2
        // Async call: System.String.op_Equality x1
        // Generated implementations: 6, 7324 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask OnShopReReflectCallBack()
    {
        // Async MoveNext: 3404 bytes, 219 blocks, 87 conditional branches.
        // Async call: CP.LogUtility.LogError x3
        // Async call: CP.LogUtility.LogException x3
        // Async call: CP.LogUtility.WriteLog x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Sekai.CrystalShop.CrystalShopContent.ForceLoad x1
        // Async call: Sekai.Purchase.PurchaseManager.ReReflectProduct x1
        // Async call: Sekai.Purchase.PurchaseManager.ShowErrorDialog x3
        // Async call: Sekai.Purchase.PurchaseManager.ShowReReflectSuccessDialog x1
        // Async call: Sekai.ScreenLayerNetworkIndicator.HideCover x5
        // Async call: Sekai.ScreenLayerNetworkIndicator.ShowCover x1
        // Async call: Sekai.ScreenManager.ReleaseNetworkIndicatorScreen x5
        // Async call: Sekai.ScreenManager.ShowNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x6
        // Async call: System.String.Concat x1
        // Generated implementations: 2, 3416 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PreLoad()
    {
        // Async MoveNext: 1420 bytes, 93 blocks, 35 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x3
        // Generated implementations: 2, 1432 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PurchaseOnFinish(ShopBaseItemData.Setting data, APICore<EmptyRequest, UserShopItemResponse> apiCore)
    {
        // Generated implementations: 2, 852 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<CrystalShop.CrystalShopContent.<>c__DisplayClass72_0>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B5;
        TailCall(Sekai.Purchase.PurchaseManager.ShowSuccessDialog);

    B5:
        UnresolvedCall();
    }

    private UniTask ReflectRestoredReceipt()
    {
        // Async MoveNext: 2556 bytes, 147 blocks, 60 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Sekai.CrystalShop.CrystalShopContent.OnShopReReflectCallBack x1
        // Async call: Sekai.Purchase.PurchaseManager.GetReceiptPendingStatus x1
        // Async call: Sekai.Purchase.PurchaseManager.ShowPaymentPendingDialog x1
        // Async call: Sekai.Purchase.PurchaseManager.ShowReReflectDialog x1
        // Async call: System.Action..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 6, 2772 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SaveReadHistory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w26, w8
        if (ArmCondition.NE) goto B4;
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B25;
        CrystalShop.ShopBaseView.SaveReadHistory(/* … */);
        goto B4;

    B23:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        goto B37;
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B24;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SelectedViews(CrystalShopContent.PageType page)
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
        if (x0 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B41;
        if ((w8 & (1UL << 0)) == 0) goto B42;

    B6:
        if (w8 == 0) goto B43;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);

    B12:
        UnresolvedCall();
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B14:
        if (x0 == 0) goto B46;
        CallIndirect(x9);
        goto B18;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B17:

    B18:
        if (x21 == 0) goto B46;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B21:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B55:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B56:
        if ((w9 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B57:
        if ((w9 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B45;
        // cmp w26, w19
        CrystalShop.ShopBaseView.SetActive(/* … */);
        goto B21;

    B39:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B40:
        return;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B42:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B40;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask Setup()
    {
        // Async MoveNext: 7260 bytes, 485 blocks, 198 conditional branches.
        // Async call: CP.LogUtility.WriteLog x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x8
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.CrystalShop.CrystalShopContent.Cache x1
        // Async call: Sekai.CrystalShop.CrystalShopContent.ExecuteAppealReadAPI x1
        // Async call: Sekai.CrystalShop.CrystalShopContent.ForceLoad x2
        // Async call: Sekai.CrystalShop.CrystalShopContent.GetCancelBillingProductIds x1
        // Async call: Sekai.CrystalShop.CrystalShopContent.InitializeHeader x1
        // Async call: Sekai.CrystalShop.CrystalShopContent.InitializeReadHistory x1
        // Async call: Sekai.CrystalShop.CrystalShopContent.InitializeTab x1
        // Async call: Sekai.CrystalShop.CrystalShopContent.InitializeViews x1
        // Async call: Sekai.CrystalShop.CrystalShopContent.PreLoad x1
        // Async call: Sekai.CrystalShop.CrystalShopContent.ReflectRestoredReceipt x1
        // Async call: Sekai.CrystalShop.CrystalShopContent.SelectedViews x1
        // Async call: Sekai.CrystalShop.CrystalShopContent.SetupExternalLinkButton x1
        // Async call: Sekai.Purchase.PurchaseManager.PenaltyDialog x1
        // Async call: Sekai.Purchase.PurchaseManager.ShowDialog x1
        // Async call: Sekai.Purchase.PurchaseManager.SyncDefferedReceipt x1
        // Async call: Sekai.Purchase.PurchaseManager.get_IsRestoredReceiptExists x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.Service.BillingDataService.CancelBillingBulk x1
        // Async call: Sekai.UI.UIPartsLeftTabListController.SelectSub x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.String.Concat x1
        // Async call: System.String.Join x1
        // Generated implementations: 5, 7588 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupExternalLinkButton()
    {
        // Generated implementations: 1, 140 bytes total.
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
        _ = ClientConfig.Shop.CrystalShopExternalLinkURL;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        OfficialStoreLinkValidator.ShouldShowOfficialStoreLink(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B18;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (w8 == 0) goto B13;
        if (x20 != 0) goto B17;
        goto B14;

    B10:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        UnresolvedCall();
        if (x20 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B17:
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B18:
        UnresolvedCall();
    }

    private void ShowNetworkIndicatorScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.ShowNetworkIndicatorScreen(/* … */);
        if (x0 == 0) goto B9;
        ScreenLayerNetworkIndicator.HideCover(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenManager.DisableTapScreen);

    B9:
        UnresolvedCall();
    }

    private void UpdateTabReadHistory()
    {
        // Generated implementations: 4, 108 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B72;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (w8 != 0) goto B97;
        UnresolvedCall();

    B97:
        if (x1 != 0) goto B99;
        if (w9 != 0) goto B98;
        UnresolvedCall();

    B98:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B99:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (w8 != 0) goto B100;
        UnresolvedCall();

    B100:
        if (x1 != 0) goto B102;
        if (w9 != 0) goto B101;
        UnresolvedCall();

    B101:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B102:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B72;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B19;

    B17:
        if (w8 == 0) goto B39;

    B18:
        CP.LogUtility.LogError(/* … */);

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if ((w9 & (1UL << 0)) != 0) goto B103;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B103:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B68;
        if (x0 == 0) goto B69;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if (x8 == 0) goto B70;
        goto B19;

    B30:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        goto B17;

    B39:
        UnresolvedCall();
        goto B18;

    B40:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B41:
        if (w8 == 0) goto B44;
        if (x20 != 0) goto B48;
        goto B45;

    B44:
        UnresolvedCall();
        if (x20 != 0) goto B48;

    B45:
        if (w9 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B48:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B72;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B50:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B65;
        if ((w9 & (1UL << 0)) != 0) goto B104;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B55;
        goto B56;

    B104:
        if ((w9 & (1UL << 0)) != 0) goto B56;

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B67;
        CrystalShop.CrystalShopContent.TabCellData.GetAllSubTabs(/* … */);
        if (w8 == 0) goto B60;
        if (x21 != 0) goto B64;
        goto B61;

    B60:
        UnresolvedCall();
        if (x21 != 0) goto B64;

    B61:
        if (w9 != 0) goto B63;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B64:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        goto B50;

    B65:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B66:
        return;

    B67:
        UnresolvedCall();
        goto B71;

    B68:
        UnresolvedCall();
        goto B71;

    B69:
        UnresolvedCall();
        goto B71;

    B70:
        UnresolvedCall();

    B71:

    B72:
        UnresolvedCall();
        goto B92;
        goto B92;
        goto B107;
        goto B107;
        goto B107;
        goto B92;
        goto B107;
        goto B107;
        goto B107;
        goto B92;
        goto B92;
        goto B107;
        goto B92;
        goto B92;
        goto B107;

    B107:
        // cmp w1, #1
        if (ArmCondition.NE) goto B110;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B41;
        UnresolvedCall();

    B110:
        UnresolvedCall();
        goto B96;

    B92:
        // cmp w1, #1
        if (ArmCondition.NE) goto B89;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B66;
        UnresolvedCall();

    B89:
        UnresolvedCall();

    B96:
        UnresolvedCall();
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 10.
}
