// Sekai.AreaUtility
namespace Sekai;

class AreaUtility
{
    static AreaUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public static bool CanDisplayArea(int areaId, AreaTimeType areaTimeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterArea(/* … */);
        if (x0 == 0) goto B6;
        if (w8 == 0) goto B10;
        AreaUtility.IsValidPeriod(/* … */);
        if (w0 == 0) goto B6;

    B5:
        _ = MasterArea.DisplayTimelineType;
        // cmp w19, #0
        // ccmp w0, #1, #0, ne

    B6:
        return Result();

    B10:
        UnresolvedCall();
        AreaUtility.IsValidPeriod(/* … */);
        if (w0 != 0) goto B5;
        goto B6;

    B7:
        UnresolvedCall();
    }

    public static bool CanExistArea(int areaId, AreaTimeType areaTimeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterArea(/* … */);
        if (x0 == 0) goto B20;
        if (w8 == 0) goto B21;
        AreaUtility.IsValidPeriod(/* … */);
        if (w0 != 0) goto B5;

    B20:
        return Result();

    B21:
        UnresolvedCall();
        AreaUtility.IsValidPeriod(/* … */);
        if (w0 == 0) goto B20;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        UserDataManager.GetReleaseCondition(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        UserDataManager.GetReleaseCondition(/* … */);
        if (x8 != 0) goto B23;
        return Result();

    B23:
        if (w8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B13;
        goto B15;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B28:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;

    B13:
        MasterDataManager.GetMasterArea(/* … */);
        if (x0 == 0) goto B15;
        _ = MasterArea.DisplayTimelineType;
        // cmp w19, #0
        // ccmp w0, #1, #0, ne
        return Result();

    B15:
        UnresolvedCall();
    }

    public static void CaptureAreaEvolvedSnapshot(int areaId, int displayedAreaId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B25;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (w21 == 0) goto B12;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterArea(/* … */);
        if (x0 == 0) goto B23;
        if (w8 == 0) goto B17;
        if (w0 != 0) goto B18;
        goto B19;

    B17:
        UnresolvedCall();
        if (w0 == 0) goto B19;

    B18:
        ReleaseConditionUtility.IsClearOrReleasedByDate(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B19:
        if (w0 == 0) goto B24;
        ReleaseConditionUtility.IsClearOrReleasedByDate(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;

    B21:
        if (x20 == 0) goto B25;

    B22:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B23:
        return;

    B24:
        if (x20 != 0) goto B22;

    B25:
        UnresolvedCall();
    }

    public static bool CheckDisplayTimeLineType(int areaId, AreaTimeType areaTimeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterArea(/* … */);
        if (x0 == 0) goto B5;
        _ = MasterArea.DisplayTimelineType;
        // cmp w19, #0
        // ccmp w0, #1, #0, ne
        return Result();

    B5:
        UnresolvedCall();
    }

    public static ValueTuple<string, string> GetAreaBgmInfo(int areaId, MasterAreaPlaylist playlist)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (w8 == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B5:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B15;

    B7:
        goto B17;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B9:
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B10:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (w8 == 0) goto B14;
        AreaUtility.IsAreaEvolved(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;

    B13:
        goto B16;

    B14:
        UnresolvedCall();
        AreaUtility.IsAreaEvolved(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B15:

    B16:

    B17:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    public static string GetAreaName(MasterArea area)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 == 0) goto B8;
        AreaUtility.IsAreaEvolved(/* … */);
        if (w0 != 0) goto B9;
        goto B10;

    B6:

    B7:
        return Result();

    B8:
        UnresolvedCall();
        AreaUtility.IsAreaEvolved(/* … */);
        if (w0 == 0) goto B10;

    B9:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B7;

    B10:
        return Result();
    }

    public static string GetAssetBundleName(MasterArea area)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<MasterAreaModel>(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x20 == 0) goto B10;
        _ = MasterAreaModel.AdditionalAreaType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B5;
        _ = MasterAreaModel.IsLimitedArea;
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B5:
        if (x19 == 0) goto B10;
        System.String.Concat(/* … */);
        if (w9 == 0) goto B14;

    B12:
        TailCall(Sekai.AssetBundleNames.GetWorldMapContentName);

    B13:
        if (w9 != 0) goto B12;

    B14:
        UnresolvedCall();
        TailCall(Sekai.AssetBundleNames.GetWorldMapContentName);

    B10:
        UnresolvedCall();
    }

    private static List<MasterArea> GetAvailableAreaOf(string areaType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B35;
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

    B35:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B32;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterAreaMap(/* … */);
        if (x0 == 0) goto B32;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        goto B9;

    B8:
        // cmp w24, w8
        if (ArmCondition.GE) goto B24;

    B9:
        if (x21 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        // cmp x22, #1
        if (ArmCondition.LT) goto B22;
        // cmp x23, #1
        if (ArmCondition.LT) goto B16;
        if (w8 == 0) goto B19;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if (w0 != 0) goto B22;
        goto B8;

    B16:
        if (w8 == 0) goto B21;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 != 0) goto B22;
        goto B8;

    B19:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if (w0 != 0) goto B22;
        goto B8;

    B21:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B8;

    B22:
        if (x19 == 0) goto B32;
        UnresolvedCall();
        goto B8;

    B24:
        if (w8 == 0) goto B28;
        if (x20 == 0) goto B29;

    B26:
        if (x19 == 0) goto B32;

    B27:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        return Result();

    B28:
        UnresolvedCall();
        if (x20 != 0) goto B26;

    B29:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B27;

    B32:
        UnresolvedCall();
    }

    public static List<MasterArea> GetAvailableAreaOf(string areaType, AreaTimeType areaTimeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AreaUtility.GetAvailableAreaOf(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B8:
        UnresolvedCall();
    }

    public static AreaTimeType GetCurrentAreaTimeType()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public static List<MasterArea> GetGroupAreas(int areaId)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterArea(/* … */);
        if (x0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterAreas(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B7:
        UnresolvedCall();
    }

    public static bool IsAreaEvolved(MasterArea area)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B8;
        return Result();

    B8:
        if (w8 == 0) goto B11;
        if (w0 != 0) goto B12;
        goto B14;

    B11:
        UnresolvedCall();
        if (w0 == 0) goto B14;

    B12:
        ReleaseConditionUtility.IsClearOrReleasedByDate(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        return Result();

    B14:
        if (w0 == 0) goto B17;
        ReleaseConditionUtility.IsClearOrReleasedByDate(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        return Result();

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    public static bool IsAreaEvolved(int areaId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B19;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B8;
        return Result();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterArea(/* … */);
        if (x0 == 0) goto B18;
        if (w8 == 0) goto B13;
        if (w0 != 0) goto B14;
        goto B15;

    B13:
        UnresolvedCall();
        if (w0 == 0) goto B15;

    B14:
        ReleaseConditionUtility.IsClearOrReleasedByDate(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B15:
        if (w0 == 0) goto B18;
        ReleaseConditionUtility.IsClearOrReleasedByDate(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;

    B17:
        return Result();

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    private static bool IsAreaEvolvedNow(MasterArea area)
    {
        if (x0 == 0) goto B8;
        if (w0 == 0) goto B4;
        ReleaseConditionUtility.IsClearOrReleasedByDate(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        if (w0 == 0) goto B7;
        ReleaseConditionUtility.IsClearOrReleasedByDate(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool IsExistAvailableGroupArea(int areaGroupId, AreaTimeType areaTimeType)
    {
        // Generated implementations: 2, 180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterAreas(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #1
        return Result();

    B5:
        UnresolvedCall();
    }

    public static bool IsExistGroupArea(int areaGroupId)
    {
        // Generated implementations: 3, 164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B20;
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

    B20:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterAreas(/* … */);
        if (w8 == 0) goto B7;
        if (x21 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x21 != 0) goto B17;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #1
        return Result();

    B18:
        UnresolvedCall();
    }

    public static UniTask<bool> IsExistsUnreadHistory(int shopId, bool async)
    {
        // Async MoveNext: 3016 bytes, 215 blocks, 80 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x7
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x2
        // Async call: Sekai.MasterDataManager.GetMasterResourceBox x1
        // Async call: Sekai.MasterDataManager.GetMasterShop x1
        // Async call: Sekai.MasterDataManager.GetMasterShopItem x1
        // Async call: Sekai.MasterDataManager.GetMasterShopItems x1
        // Async call: Sekai.MasterDataManager.GetMasterStamp x1
        // Async call: Sekai.MasterResourceBox.IsExistDetails x1
        // Async call: Sekai.ReadHistoryData.LoadFromStorage x1
        // Async call: Sekai.TimeUtility.GetCurrentTimestamp x2
        // Async call: Sekai.TimeUtility.IsWithinTime x2
        // Async call: Sekai.UserDataManager.GetShop x1
        // Async call: Sekai.UserDataManager.GetStamp x1
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains x2
        // Async call: System.String.op_Equality x5
        // Generated implementations: 2, 3108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static bool IsLimitedArea(MasterAreaModel area)
    {
        if (x0 == 0) goto B4;
        _ = MasterAreaModel.AdditionalAreaType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B3;
        return Result();

    B3:
        TailCall(Sekai.MasterAreaModel.get_IsLimitedArea);

    B4:
        UnresolvedCall();
    }

    public static bool IsLimitedArea(int areaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterArea(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<MasterAreaModel>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x19 == 0) goto B9;
        _ = MasterAreaModel.AdditionalAreaType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B8;

    B7:
        return Result();

    B8:
        TailCall(Sekai.MasterAreaModel.get_IsLimitedArea);

    B9:
        UnresolvedCall();
    }

    public static bool IsMatchAreaTimeType(MasterActionSet masterActionSet, AreaTimeType areaTimeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B6;
        if (w20 != 0) goto B14;
        if (x19 == 0) goto B11;
        return Result();

    B6:
        if (x19 == 0) goto B11;
        // cmp w8, #0
        return Result();

    B14:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Debug.LogError(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    public static bool IsShopReleased(MasterShop shop)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B12;
        _ = MasterReleaseCondition.ReleaseConditionType;
        if (w0 == 0) goto B12;
        // cmp w0, #1
        if (ArmCondition.NE) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w8, w9
        return Result();

    B11:
        return Result();

    B12:
        return Result();

    B13:
        TailCall(Sekai.ReleaseConditionUtility.IsClearOrReleasedByDate);

    B14:
        UnresolvedCall();
    }

    public static bool IsValidPeriod(MasterArea masterArea)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        if (x20 == 0) goto B7;
        if (x19 == 0) goto B11;
        if (w8 == 0) goto B13;
        TailCall(Sekai.TimeUtility.IsWithinCurrentTime);

    B7:
        if (x19 == 0) goto B14;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TimeUtility.IsPassedCurrentTime(/* … */);
        return Result();

    B11:
        if (w8 == 0) goto B15;
        TailCall(Sekai.TimeUtility.IsPassedCurrentTime);

    B13:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.IsWithinCurrentTime);

    B14:
        return Result();

    B15:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.IsPassedCurrentTime);

    B16:
        UnresolvedCall();
    }

    public static bool IsValidPeriod(int areaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetMasterArea(/* … */);
        if (w9 == 0) goto B8;
        TailCall(Sekai.AreaUtility.IsValidPeriod);

    B8:
        UnresolvedCall();
        TailCall(Sekai.AreaUtility.IsValidPeriod);

    B4:
        UnresolvedCall();
    }

    public static void PruneAreaEvolvedSnapshot(int areaId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B30;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w8 == 0) goto B12;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B30;
        goto B28;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMasterArea(/* … */);
        if (x0 == 0) goto B29;
        if (w8 == 0) goto B20;
        if (w0 != 0) goto B21;
        goto B22;

    B20:
        UnresolvedCall();
        if (w0 == 0) goto B22;

    B21:
        ReleaseConditionUtility.IsClearOrReleasedByDate(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B22:
        if (w0 == 0) goto B25;
        ReleaseConditionUtility.IsClearOrReleasedByDate(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;

    B24:
        goto B26;

    B25:

    B26:
        if (x20 == 0) goto B30;

    B28:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B29:
        return;

    B30:
        UnresolvedCall();
    }

    private static bool ShouldUseEvolvedAreaBgm(int areaId, MasterAreaPlaylist playlist)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return Result();

    B6:
        if (w8 == 0) goto B8;
        TailCall(Sekai.AreaUtility.IsAreaEvolved);

    B8:
        UnresolvedCall();
        TailCall(Sekai.AreaUtility.IsAreaEvolved);

    B9:
        UnresolvedCall();
    }

    public static void TransitionMusicShop()
    {
        // Generated implementations: 3, 296 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B63;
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

    B63:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B65;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 == 0) goto B66;
        if (x21 != 0) goto B67;
        goto B10;

    B65:
        goto B68;

    B66:
        UnresolvedCall();
        if (x21 != 0) goto B67;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B67:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B68:
        if (x19 == 0) goto B28;
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        ScreenManager.ClearScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B30;
        ScreenManager.ChangeUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B31;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B32;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x21 == 0) goto B77;
        if (x0 == 0) goto B77;
        if (x8 == 0) goto B33;
        if (x9 == 0) goto B34;
        // cmp w8, w9
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Utility.ScreenUtility.RunWhenHomeActiveAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B75:
        return;

    B76:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Utility.ScreenUtility.RunWhenHomeActiveAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B75;

    B77:
        UnresolvedCall();
        goto B59;

    B27:
        UnresolvedCall();
        goto B59;

    B28:
        UnresolvedCall();
        goto B59;

    B29:
        UnresolvedCall();
        goto B59;

    B30:
        UnresolvedCall();
        goto B59;

    B31:
        UnresolvedCall();
        goto B59;

    B32:
        UnresolvedCall();
        goto B59;

    B33:
        UnresolvedCall();
        goto B59;

    B34:
        UnresolvedCall();
        goto B59;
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
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B83;
        UnresolvedCall();

    B83:
        CP.LogUtility.LogException(/* … */);
        return;

    B58:
        UnresolvedCall();
        UnresolvedCall();

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static int get_BootAreaId()
    {
        return Result();
    }

    // Generated implementations without a unique parent method: 3.
}
