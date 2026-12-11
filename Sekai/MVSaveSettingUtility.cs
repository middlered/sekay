// Sekai.MVSaveSettingUtility
namespace Sekai;

class MVSaveSettingUtility
{
    private static void AddCache(MVCacheSettingData mvCacheSettingDataConfig, MusicCategory category, int musicId, int musicVocalId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w22, #4
        if (ArmCondition.EQ) goto B11;
        // cmp w22, #1
        if (ArmCondition.EQ) goto B7;
        if (w22 != 0) goto B13;
        if (x20 == 0) goto B17;
        TailCall(Sekai.MVCacheSettingData.AddCache3DMVId);

    B7:
        if (w8 == 0) goto B19;
        MusicUtility.ResolveMv2dVariant(/* … */);
        if (x0 == 0) goto B15;

    B9:
        if (x20 != 0) goto B16;
        goto B17;

    B11:
        if (x20 == 0) goto B17;
        TailCall(Sekai.MVCacheSettingData.AddCacheOriginalMVId);

    B13:
        return;

    B19:
        UnresolvedCall();
        MusicUtility.ResolveMv2dVariant(/* … */);
        if (x0 != 0) goto B9;

    B15:
        if (x20 == 0) goto B17;

    B16:
        TailCall(Sekai.MVCacheSettingData.AddCache2DMVEntry);

    B17:
        UnresolvedCall();
    }

    private static void AddKeyIfNotExists(List<MVSaveSettingUtility.MVCacheKey> keyList, HashSet<MVSaveSettingUtility.MVCacheKey> keySet, MVSaveSettingUtility.MVCacheKey key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B7;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (w0 == 0) goto B6;
        if (x19 == 0) goto B7;
        UnresolvedCall();

    B6:
        return;

    B7:
        UnresolvedCall();
    }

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
        if (ArmCondition.EQ) goto B24;

    B5:
        // cmp w9, w11
        if (ArmCondition.LO) goto B7;
        // cmp x8, x10
        if (ArmCondition.NE) goto B7;
        if (x19 == 0) goto B7;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B17;
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B17;
        MVSaveSettingUtility.AddCache(/* … */);
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B24:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B17;
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B17;
        if (x9 == 0) goto B29;
        goto B11;

    B7:
        return;

    B29:

