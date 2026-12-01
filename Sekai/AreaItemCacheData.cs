// Sekai.AreaItemCacheData
namespace Sekai;

class AreaItemCacheData
{
    public AreaItemCacheData()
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterAreaItem(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetAreaItemName(/* … */);
        TailCall(Unresolved);

    B7:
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
        if (x8 != 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B14;
        // cmp w8, #3
        if (ArmCondition.NE) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        if (x19 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B9:
        if (w8 == 0) goto B15;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B13:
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
        // Generated implementations: 6, 704 bytes total.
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
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B18;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B19;

    B3:
        if (x8 == 0) goto B22;
        System.String.Format(/* … */);
        if (x22 == 0) goto B22;
        UnresolvedCall();
        CallIndirect(x8);
        UnresolvedCall();
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B22;
        if (x19 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B10:
        if (w8 == 0) goto B23;
        UnresolvedCall();
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B13:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B23;
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B19:
        return Result();

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B21:
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    public IEnumerator LoadResourceAsync(MonoBehaviour executor, Action onError)
    {
        // Generated implementations: 6, 1016 bytes total.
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

    public int get_AreaItemId()
    {
        return Result();
    }

    public GameObject get_ItemPrefab()
    {
        return Result();
    }

}
