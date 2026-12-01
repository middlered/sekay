// Sekai.PaidVirtualLiveUtility
namespace Sekai;

class PaidVirtualLiveUtility
{
    static PaidVirtualLiveUtility()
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        return Result();

    B11:
        UnresolvedCall();
    }

    public PaidVirtualLiveUtility()
    {
        TailCall(System.Object..ctor);
    }

    public static UnitType[] ConvertTabTypeToUnitTypes(ScreenLayerLiveArchiveShop.TabType tabType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();

    B27:
        // cmp w19, #3
        if (ArmCondition.GT) goto B34;
        // cmp w19, #1
        if (ArmCondition.GT) goto B40;
        if (w19 == 0) goto B4;
        // cmp w19, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (w8 == 0) goto B25;
        return Result();

    B34:
        // cmp w19, #5
        if (ArmCondition.GT) goto B45;
        // cmp w19, #4
        if (ArmCondition.EQ) goto B5;
        // cmp w19, #5
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (w8 == 0) goto B25;
        return Result();

    B40:
        // cmp w19, #2
        if (ArmCondition.EQ) goto B8;
        // cmp w19, #3
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (w8 == 0) goto B25;
        return Result();

    B45:
        // cmp w19, #6
        if (ArmCondition.EQ) goto B11;
        // cmp w19, #7
        if (ArmCondition.NE) goto B26;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        return Result();

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (w8 == 0) goto B25;
        return Result();

    B8:
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (w8 == 0) goto B25;
        return Result();

    B11:
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (w8 == 0) goto B25;
        return Result();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static APIErrorHandleActionAssign ErrorHandledPaidVirtualLiveError(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        if (x8 == 0) goto B13;
        // cmp w8, #0x1f7
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #0x199
        if (ArmCondition.NE) goto B12;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public static bool ExistsPaidLiveSuspendedCacheData(int streamingLiveArchiveId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        PaidLiveSuspendedCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B11;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        // cmn w9, #1
        if (ArmCondition.EQ) goto B10;
        // fcmp s0, #0.0

    B9:
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public static MasterPaidVirtualLive[] FilteredArchivePlayList(PaidVirtualLivePlayListFilterData data, PaidVirtualLiveType paidVirtualLiveType)
    {
        // Generated implementations: 7, 2056 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterPaidVirtualLiveShopItems(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B6;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
    }

    private static bool FinishedAllBeginnerSchedules(MasterVirtualLive virtualLive)
    {
        // Generated implementations: 1, 284 bytes total.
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
        if (x20 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B21;
        // cmp w8, #1
        if (x19 == 0) goto B12;
        if (ArmCondition.LT) goto B13;
        goto B9;

    B27:
        VirtualLiveUtility.GetBeginnerLiveSchedules(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        // cmp x23, x8
        if (ArmCondition.GE) goto B13;

    B9:
        if (w8 != 0) goto B27;
        UnresolvedCall();
        goto B27;

    B11:
        return Result();

    B12:
        if (ArmCondition.GE) goto B22;

    B13:
        if (w8 == 0) goto B16;
        if (x20 != 0) goto B20;
        goto B17;

    B16:
        UnresolvedCall();
        if (x20 != 0) goto B20;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        TailCall(ImprovedLinq.All<__Il2CppFullySharedGenericType>);

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        VirtualLiveUtility.GetBeginnerLiveSchedules(/* … */);
        UnresolvedCall();
    }

    public static int[] GetCharacterIds(MasterPaidVirtualLive paidVirtualLive)
    {
        // Generated implementations: 2, 208 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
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

    B15:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterVirtualLive(/* … */);
        if (x0 == 0) goto B13;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x1 != 0) goto B18;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B13:
        UnresolvedCall();
    }

    public static List<MasterPaidVirtualLiveShopItem> GetFilteredPaidVirtualLiveShopItems(List<MasterPaidVirtualLiveShopItem> masterList, PaidVirtualLiveType currentSelectPaidVirtualLiveType, ScreenLayerLiveArchiveShop.TabType tabType, PaidVirtualLiveShopItemFilterData paidVirtualLiveShopItemFilterData)
    {
        // Generated implementations: 7, 2532 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public static Nullable<int> GetPaidVirtualLiveChapterId(MasterPaidVirtualLive paidVirtualLive)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        _ = MasterPaidVirtualLive.PaidVirtualLiveType;
        if (w0 == 0) goto B5;

    B4:
        return Result();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterStreamingLiveArchiveByVirtualLiveIdAndPart(/* … */);
        if (x0 == 0) goto B9;
        PaidLiveSuspendedCacheData.GetData(/* … */);
        if (x0 == 0) goto B4;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public static List<MasterPaidVirtualLiveShopItem> GetPaidVirtualLiveShopItemsWithRemovedGroupChild(List<MasterPaidVirtualLiveShopItem> masterList)
    {
        // Generated implementations: 1, 168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    private static bool IsAddPaidVirtualLive(MasterVirtualLive virtualLive, PaidVirtualLiveShopItemFilterData data, MasterPaidVirtualLive master)
    {
        // Generated implementations: 2, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B39;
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

    B39:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B36;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B36;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMasterVirtualLiveSchedules(/* … */);
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x1 != 0) goto B43;
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B43:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        goto B19;

    B13:
        if (x23 == 0) goto B36;
        if (w8 == 0) goto B37;
        if (x8 == 0) goto B36;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = System.DateTime.Year;

    B19:
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        _ = PublishedFilteredData.IsAD;
        if (w0 == 0) goto B25;
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        // cmp w8, w23
        if (ArmCondition.NE) goto B34;

    B25:
        _ = MasterPaidVirtualLive.PaidVirtualLiveType;
        // cmp w0, #3
        if (ArmCondition.NE) goto B31;
        if (x26 == 0) goto B36;
        // cmp w8, #1
        if (ArmCondition.NE) goto B31;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        PaidVirtualLiveUtility.FinishedAllBeginnerSchedules(/* … */);
        if (w0 == 0) goto B35;

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        PaidVirtualLiveUtility.GetCharacterIds(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        goto B35;

    B34:

    B35:
        return Result();

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
    }

    private static bool IsJoinedPaidVirtualLive(PaidVirtualLiveShopItemFilterData data, List<MasterPaidVirtualLive> paidVirtualLives)
    {
        // Generated implementations: 3, 256 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B57;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B57;
        if (x21 == 0) goto B57;
        MasterDataManager.GetMasterVirtualLiveSchedules(/* … */);
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        if (x21 != 0) goto B11;
        if (w9 != 0) goto B68;
        UnresolvedCall();

    B68:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B57;
        _ = MasterPaidVirtualLive.PaidVirtualLiveType;
        if (w0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B57;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        UserDataManager.GetVirtualLiveReward(/* … */);
        if (x0 == 0) goto B73;
        if (w8 != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B57;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B54;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x0 == 0) goto B57;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B57;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B72;
        if ((w9 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B70:
        if ((w9 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        UserDataManager.GetVirtualLiveReward(/* … */);
        if (x0 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B25;

    B35:
        if (w8 == 0) goto B42;
        if (x22 != 0) goto B46;
        goto B43;

    B72:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B54;

    B73:
        if (w8 != 0) goto B18;
        goto B17;

    B42:
        UnresolvedCall();
        if (x22 != 0) goto B46;

    B43:
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B46:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B49;
        if (x22 != 0) goto B53;
        goto B50;

    B49:
        UnresolvedCall();
        if (x22 != 0) goto B53;

    B50:
        if (w9 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B53:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);

    B54:
        if (x19 == 0) goto B57;
        // cmp w8, #1
        if ((w9 & (1UL << 0)) == 0) goto B76;
        goto B77;

    B76:
        // cmp w8, #2

    B77:
        return Result();

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        goto B61;
        goto B61;
        goto B61;
        goto B61;

    B61:
        // cmp w1, #1
        if (ArmCondition.NE) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B54;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsSoldOutShopItem(MasterPaidVirtualLiveShopItem itemMaster)
    {
        // Generated implementations: 1, 156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B22;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterResourceBox(/* … */);
        _ = MasterPaidVirtualLiveShopItem.PurchaseType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (w9 == 0) goto B23;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterPaidVirtualLive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B22;
        if (x0 == 0) goto B22;
        TailCall(Sekai.UserDataManager.HasUserPaidVirtualLive);

    B13:
        if (x20 == 0) goto B22;
        if (w8 == 0) goto B25;
        if (x1 != 0) goto B27;
        goto B18;

    B25:
        UnresolvedCall();
        if (x1 != 0) goto B27;

    B18:
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B27:
        TailCall(ImprovedLinq.All<__Il2CppFullySharedGenericType>);

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    public static string get_PaidVirtualLiveUseGuideLinePath()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = EnvironmentConfig.SekaiWebDomain;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtility.GetCurrentTimestamp(/* … */);
        System.Int64.ToString(/* … */);
        System.String.Concat(/* … */);
        return Result();
    }

}
