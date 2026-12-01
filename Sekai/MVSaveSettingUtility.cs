// Sekai.MVSaveSettingUtility
namespace Sekai;

class MVSaveSettingUtility
{
    public static void AddMVCache(BootDataBase bootData)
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
        if (ArmCondition.EQ) goto B15;

    B7:
        return;

    B8:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B17;
        if (x0 != 0) goto B11;
        ApplicationLocalSettings.SetupMVCacheSettingData(/* … */);

    B11:
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        MVCacheSettingData.AddCacheMVId(/* … */);
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B15:
        if (x0 == 0) goto B7;
        TailCall(Sekai.MVSaveSettingUtility.AddMVCache);

    B17:
        UnresolvedCall();
    }

    public static void AddMVCache(LobbyMonitorData monitorData)
    {
        if (x0 == 0) goto B7;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B8;
        if (x0 != 0) goto B4;
        ApplicationLocalSettings.SetupMVCacheSettingData(/* … */);

    B4:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        MVCacheSettingData.AddCacheMVId(/* … */);
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public static int ConvertMVCacheSettingTypeToCacheNum(MVCacheSettingType type)
    {
        // cmp w8, #3
        if (ArmCondition.HI) goto B2;
        return Result();

    B2:
        return Result();
    }

    public static string ConvertMVCacheSettingTypeToSettingText(MVCacheSettingType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w9, #3
        if (ArmCondition.HI) goto B5;
        if (w8 != 0) goto B6;
        goto B7;

    B5:
        if (w8 == 0) goto B7;

    B6:
        TailCall(Sekai.WordingManager.Get);

    B7:
        UnresolvedCall();
        TailCall(Sekai.WordingManager.Get);
    }

    public static long GetAllCacheMVTotalSize(MVCacheSettingType cacheSettingTypeBy3DMV, MVCacheSettingType cacheSettingTypBy2DMV, MVCacheSettingType cacheSettingTypByOriginalMV)
    {
        MVSaveSettingUtility.GetLocalMVTotalSize(/* … */);
        MVSaveSettingUtility.GetLocalMVTotalSize(/* … */);
        MVSaveSettingUtility.GetLocalMVTotalSize(/* … */);
        return Result();
    }

    private static List<int> GetLocalCacheMVIdList(MusicCategory category, List<MasterMusicAll> masterMusicAllList)
    {
        // Generated implementations: 1, 100 bytes total.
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B107;
        if ((w9 & (1UL << 0)) != 0) goto B106;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B106:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B55;
        if (x0 == 0) goto B56;
        _ = MasterMusic.Categories;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B36;
        if (x28 == 0) goto B60;
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;
        goto B18;

    B17:
        // cmp w20, w8
        if (ArmCondition.GE) goto B4;

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B50;
        if (x0 == 0) goto B108;
        MasterDataManager.GetMasterMusicAssetVariant(/* … */);
        if (x21 == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        AssetBundleNames.Get2DModeSekaiMVAssetBundleName(/* … */);
        if (x22 == 0) goto B52;
        AssetBundleManager.ExistsClientBundleFile(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        System.Int32.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if (x0 == 0) goto B59;
        UnresolvedCall();
        goto B17;

    B28:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B53;
        System.Int32.ToString(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        AssetBundleNames.Get2DModeSekaiMVAssetBundleName(/* … */);
        if (x21 == 0) goto B54;
        AssetBundleManager.ExistsClientBundleFile(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if (x8 == 0) goto B57;
        if (x0 == 0) goto B58;
        UnresolvedCall();
        goto B17;

    B36:
        if (x8 == 0) goto B61;
        MVSaveSettingUtility.GetMVBundleNameList(/* … */);
        if (w8 == 0) goto B40;
        if (x22 != 0) goto B44;
        goto B41;

    B40:
        UnresolvedCall();
        if (x22 != 0) goto B44;

    B41:
        if (w9 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B44:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        if (x8 == 0) goto B63;
        if (x0 == 0) goto B62;
        UnresolvedCall();
        goto B4;

    B107:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B49:
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B50:
        UnresolvedCall();
        goto B64;

    B108:
        UnresolvedCall();
        goto B64;

    B52:
        UnresolvedCall();
        goto B64;

    B53:
        UnresolvedCall();
        goto B64;

    B54:
        UnresolvedCall();
        goto B64;

    B55:
        UnresolvedCall();
        goto B64;

    B56:
        UnresolvedCall();
        goto B64;

    B57:
        UnresolvedCall();
        goto B64;

    B58:
        UnresolvedCall();
        goto B64;

    B59:
        UnresolvedCall();
        goto B64;

    B60:
        UnresolvedCall();
        goto B64;

    B61:
        UnresolvedCall();
        goto B64;

    B62:
        UnresolvedCall();
        goto B64;

    B63:
        UnresolvedCall();

    B64:

    B65:
        UnresolvedCall();
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;

    B102:
        // cmp w1, #1
        if (ArmCondition.NE) goto B112;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B49;
        UnresolvedCall();

    B112:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static long GetLocalMVTotalSize(MusicCategory category, MVCacheSettingType type)
    {
        // Generated implementations: 3, 368 bytes total.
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
        // cmp w20, #4
        if (ArmCondition.EQ) goto B25;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B34;
        if (x0 != 0) goto B6;
        ApplicationLocalSettings.SetupMVCacheSettingData(/* … */);
        if (x0 == 0) goto B34;

    B6:
        MVCacheSettingData.GetCacheMVIdsByCategory(/* … */);
        if (x22 == 0) goto B34;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterMusicAllMap(/* … */);
        if (x0 == 0) goto B34;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B38;
        if (x1 != 0) goto B42;
        goto B39;

    B38:
        UnresolvedCall();
        if (x1 != 0) goto B42;

    B39:
        if (w10 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B42:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        MVSaveSettingUtility.GetLocalCacheMVIdList(/* … */);
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B34;
        // cmp w9, #3
        // cmp w23, #1
        if (ArmCondition.LT) goto B25;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B32;

    B20:
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        MVSaveSettingUtility.GetMVBundleNameList(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        // cmp w23, w22
        if (ArmCondition.NE) goto B20;
        if (w8 == 0) goto B44;
        if (x1 != 0) goto B46;
        goto B27;

    B25:
        goto B31;

    B44:
        UnresolvedCall();
        if (x1 != 0) goto B46;

    B27:
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B46:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);

    B31:
        return Result();

    B32:
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        MVSaveSettingUtility.GetMVBundleNameList(/* … */);

    B34:
        UnresolvedCall();
    }

    public static List<string> GetMVBundleNameList(MusicCategory category, int id)
    {
        // Generated implementations: 1, 116 bytes total.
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
        if (x21 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w20, #4
        if (ArmCondition.EQ) goto B23;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B20;
        if (w20 != 0) goto B14;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B17;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        goto B14;

    B20:
        System.Int32.ToString(/* … */);
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        AssetBundleNames.Get2DModeSekaiMVAssetBundleName(/* … */);
        if (x19 == 0) goto B17;

    B13:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B14:
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B23:
        System.Int32.ToString(/* … */);
        if (w9 == 0) goto B25;
        AssetBundleNames.Get2DModeOriginalMVAssetBundleName(/* … */);
        if (x19 != 0) goto B13;

    B17:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        AssetBundleNames.Get2DModeOriginalMVAssetBundleName(/* … */);
        if (x19 != 0) goto B13;
        goto B17;
    }

    public static IEnumerator UpdateMVCache(MusicCategory category, bool initialized = false)
    {
        // Generated implementations: 12, 3456 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

}
