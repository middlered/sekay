// Sekai.CacheMusicVocalAssetDeleter
namespace Sekai;

class CacheMusicVocalAssetDeleter
{
    public CacheMusicVocalAssetDeleter(MusicCacheSettingDataModel musicCacheSettingData, ClientConfigMusicCacheNumModel clientConfigMusicCacheNumModel, int assetBundleDeleteCountPerFrame = 10)
    {
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B2;
        _ = MusicCacheSettingDataModel.CachedMusicIds;
        UnresolvedCall();
        _ = MusicCacheSettingDataModel.CacheNumType;
        UnresolvedCall();
        CacheMusicVocalAssetDeleter.CreateAllMusicVocalAssetBundleNames(/* … */);
        UnresolvedCall();
        TailCall(Sekai.CacheMusicVocalAssetDeleter.UpdateCachedMusicVocalAssets);

    B2:
        UnresolvedCall();
    }

    private IReadOnlyDictionary<int, string> CreateAllMusicVocalAssetBundleNames()
    {
        // Generated implementations: 2, 148 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterMusicVocalAll(/* … */);
        if (x0 == 0) goto B19;
        if (w8 == 0) goto B9;
        if (x20 == 0) goto B10;

    B6:
        if (w8 == 0) goto B13;

    B21:
        if (x21 == 0) goto B14;

    B22:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;

    B23:
        return Result();

    B9:
        UnresolvedCall();
        if (x20 != 0) goto B6;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B22;

    B14:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B23;

    B19:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B20:
        UnresolvedCall();
    }

    private int[] CreateCacheTargetMusicVocalIds()
    {
        // Generated implementations: 2, 48 bytes total.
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
        // cmp w8, #3
        if (ArmCondition.HS) goto B10;
        if (x8 == 0) goto B42;
        if (x21 == 0) goto B42;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B29;

    B10:
        // cmp w20, #4
        if (ArmCondition.EQ) goto B13;
        if (w20 != 0) goto B20;
        TailCall(Unresolved);

    B13:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        if (x1 != 0) goto B45;
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B45:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B37;

    B20:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B38;
        if ((w8 & (1UL << 0)) == 0) goto B39;

    B22:
        if (w8 == 0) goto B40;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        CP.LogUtility.LogError(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B28:

    B29:
        CallIndirect(x8);
        if (w8 == 0) goto B49;
        if (x1 != 0) goto B51;
        goto B33;

    B49:
        UnresolvedCall();
        if (x1 != 0) goto B51;

    B33:
        if (w9 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B51:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);

    B37:
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B42:
        UnresolvedCall();
    }

    private MasterMusicVocal[] CreateCachedMusicVocals(IReadOnlyDictionary<int, MasterMusicVocal> assetBundleExistsMusicVocals)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B30;
        // cmp w8, #1
        if (x19 == 0) goto B27;
        if (ArmCondition.LT) goto B28;
        goto B32;

    B6:
        CP.LogUtility.LogError(/* … */);
        // cmp x24, x8
        if (ArmCondition.GE) goto B28;

    B32:
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B33;

    B12:
        if (x20 == 0) goto B30;
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.LT) goto B32;
        goto B28;

    B15:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B33:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B18:
        if (w8 == 0) goto B24;

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B20:
        if (w8 != 0) goto B6;
        goto B26;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B26:
        UnresolvedCall();
        goto B6;

    B27:
        if (ArmCondition.GE) goto B30;

    B28:
        if (x20 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B30:
        UnresolvedCall();
    }

    private MasterMusicVocal[] CreateDeleteTargetMusicVocals()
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

