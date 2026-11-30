// Sekai.AreaCacheData
namespace Sekai;

class AreaCacheData
{
    public AreaCacheData()
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B3:
        if (x8 == 0) goto B11;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        AssetManager.Dispose(/* … */);

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B10:
        UnresolvedCall();
        if (x8 != 0) goto B4;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void Init(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterArea(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B6;
        SpecialSeasonUtility.ExistsSpecialSeasonArea(/* … */);
        if (w0 != 0) goto B7;
        goto B17;

    B6:
        UnresolvedCall();
        SpecialSeasonUtility.ExistsSpecialSeasonArea(/* … */);
        if (w0 == 0) goto B17;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        SpecialSeasonUtility.GetSpecialSeasonArea(/* … */);
        if (x0 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        AssetBundleNames.GetAreaName(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        return;

    B17:
        TailCall(Sekai.AreaCacheData.SetupDefaultBundleName);

    B18:
        UnresolvedCall();
    }

    public void Init(string id)
    {
        return;
    }

    public bool LoadBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;

    B3:
        return Result();

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B7;
        // cmp w8, #3
        if (ArmCondition.NE) goto B3;

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B14;
        if (x19 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B10:
        if (w8 == 0) goto B15;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public IEnumerator LoadBundleAsync(MonoBehaviour executor, Action onError)
    {
        // Generated implementations: 6, 620 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool LoadResource()
    {
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w8 == 0) goto B19;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B20;

    B3:
        if (x0 == 0) goto B23;
        _ = AssetBundleLoader.AB;
        if (x0 == 0) goto B23;
        UnityEngine.AssetBundle.LoadAllAssets(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        CallIndirect(x8);
        UnresolvedCall();
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B22;

    B8:
        UnresolvedCall();
        if (x0 == 0) goto B23;
        if (x21 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B11:
        if (w8 == 0) goto B24;
        UnresolvedCall();
        if (x19 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B14:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B24;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B20:
        return Result();

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B22:
        return Result();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    public IEnumerator LoadResourceAsync(MonoBehaviour executor, Action onError)
    {
        // Generated implementations: 6, 1012 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupBundleName(string bundleName, string fileName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetAreaName(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void SetupDefaultBundleName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        AssetBundleNames.GetAreaName(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B8:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B10:
        if (w8 == 0) goto B19;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        System.String.Format(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B7;
        goto B6;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;
    }

    public GameObject get_AreaPrefab()
    {
        return Result();
    }

}
