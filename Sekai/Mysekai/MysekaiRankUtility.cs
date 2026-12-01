// Sekai.Mysekai.MysekaiRankUtility
namespace Sekai.Mysekai;

class MysekaiRankUtility
{
    public static Dictionary<int, MysekaiReleaseConditionType[]> CreateMysekaiRankReleaseDataList()
    {
        // Generated implementations: 1, 24 bytes total.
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
        if (x0 == 0) goto B11;
        _ = MasterDataManager.MasterMysekaiRanks;
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B11:
        UnresolvedCall();
        goto B24;
        goto B18;
        goto B18;
        goto B18;
        goto B18;
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B23:
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static UIPartsThumbnail CreateMysekaiRankReleaseThumbnail(MysekaiReleaseConditionType conditionType, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterMysekaiReleaseConditionIcon(/* … */);
        if (x0 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMysekaiPlayerStatusThumbnail(/* … */);
        TailCall(Sekai.Mysekai.MysekaiRankUtility.CreateMysekaiRankThumbnail);

    B7:
        UnresolvedCall();
    }

    public static UIPartsThumbnail CreateMysekaiRankThumbnail(string assetbundleName, string fileName, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B4;
        UIPartsItemThumbnail.Setup(/* … */);
        UIPartsItemThumbnail.set_Interactable(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static string GetMysekaiRankReleaseMessage(MysekaiReleaseConditionType conditionType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        // cmp w19, #1
        if (ArmCondition.LE) goto B24;
        // cmp w19, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w19, #3
        if (ArmCondition.EQ) goto B14;
        // cmp w19, #4
        if (ArmCondition.NE) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.WordingManager.Get);

    B24:
        if (w19 == 0) goto B17;
        // cmp w19, #1
        if (ArmCondition.NE) goto B7;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(Sekai.WordingManager.Get);

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(Sekai.WordingManager.Get);

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(Sekai.WordingManager.Get);

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        TailCall(Sekai.WordingManager.Get);

    B7:
        return Result();
    }

    public static string GetMysekaiRankReleaseWord(MysekaiReleaseConditionType conditionType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        // cmp w19, #1
        if (ArmCondition.LE) goto B21;
        // cmp w19, #2
        if (ArmCondition.EQ) goto B4;
        // cmp w19, #3
        if (ArmCondition.EQ) goto B6;
        // cmp w19, #4
        if (ArmCondition.NE) goto B14;
        if (w8 != 0) goto B5;
        goto B13;

    B21:
        if (w19 == 0) goto B8;
        // cmp w19, #1
        if (ArmCondition.NE) goto B14;
        if (w8 != 0) goto B5;
        goto B13;

    B4:
        if (w8 == 0) goto B13;

    B5:
        TailCall(Sekai.WordingManager.Get);

    B6:
        if (w8 != 0) goto B5;
        goto B13;

    B8:
        if (w8 != 0) goto B5;

    B13:
        UnresolvedCall();
        TailCall(Sekai.WordingManager.Get);

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private static MysekaiReleaseConditionType GetMysekaiReleaseConditionType(MasterMysekaiRankRelease masterMysekaiRankRelease)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B24;
        if (w8 != 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterMysekaiSiteLevel(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B14;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.GT) goto B25;
        if (w8 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.NE) goto B30;
        Mysekai.MysekaiRankUtility.IsReleaseSite(/* … */);
        // cmp w0, #0
        return Result();

    B24:
        return Result();

    B25:
        // cmp w8, #2
        if (ArmCondition.NE) goto B28;
        return Result();

    B27:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B19;

    B28:
        // cmp w8, #3
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B18;

    B30:
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MysekaiReleaseConditionType[] GetMysekaiReleaseConditionTypes(MasterMysekaiRank masterMysekaiRank)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterMysekaiRankReleases(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
        goto B19;

    B6:
        UnresolvedCall();
        goto B19;
        goto B13;
        goto B13;
        goto B13;
        goto B13;
        goto B13;
        goto B13;

    B13:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B18:
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MasterMysekaiSite GetSiteExpandUnlock(int beforeRank, int afterRank)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w22, w19
        if (ArmCondition.LE) goto B4;

    B3:
        return Result();

    B4:
        goto B6;

    B5:
        // cmp w19, w22
        if (ArmCondition.LT) goto B3;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterMysekaiRankReleases(/* … */);
        if (x0 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;
        goto B11;

    B10:
        // cmp w24, w8
        if (ArmCondition.GE) goto B5;

    B11:
        if (x21 == 0) goto B18;
        if (w8 != 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterMysekaiSiteLevel(/* … */);
        if (x0 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B10;
        return Result();

    B18:
        UnresolvedCall();
    }

    private static string GetSiteLayoutSizeFormat(int siteLevelId, MysekaiLayoutType layoutType)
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterMysekaiSiteLayout(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B26;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B28;

    B7:
        if (w8 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B28;

    B10:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B27;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        WordingManager.GetFormat(/* … */);
        return Result();

    B14:
        System.Int32.ToString(/* … */);
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B16:
        if (w8 == 0) goto B24;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MasterMysekaiRankRelease GetUnlockedMasterMysekaiRankRelease(int currentMysekaiRank, int siteId)
    {
        // Generated implementations: 4, 224 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterMysekaiRankReleases(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        if (w8 == 0) goto B19;
        if (x21 == 0) goto B20;

    B7:
        if (x20 == 0) goto B23;

    B25:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B27:
        return Result();

    B19:
        UnresolvedCall();
        if (x21 != 0) goto B7;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B25;

    B23:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x1 != 0) goto B32;
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public static bool IsReleaseSite(int mysekaiSiteLevelId)
    {
        // Generated implementations: 1, 24 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterMysekaiSiteLevel(/* … */);
        if (x0 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMysekaiSiteLevels(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x21 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B16:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B18:
        if (w8 == 0) goto B32;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogError(/* … */);
        goto B29;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        // cmp w20, w19

    B29:
        return Result();

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B34:
        UnresolvedCall();
    }

    public static UniTask OpenCurrentMysekaiSiteLevelReleaseDialogAsync(int siteId, int currentRank, CancellationToken ct)
    {
        // Async MoveNext: 1068 bytes, 57 blocks, 25 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiRankUtility.GetUnlockedMasterMysekaiRankRelease x1
        // Generated implementations: 2, 1080 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask OpenMysekaiFixturePutLimitReleaseDialogAsync(MasterMysekaiRankRelease rankRelease, CancellationToken ct)
    {
        // Async MoveNext: 1872 bytes, 114 blocks, 44 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiFixturePutLimitLevel x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiFixturePutLimitLevelFromMysekaiRankRelease x1
        // Async call: Sekai.Mysekai.MysekaiRankUtility.OpenMysekaiRankReleaseDialogAsync x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Int32.ToString x2
        // Async call: System.String.Format x2
        // Generated implementations: 2, 1884 bytes total.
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

    public static UniTask OpenMysekaiNewHarvestReleaseDialogAsync(int siteId, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1868 bytes, 88 blocks, 30 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSite x1
        // Async call: Sekai.Mysekai.MysekaiNewHarvestSiteOpenDialog.Setup x1
        // Async call: Sekai.Mysekai.MysekaiNewHarvestSiteOpenDialog.ViewData..ctor x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.WordingManager.GetFormat x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x2
        // Generated implementations: 4, 1900 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask OpenMysekaiRankDialogIfNeededAsync(int beforeTotalExp, int afterTotalExp, CancellationToken ct)
    {
        // Async MoveNext: 1824 bytes, 102 blocks, 43 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiRankModel..ctor x2
        // Generated implementations: 2, 1836 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask OpenMysekaiRankReleaseDialogAsync(MasterMysekaiRankRelease masterMysekaiRankRelease, CancellationToken ct)
    {
        // Async MoveNext: 1708 bytes, 96 blocks, 43 conditional branches.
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

    private static UniTask OpenMysekaiRankReleaseDialogAsync(MasterMysekaiSiteLevel masterMysekaiSiteLevel, MysekaiReleaseConditionType releaseConditionType, CancellationToken ct)
    {
        // Async MoveNext: 1072 bytes, 69 blocks, 27 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetPrevMasterMysekaiSiteLevel x1
        // Async call: Sekai.Mysekai.MysekaiRankUtility.GetSiteLayoutSizeFormat x2
        // Async call: Sekai.Mysekai.MysekaiRankUtility.OpenMysekaiRankReleaseDialogAsync x1
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask OpenMysekaiRankReleaseDialogAsync(int rank, CancellationToken ct)
    {
        // Async MoveNext: 1276 bytes, 76 blocks, 31 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiRankReleases x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask OpenMysekaiRankReleaseDialogAsync(MysekaiReleaseConditionType conditionType, string before, string after, CancellationToken ct)
    {
        // Async MoveNext: 1020 bytes, 61 blocks, 25 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiReleaseConditionIcon x1
        // Async call: Sekai.Mysekai.MysekaiRankUtility.GetMysekaiRankReleaseMessage x1
        // Async call: Sekai.Mysekai.MysekaiRankUtility.OpenMysekaiRankReleaseDialogAsync x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask OpenMysekaiRankReleaseDialogAsync(int beforeRank, int afterRank, CancellationToken ct)
    {
        // Async MoveNext: 1748 bytes, 98 blocks, 43 conditional branches.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask OpenMysekaiRankReleaseDialogAsync(string iconName, string description, string before, string after, CancellationToken ct)
    {
        // Async MoveNext: 1268 bytes, 56 blocks, 18 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetBundleNames.GetMysekaiPlayerStatusThumbnail x1
        // Async call: Sekai.Mysekai.MysekaiPlayerStatusUpdateDialog.Setup x1
        // Async call: Sekai.Mysekai.MysekaiPlayerStatusUpdateDialog.ViewData..ctor x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask OpenMysekaiRankUpDialogAsync(int beforeRank, int afterRank, CancellationToken ct)
    {
        // Async MoveNext: 1176 bytes, 52 blocks, 17 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.MysekaiRankUpDialog.Setup x1
        // Async call: Sekai.Mysekai.MysekaiRankUpDialog.RankUpData..ctor x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1208 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask OpenMysekaiSiteLevelReleaseDialogAsync(int mysekaiSiteLevelId, CancellationToken ct)
    {
        // Async MoveNext: 2056 bytes, 126 blocks, 50 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSite x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSiteLevel x1
        // Async call: Sekai.Mysekai.MysekaiRankUtility.IsReleaseSite x1
        // Async call: Sekai.Mysekai.MysekaiRankUtility.OpenMysekaiRankReleaseDialogAsync x3
        // Async call: System.String.Format x2
        // Generated implementations: 2, 2068 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    // Generated implementations without a unique parent method: 14.
}