    B2:
        // cmp w8, #3
        if (ArmCondition.HS) goto B11;
        if (x8 == 0) goto B24;
        if (x21 == 0) goto B24;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 == 0) goto B24;

    B10:
        // cmp w0, w8
        System.Linq.Enumerable.Skip<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B11:
        // cmp w20, #4
        if (ArmCondition.EQ) goto B14;
        if (w20 != 0) goto B15;
        return Result();

    B14:
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B17:
        if (w8 == 0) goto B27;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        return Result();

    B23:
        CallIndirect(x8);
        if (x8 != 0) goto B10;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;
    }

    private MasterMusicVocal[] CreateSortedCachedMusicVocals(Dictionary<int, MasterMusicVocal> assetBundleExistsMusicVocals)
    {
        // Generated implementations: 3, 676 bytes total.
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
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B5;
        if (x21 != 0) goto B9;
        goto B6;

    B5:
        UnresolvedCall();
        if (x21 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x21 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);
    }

    public UniTask DeleteExtraMusicVocalAssetBundle(CancellationToken cancellationToken, Action<int> onProgressedAssetBundleDelete)
    {
        // Async MoveNext: 1276 bytes, 86 blocks, 35 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.AssetBundleManager.DeleteBundle x1
        // Async call: Sekai.AssetBundleManager.ExistsBundleFile x1
        // Async call: Sekai.AssetBundleNames.GetLiveMusicName x1
        // Generated implementations: 2, 1288 bytes total.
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

    private double GetTotalDeleteAssetBundleSize()
    {
        // Generated implementations: 1, 164 bytes total.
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
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Sum(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(System.Math.Round);
    }

    public void SetCacheNumType(MusicCacheNumType cacheNumType)
    {
        CacheMusicVocalAssetDeleter.CreateCacheTargetMusicVocalIds(/* … */);
        UnresolvedCall();
        CacheMusicVocalAssetDeleter.CreateDeleteTargetMusicVocals(/* … */);
        UnresolvedCall();
        CacheMusicVocalAssetDeleter.GetTotalDeleteAssetBundleSize(/* … */);
        return;
    }

    public void SetMusicCacheSetting(MusicCacheSettingDataModel musicCacheSettingData)
    {
        if (x1 == 0) goto B2;
        _ = MusicCacheSettingDataModel.CachedMusicIds;
        UnresolvedCall();
        _ = MusicCacheSettingDataModel.CacheNumType;
        TailCall(Sekai.CacheMusicVocalAssetDeleter.UpdateCachedMusicVocalAssets);

    B2:
        UnresolvedCall();
    }

    public void UpdateCachedMusicVocalAssets()
    {
        // Generated implementations: 3, 444 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterMusicVocalAll(/* … */);
        if (x0 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B9;
        if (x21 == 0) goto B10;

    B6:
        if (w8 == 0) goto B13;

    B7:
        if (x22 != 0) goto B17;
        goto B14;

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B6;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B13:
        UnresolvedCall();
        if (x22 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B19;

    B18:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B19:
        CacheMusicVocalAssetDeleter.CreateCachedMusicVocals(/* … */);
        UnresolvedCall();
        CacheMusicVocalAssetDeleter.CreateSortedCachedMusicVocals(/* … */);
        UnresolvedCall();
        CacheMusicVocalAssetDeleter.CreateCacheTargetMusicVocalIds(/* … */);
        UnresolvedCall();
        CacheMusicVocalAssetDeleter.CreateDeleteTargetMusicVocals(/* … */);
        UnresolvedCall();
        CacheMusicVocalAssetDeleter.GetTotalDeleteAssetBundleSize(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    private void UpdateDeleteTargetMusicVocals()
    {
        CacheMusicVocalAssetDeleter.CreateDeleteTargetMusicVocals(/* … */);
        UnresolvedCall();
        CacheMusicVocalAssetDeleter.GetTotalDeleteAssetBundleSize(/* … */);
        return;
    }

    public int[] get_CacheTargetMusicVocalIds()
    {
        return Result();
    }

    public MasterMusicVocal[] get_DeleteTargetMusicVocals()
    {
        return Result();
    }

    public double get_TotalDeleteAssetBundleSize()
    {
        return Result();
    }

    private void set_CacheTargetMusicVocalIds(int[] value)
    {
        TailCall(Unresolved);
    }

    private void set_DeleteTargetMusicVocals(MasterMusicVocal[] value)
    {
        TailCall(Unresolved);
    }

    private void set_TotalDeleteAssetBundleSize(double value)
    {
        return;
    }

}