    B11:
        if (x8 == 0) goto B17;
        MVSaveSettingUtility.AddCache(/* … */);
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B17:
        UnresolvedCall();
    }

    public static void AddMVCache(LobbyMonitorData monitorData)
    {
        if (x0 == 0) goto B7;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B8;
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B8;
        MVSaveSettingUtility.AddCache(/* … */);
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private static void ApplyCacheKeyList(MVCacheSettingData mvCacheSettingDataConfig, MusicCategory category, List<MVSaveSettingUtility.MVCacheKey> keyList)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (x21 == 0) goto B23;
        UnresolvedCall();
        goto B4;

    B13:
        UnresolvedCall();
        CallConstructor<MVCacheEntry>(/* … */);
        if (x23 == 0) goto B21;
        if (x22 == 0) goto B22;
        UnresolvedCall();
        goto B4;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        if (x19 == 0) goto B25;
        MVCacheSettingData.SetCacheMVIds(/* … */);
        // cmp w20, #1
        if (ArmCondition.NE) goto B20;
        MVCacheSettingData.SetCache2DMVEntries(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
        goto B24;

    B22:
        UnresolvedCall();
        goto B24;

    B23:
        UnresolvedCall();

    B24:

    B25:
        UnresolvedCall();
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B17;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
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

    private static List<MVSaveSettingUtility.MVCacheKey> GetCacheKeyList(MVCacheSettingData mvCacheSettingDataConfig, MusicCategory category)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B27;
        MVCacheSettingData.GetCacheMVIdsByCategory(/* … */);
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        MVSaveSettingUtility.AddKeyIfNotExists(/* … */);
        goto B5;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        // cmp w22, #1
        if (ArmCondition.NE) goto B25;
        MVCacheSettingData.GetOrCreateCache2DMVEntries(/* … */);
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B26;
        MVSaveSettingUtility.AddKeyIfNotExists(/* … */);
        goto B16;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        return Result();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        goto B32;
        goto B32;
        goto B32;
        goto B36;
        goto B36;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B25;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        goto B40;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B13;
        UnresolvedCall();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static List<MVSaveSettingUtility.MVCacheKey> GetLocalCacheMVKeyList(MusicCategory category, List<MasterMusicAll> masterMusicAllList)
    {
        // Generated implementations: 2, 200 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B63;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B53;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B55;
        if (x0 == 0) goto B56;
        _ = MasterMusic.Categories;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        // cmp w20, #1
        if (ArmCondition.NE) goto B42;
        if (x19 == 0) goto B57;
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;
        goto B18;

    B17:
        // cmp w22, w8
        if (ArmCondition.GE) goto B46;

    B18:
        if (x8 == 0) goto B59;
        if (x9 == 0) goto B61;
        if (w8 != 0) goto B96;
        UnresolvedCall();

    B96:
        MusicUtility.ResolveMv2dVariant(/* … */);
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B25;
        goto B26;

    B25:

    B26:
        MVSaveSettingUtility.GetMVBundleNameList(/* … */);
        if (x0 == 0) goto B58;
        if (w8 == 0) goto B17;
        if (w8 == 0) goto B31;
        if (x27 != 0) goto B35;
        goto B32;

    B31:
        UnresolvedCall();
        if (x27 != 0) goto B35;

    B32:
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B35:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();

    B38:
        if (x28 == 0) goto B62;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (w0 == 0) goto B17;
        if (x8 == 0) goto B62;
        UnresolvedCall();
        goto B17;

    B42:
        if (x8 == 0) goto B64;
        MVSaveSettingUtility.GetMVBundleNameList(/* … */);
        if (w8 == 0) goto B47;
        if (x26 != 0) goto B51;
        goto B48;

    B46:
        goto B4;

    B47:
        UnresolvedCall();
        if (x26 != 0) goto B51;

    B48:
        if (w9 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B51:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        MVSaveSettingUtility.AddKeyIfNotExists(/* … */);
        goto B4;

    B53:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B54:
        return Result();

    B55:
        UnresolvedCall();
        goto B65;

    B56:
        UnresolvedCall();
        goto B65;

    B57:
        UnresolvedCall();
        goto B65;

    B58:
        UnresolvedCall();
        goto B65;

    B59:
        UnresolvedCall();
        goto B65;

    B60:
        UnresolvedCall();
        goto B65;

    B61:
        UnresolvedCall();
        goto B65;

    B62:
        UnresolvedCall();
        goto B65;

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();

    B65:
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;

    B92:
        // cmp w1, #1
        if (ArmCondition.NE) goto B95;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B54;
        UnresolvedCall();

    B95:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static long GetLocalMVTotalSize(MusicCategory category, MVCacheSettingType type)
    {
        // Generated implementations: 2, 232 bytes total.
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

    B49:
        // cmp w20, #4
        if (ArmCondition.NE) goto B3;

    B25:
        goto B31;

    B3:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B34;
        if (x8 != 0) goto B52;
        ApplicationLocalSettings.SetupMVCacheSettingData(/* … */);

    B52:
        MVSaveSettingUtility.GetCacheKeyList(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterMusicAllMap(/* … */);
        if (x0 == 0) goto B34;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 == 0) goto B55;
        if (x23 != 0) goto B59;
        goto B56;

    B55:
        UnresolvedCall();
        if (x23 != 0) goto B59;

    B56:
        if (w9 != 0) goto B58;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B59:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        MVSaveSettingUtility.GetLocalCacheMVKeyList(/* … */);
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B61:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B68;
        if ((w9 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B66;
        goto B67;

    B65:
        if ((w9 & (1UL << 0)) != 0) goto B67;

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
        UnresolvedCall();
        MVSaveSettingUtility.AddKeyIfNotExists(/* … */);
        goto B61;

    B68:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B69:
        if (x21 == 0) goto B34;
        // cmp w9, #3
        if (ArmCondition.HI) goto B73;
        // cmp w23, #0
        if (ArmCondition.GT) goto B18;
        goto B25;

    B73:
        // cmp w23, #0
        if (ArmCondition.LE) goto B25;

    B18:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B79;

    B74:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        MVSaveSettingUtility.GetMVBundleNameList(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        // cmp w23, w22
        if (ArmCondition.NE) goto B74;
        if (w8 == 0) goto B76;
        if (x19 != 0) goto B78;
        goto B27;

    B76:
        UnresolvedCall();
        if (x19 != 0) goto B78;

    B27:
        if (w9 != 0) goto B77;
        UnresolvedCall();

    B77:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B78:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);

    B31:
        return Result();

    B34:
        UnresolvedCall();

    B79:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        MVSaveSettingUtility.GetMVBundleNameList(/* … */);
        UnresolvedCall();
        goto B81;
        goto B81;

    B81:
        // cmp w1, #1
        if (ArmCondition.NE) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B69;
        UnresolvedCall();

    B84:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static List<string> GetMVBundleNameList(MusicCategory category, MVSaveSettingUtility.MVCacheKey key)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w21, #4
        if (ArmCondition.EQ) goto B17;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B10;
        if (w21 != 0) goto B21;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B16;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        goto B21;

    B10:
        if (w8 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x21 == 0) goto B16;
        MasterDataManager.GetMasterMusicAssetVariant(/* … */);
        if (x0 == 0) goto B21;
        _ = MasterMusicAssetVariant.MusicAssetType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B21;
        if (w8 == 0) goto B23;

    B15:
        AssetBundleNames.Get2DModeSekaiMVAssetBundleName(/* … */);
        if (x19 != 0) goto B20;

    B16:
        UnresolvedCall();

    B17:
        System.Int32.ToString(/* … */);
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        AssetBundleNames.Get2DModeOriginalMVAssetBundleName(/* … */);
        if (x19 == 0) goto B16;

    B20:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B21:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B22:
        if (w8 != 0) goto B15;

    B23:
        UnresolvedCall();
        AssetBundleNames.Get2DModeSekaiMVAssetBundleName(/* … */);
        if (x19 != 0) goto B20;
        goto B16;
    }

    public static List<string> GetMVBundleNameList(MusicCategory category, int id)
    {
        TailCall(Sekai.MVSaveSettingUtility.GetMVBundleNameList);
    }

    public static IEnumerator UpdateMVCache(MusicCategory category, bool initialized = false)
    {
        // Generated implementations: 9, 6228 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    // Generated implementations without a unique parent method: 1.
}
