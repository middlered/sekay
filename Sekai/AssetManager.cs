// Sekai.AssetManager
namespace Sekai;

class AssetManager
{
    public AssetManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(CP.SingletonMonoBehaviour<object>..ctor);
    }

    public void AbortAll()
    {
        AssetManager.AbortDownloadAll(/* … */);
        TailCall(Sekai.AssetManager.AbortLoadAll);
    }

    public void AbortDownload(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B17;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
        goto B20;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void AbortDownloadAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        TailCall(System.Array.Clear);

    B7:

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void AbortDownloadIncludingCurrent(AssetManager.BundleElement element)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        // cmp x8, x20
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        if (x22 == 0) goto B8;
        TailCall(Sekai.AssetBundleManager.AbortDownloadingRequest);

    B8:
        UnresolvedCall();
    }

    public void AbortLoadAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B67;
        if (w9 == 0) goto B68;
        if (x9 == 0) goto B67;
        if (x1 == 0) goto B10;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        if (x8 == 0) goto B67;
        if (w9 == 0) goto B68;
        if (x0 == 0) goto B67;
        UnresolvedCall();
        if (x8 == 0) goto B67;

    B10:
        if (w9 == 0) goto B68;
        if (x8 == 0) goto B67;
        if (x21 == 0) goto B67;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        UnresolvedCall();
        if (w0 == 0) goto B17;
        // cmp w2, #1
        if (ArmCondition.LT) goto B18;
        System.Array.Clear(/* … */);
        goto B18;

    B17:

    B18:
        if (x8 == 0) goto B67;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B68;
        if (x9 == 0) goto B67;
        if (x1 == 0) goto B26;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        if (x8 == 0) goto B67;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B68;
        if (x0 == 0) goto B67;
        UnresolvedCall();
        if (x8 == 0) goto B67;

    B26:
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B68;
        if (x8 == 0) goto B67;
        if (x21 == 0) goto B67;
        // cmp w8, #1
        if (ArmCondition.LT) goto B34;
        UnresolvedCall();
        if ((w0 & (1UL << 0)) == 0) goto B33;
        // cmp w2, #1
        if (ArmCondition.LT) goto B34;
        System.Array.Clear(/* … */);
        goto B34;

    B33:

    B34:
        if (x8 == 0) goto B67;
        // cmp w9, #3
        if (ArmCondition.LO) goto B68;
        if (x9 == 0) goto B67;
        if (x1 == 0) goto B42;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        if (x8 == 0) goto B67;
        // cmp w9, #3
        if (ArmCondition.LO) goto B68;
        if (x0 == 0) goto B67;
        UnresolvedCall();
        if (x8 == 0) goto B67;

    B42:
        // cmp w9, #3
        if (ArmCondition.LO) goto B68;
        if (x8 == 0) goto B67;
        if (x21 == 0) goto B67;
        // cmp w8, #1
        if (ArmCondition.LT) goto B50;
        UnresolvedCall();
        if ((w0 & (1UL << 0)) == 0) goto B49;
        // cmp w2, #1
        if (ArmCondition.LT) goto B50;
        System.Array.Clear(/* … */);
        goto B50;

    B49:

    B50:
        if (x8 == 0) goto B67;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B68;
        if (x9 == 0) goto B67;
        if (x1 == 0) goto B58;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        if (x8 == 0) goto B67;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B68;
        if (x0 == 0) goto B67;
        UnresolvedCall();
        if (x8 == 0) goto B67;

    B58:
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B68;
        if (x8 == 0) goto B67;
        if (x19 == 0) goto B67;
        // cmp w8, #1
        if (ArmCondition.LT) goto B66;
        UnresolvedCall();
        if ((w0 & (1UL << 0)) == 0) goto B65;
        // cmp w2, #1
        if (ArmCondition.LT) goto B66;
        TailCall(System.Array.Clear);

    B65:

    B66:
        return;

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();
    }

    public void AddCacheGameObject(string key, GameObject modelObject, bool duplicateModel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w22 != 0) goto B5;

    B2:
        if (x20 != 0) goto B8;
        goto B18;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w22 == 0) goto B2;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B18;

    B8:
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.transform;
        if (x22 == 0) goto B18;
        UnityEngine.Transform.set_parent(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w8 == 0) goto B16;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Object.Destroy(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B16:
        if (x0 == 0) goto B18;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add);

    B18:
        UnresolvedCall();
    }

    public void AddProtectedAssetBundle(string assetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add);

    B4:
        UnresolvedCall();
    }

    private void CallOnDownloadFinished()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B9;
        if (x9 == 0) goto B8;
        // cmp w11, w10
        if (ArmCondition.LO) goto B8;
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B10;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x1 == 0) goto B11;

    B8:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B9:
        UnresolvedCall();
        goto B22;

    B10:
        UnresolvedCall();
        goto B22;

    B11:
        UnresolvedCall();
        goto B22;
        goto B16;
        goto B16;
        goto B16;
        goto B16;

    B16:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        TailCall(CP.LogUtility.LogException);

    B21:
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CallOnLoadFinished(AssetManager.BundleElement element)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        if (x1 == 0) goto B9;
        if (x9 == 0) goto B26;
        // cmp w11, w10
        if (ArmCondition.LO) goto B26;
        // cmp x9, x8
        if (ArmCondition.NE) goto B26;
        if (x0 == 0) goto B10;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B26:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B9:
        UnresolvedCall();
        goto B20;

    B10:
        UnresolvedCall();
        goto B20;
        goto B14;
        goto B14;
        goto B14;

    B14:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TailCall(CP.LogUtility.LogException);

    B19:
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CheckCircularReferenceAssetBundleDependencies(string bundleName, string[] parents)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        AssetBundleManager.ExistsDependencies(/* … */);
        if (w0 == 0) goto B21;
        if (x22 == 0) goto B9;
        UnresolvedCall();
        System.Array.Copy(/* … */);
        if (x21 == 0) goto B23;
        // cmp w8, w9
        if (ArmCondition.HS) goto B24;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B12;
        goto B23;

    B9:
        UnresolvedCall();
        if (x0 == 0) goto B23;
        if (w8 == 0) goto B24;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;

    B12:
        AssetBundleManager.GetDependencies(/* … */);
        if (x0 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        goto B26;

    B15:
        AssetManager.CheckCircularReferenceAssetBundleDependencies(/* … */);
        // cmp x25, x8
        if (ArmCondition.GE) goto B21;

    B26:
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B18:
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B22;
        // cmp x28, x8
        if (ArmCondition.LT) goto B18;
        goto B15;

    B21:
        return;

    B22:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    public void ClearBundleElementCache(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void ClearBundleElementCache(string bundleName, string fileName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void ClearBundleElementCacheAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
    }

    private AssetBundleLoader CreateLoader(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<AssetBundleLoader>(/* … */);
        return Result();
    }

    public void DeleteCacheGameObject(string key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B7:
        if (x0 == 0) goto B14;

    B8:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.Destroy(/* … */);
        if (x0 != 0) goto B8;

    B14:
        UnresolvedCall();
    }

    public void DeleteCacheGameObjectAll()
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
        if (x0 == 0) goto B21;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B5:
        if (w8 == 0) goto B17;

    B6:
        UnityEngine.Object.Destroy(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        goto B5;

    B17:
        UnresolvedCall();
        goto B6;

    B18:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B21:
        UnresolvedCall();
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void DequeueDownloadElement()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void DequeueLoadElement(AssetManager.BundleElementLoadDevice device)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void Dispose(AssetLoader al, bool unloadLoadedAssets = true)
    {
        if (x1 == 0) goto B2;
        CallIndirect(x9);
        TailCall(Sekai.AssetManager.Dispose);

    B2:
        return;
    }

    public void Dispose(string assetName, bool unloadLoadedAssets = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x0 == 0) goto B21;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        AssetManager.SafeDecrementReferenceCountOf(/* … */);
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B21;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B21;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B10:
        if (x22 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        AssetBundleManager.ExistsDependencies(/* … */);
        if (w0 == 0) goto B19;
        AssetManager.CheckCircularReferenceAssetBundleDependencies(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        AssetBundleManager.GetDependencies(/* … */);
        if (x0 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;

    B18:
        AssetManager.DisposeImmediate(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B18;

    B19:
        AssetManager.ClearBundleElementCache(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    public void DisposeAll()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B27;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B13;

    B6:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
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
        UnresolvedCall();
        goto B6;

    B13:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B28;

    B14:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x20 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B49:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        AssetManager.DisposeImmediate(/* … */);
        goto B17;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        if (x0 == 0) goto B27;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B27:
        UnresolvedCall();

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B43;
        goto B43;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        goto B47;

    B43:
        // cmp w1, #1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B25;
        UnresolvedCall();

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void DisposeImmediate(string assetName, bool unloadLoadedAssets = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B23:
        if (x0 != 0) goto B27;
        goto B20;

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B26:
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B27:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        AssetManager.SafeDecrementReferenceCountOf(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B20;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B9:
        if (x22 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        AssetBundleManager.ExistsDependencies(/* … */);
        if (w0 == 0) goto B18;
        AssetManager.CheckCircularReferenceAssetBundleDependencies(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        AssetBundleManager.GetDependencies(/* … */);
        if (x0 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;

    B17:
        AssetManager.DisposeImmediate(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B17;

    B18:
        AssetManager.ClearBundleElementCache(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public void DisposeWaitOfFrame(AssetBundleLoader loader, bool unloadLoadedAssets = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(CP.SystemUtility.DelayInboke);

    B4:
        UnresolvedCall();
    }

    public void DisposeWaitOfFrame(string assetName, bool unloadLoadedAssets = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(CP.SystemUtility.DelayInboke);

    B4:
        UnresolvedCall();
    }

    public void DownloadAssetBundle(string bundleName, bool showDLIndicator, Action<AssetManager.BundleElement> onFinished)
    {
        TailCall(Sekai.AssetManager.DownloadAssetBundleWithElement);
    }

    public UniTask<AssetManager.BundleElement> DownloadAssetBundleAsync(string bundleName, bool showDLIndicator, CancellationToken ct)
    {
        // Async MoveNext: 1392 bytes, 69 blocks, 25 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetManager.DownloadAssetBundleWithElement x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1540 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public AssetManager.BundleElement DownloadAssetBundleWithElement(string bundleName, bool showDLIndicator, Action<AssetManager.BundleElement> onFinished)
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        AssetBundleManager.CheckNeedsDownloadWithDependencies(/* … */);
        if (w0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;
        goto B15;

    B8:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        AssetBundleMetaManager.SaveClientAssetBundleMetaMapCore(/* … */);
        goto B21;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B22;
        ScreenManager.ShowNetworkIndicatorScreen(/* … */);
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x8 != 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<AssetManager.<DownloadMain>d__77>(/* … */);
        if (x22 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B21:
        return Result();

    B22:
        UnresolvedCall();
    }

    private IEnumerator DownloadMain()
    {
        // Generated implementations: 6, 1392 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<AssetManager.<DownloadMain>d__77>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool Exists(string assetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey);

    B4:
        UnresolvedCall();
    }

    public void ForceDispose(string assetName, bool unloadLoadedAssets = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        AssetManager.SafeClearReferenceCountOf(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B19;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B20;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B9:
        if (x22 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        AssetBundleManager.ExistsDependencies(/* … */);
        if (w0 == 0) goto B18;
        AssetManager.CheckCircularReferenceAssetBundleDependencies(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        AssetBundleManager.GetDependencies(/* … */);
        if (x0 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;

    B17:
        AssetManager.ForceDispose(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B17;

    B18:
        AssetManager.ClearBundleElementCache(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public void ForceDisposeAll(string[] ignoreAsserBundleNames)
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
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B83;
        UnresolvedCall();

    B83:
        LruAssetCache.InitializeAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B48;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x0 == 0) goto B48;
        System.Collections.Generic.Dictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x21 == 0) goto B25;
        if (x20 == 0) goto B23;

    B9:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if ((w9 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B77:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        goto B9;

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B78:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B54;

    B23:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B17;
        goto B35;

    B25:
        if (x20 == 0) goto B34;

    B27:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B35;
        if ((w9 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B79:
        if ((w9 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B27;

    B34:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B49;

    B35:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B36:
        if (x20 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B38:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if ((w9 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B43;
        goto B44;

    B80:
        if ((w9 & (1UL << 0)) != 0) goto B44;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        AssetManager.ForceDisposeImmediate(/* … */);
        goto B38;

    B45:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B46:
        if (x0 == 0) goto B48;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B48:
        UnresolvedCall();

    B49:
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();

    B51:
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;

    B66:
        // cmp w1, #1
        if (ArmCondition.NE) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B36;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        goto B76;
        goto B72;
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B46;
        UnresolvedCall();

    B75:
        UnresolvedCall();

    B76:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ForceDisposeImmediate(string assetName, bool unloadLoadedAssets = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        AssetManager.SafeClearReferenceCountOf(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B19;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B20;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B9:
        if (x22 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        AssetBundleManager.ExistsDependencies(/* … */);
        if (w0 == 0) goto B18;
        AssetManager.CheckCircularReferenceAssetBundleDependencies(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        AssetBundleManager.GetDependencies(/* … */);
        if (x0 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;

    B17:
        AssetManager.ForceDisposeImmediate(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B17;

    B18:
        AssetManager.ClearBundleElementCache(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public void ForceDisposeMysekaiAll(string[] ignoreAsserBundleNames)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        LruAssetCache.InitializeAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B35;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B52:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B32;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x21 == 0) goto B17;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B17:
        if (x20 == 0) goto B33;
        UnresolvedCall();
        goto B7;

    B19:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        if (x20 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B53:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        AssetManager.ForceDisposeImmediate(/* … */);
        goto B22;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        if (x0 == 0) goto B35;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B32:
        UnresolvedCall();
        goto B34;

    B33:
        UnresolvedCall();

    B34:

    B35:
        UnresolvedCall();
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B47;
        goto B54;
        goto B47;

    B54:
        // cmp w1, #1
        if (ArmCondition.NE) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B20;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        goto B51;

    B47:
        // cmp w1, #1
        if (ArmCondition.NE) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
    }

    public int GetAssetBundleReferenceCount(string assetBundle)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public AssetManager.BundleElement GetBundleElementCache(string bundleName, string fileName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public GameObject GetCacheGameObject(string key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public bool IsProtectedAssetBundle(string assetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains);

    B4:
        UnresolvedCall();
    }

    public AssetBundleLoader LoadAssetBundle(string bundleName, bool loadDependencies = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B57:
        AssetManager.SafeIncrementReferenceCountOf(/* … */);
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B17;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B29;
        // cmp w10, w9
        if (ArmCondition.LO) goto B16;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B29;

    B16:
        UnresolvedCall();

    B17:
        if (w21 == 0) goto B58;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        AssetBundleManager.ExistsDependencies(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B58;
        AssetManager.CheckCircularReferenceAssetBundleDependencies(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        AssetBundleManager.GetDependencies(/* … */);
        if (x0 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.LT) goto B58;

    B24:
        AssetManager.LoadAssetBundle(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B24;

    B58:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<AssetBundleLoader>(/* … */);
        if (x21 == 0) goto B31;
        CallIndirect(x9);
        // cmp w8, #2
        if (ArmCondition.NE) goto B29;
        if (x0 == 0) goto B33;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B29:
        return Result();

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        goto B53;

    B32:
        UnresolvedCall();
        goto B53;

    B33:
        UnresolvedCall();
        goto B53;

    B34:
        UnresolvedCall();
        goto B53;

    B35:
        UnresolvedCall();
        goto B53;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;

    B47:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        CP.LogUtility.LogException(/* … */);
        goto B29;

    B52:
        UnresolvedCall();
        UnresolvedCall();

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
    }

    Il2CppObject* Sekai_AssetManager__LoadAssetBundle_object_ (Sekai_AssetManager_o* __this, System_String_o* bundleName, System_String_o* fileName, const MethodInfo_4769C10* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        AssetManager.SafeIncrementReferenceCountOf(/* … */);
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.LO) goto B9;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B52;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        AssetBundleManager.ExistsDependencies(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B56;
        AssetManager.CheckCircularReferenceAssetBundleDependencies(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        AssetBundleManager.GetDependencies(/* … */);
        if (x0 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B56;

    B55:
        AssetManager.LoadAssetBundle(/* … */);
        // cmp x24, x8
        if (ArmCondition.LT) goto B55;

    B56:
        AssetManager.CreateLoader(/* … */);
        if (x0 == 0) goto B24;
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w8, #2
        if (ArmCondition.NE) goto B51;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B51:
        return Result();

    B52:
        UnresolvedCall();
        CallIndirect(x8);
        goto B51;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        goto B46;

    B24:
        UnresolvedCall();
        goto B46;

    B25:
        UnresolvedCall();
        goto B46;

    B26:
        UnresolvedCall();
        goto B46;

    B27:
        UnresolvedCall();
        goto B46;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        CP.LogUtility.LogException(/* … */);
        goto B51;

    B45:
        UnresolvedCall();
        UnresolvedCall();

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
    }

    public AssetManager.BundleElement LoadAssetBundleAndDownload(string bundleName, string fileName, bool doCache, bool showDLIndicator, Action<AssetManager.BundleElement> onFinished, AssetManager.QueuePriority queuePriority = (AssetManager.QueuePriority)0)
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
        AssetManager.SafeIncrementReferenceCountOf(/* … */);
        AssetManager.GetBundleElementCache(/* … */);
        if (x0 == 0) goto B4;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        goto B35;

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        AssetBundleManager.CheckNeedsDownloadWithDependencies(/* … */);
        if (w0 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;
        goto B16;

    B10:
        goto B21;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B16;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;
        ScreenManager.ShowNetworkIndicatorScreen(/* … */);
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B36;
        UnresolvedCall();
        if (x8 != 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        CallConstructor<AssetManager.<DownloadMain>d__77>(/* … */);
        if (x24 == 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B21:
        if (x8 == 0) goto B36;
        // cmp w9, w10
        if (ArmCondition.HS) goto B37;
        // cmp w22, #1
        if (ArmCondition.NE) goto B28;
        if (x23 == 0) goto B36;
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);
        if (x8 != 0) goto B34;
        goto B31;

    B28:
        if (x23 == 0) goto B36;
        if (x0 == 0) goto B36;
        UnresolvedCall();
        if (x8 != 0) goto B34;

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<AssetManager.<LoadMain>d__79>(/* … */);
        if (x24 == 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B34:
        AssetManager.SafeDecrementReferenceCountOf(/* … */);

    B35:
        return Result();

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
    }

    public AssetBundleLoader LoadAssetBundleAsync(string bundleName, Action<AssetBundleLoader> onFinish, uint readBufferSize = 65536)
    {
        // Generated implementations: 7, 1316 bytes total.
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
        if (x21 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        AssetManager.SafeIncrementReferenceCountOf(/* … */);
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B9;
        // cmp w10, w9
        if (ArmCondition.LO) goto B22;
        // cmp x8, x1
        if (ArmCondition.NE) goto B22;

    B9:
        if (x8 == 0) goto B20;
        CallIndirect(x9);
        goto B20;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        AssetBundleManager.ExistsDependencies(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        AssetManager.CheckCircularReferenceAssetBundleDependencies(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        AssetBundleManager.GetDependencies(/* … */);
        if (x0 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B46;

    B17:
        AssetManager.LoadAssetBundle(/* … */);
        // cmp x24, x8
        if (ArmCondition.LT) goto B17;

    B46:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<AssetBundleLoader>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B24;
        CallIndirect(x9);

    B20:
        return Result();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        goto B44;

    B24:
        UnresolvedCall();
        goto B44;

    B25:
        UnresolvedCall();
        goto B44;

    B26:
        UnresolvedCall();
        goto B44;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;

    B38:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        CP.LogUtility.LogException(/* … */);
        goto B20;

    B43:
        UnresolvedCall();
        UnresolvedCall();

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
    }

    System_Collections_IEnumerator_o* Sekai_AssetManager__LoadAssetBundleAsync_object_ (Sekai_AssetManager_o* __this, System_String_o* bundleName, System_String_o* fileName, System_Action_T__o* onFinish, const MethodInfo_4769F74* method) // Native signature
    {
        if (x8 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B2:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<AssetManager.<LoadAssetBundleAsync>d__44<object>>(/* … */);
        if (x24 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B2;
        goto B9;

    B7:
        UnresolvedCall();
    }

    public AssetLoader LoadAssets(string assetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private IEnumerator LoadMain(AssetManager.BundleElementLoadDevice device)
    {
        // Generated implementations: 6, 1656 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<AssetManager.<LoadMain>d__79>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public T LoadResource<T>(string resourceName)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B14;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B18;
        // cmp w10, w9
        if (ArmCondition.LO) goto B19;
        // cmp x8, x1
        if (ArmCondition.NE) goto B19;
        _ = ResourceLoader.Resource;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        return Result();

    B14:
        UnresolvedCall();
        CallConstructor<ResourceLoader>(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x22 == 0) goto B18;
        UnresolvedCall();
        TailJumpIndirect(x3);

    B17:
        return Result();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    public ResourceLoader LoadResourceAsync<T>(string resourceName, Action<T> onFinish)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B15;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B23;
        // cmp w10, w9
        if (ArmCondition.LO) goto B26;
        // cmp x8, x1
        if (ArmCondition.NE) goto B26;
        _ = ResourceLoader.Resource;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x23 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B19;
        goto B23;

    B15:
        UnresolvedCall();
        CallConstructor<ResourceLoader>(/* … */);
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x23 == 0) goto B23;
        UnresolvedCall();
        CallIndirect(x8);
        goto B22;

    B18:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B23;

    B19:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B22;
        // cmp w10, w9
        if (ArmCondition.LO) goto B24;
        // cmp x8, x1
        if (ArmCondition.NE) goto B24;

    B22:
        return Result();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:

    B26:
        UnresolvedCall();
    }

    public void OnApplicationQuit()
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
        if (x0 == 0) goto B26;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B13;

    B6:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B47:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B6;

    B13:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B27;

    B14:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x20 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        AssetManager.OnDestroyUnload(/* … */);
        goto B17;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B42;
        goto B42;

    B38:
        // cmp w1, #1
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        goto B46;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B25;
        UnresolvedCall();

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnDestroy()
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
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B27;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B14;

    B7:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B7;

    B14:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B28;

    B15:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        if (x20 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B49:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        AssetManager.OnDestroyUnload(/* … */);
        goto B18;

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:
        return;

    B27:
        UnresolvedCall();

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B43;
        goto B43;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B16;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        goto B47;

    B43:
        // cmp w1, #1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B26;
        UnresolvedCall();

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnDestroyUnload(string assetName)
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
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B6:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B19;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        AssetBundleManager.ExistsDependencies(/* … */);
        if (w0 == 0) goto B19;
        AssetManager.CheckCircularReferenceAssetBundleDependencies(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        AssetBundleManager.GetDependencies(/* … */);
        if (x0 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;

    B18:
        AssetManager.OnDestroyUnload(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B18;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void OnDownloadError(AssetBundleManager.DownloadInfo downloadInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B4:
        if (w8 == 0) goto B17;

    B22:
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if (w8 == 0) goto B27;

    B24:
        CP.LogUtility.LogError(/* … */);
        if (x8 != 0) goto B28;
        goto B29;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B27:
        UnresolvedCall();
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B29;

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B29:
        // cmp w8, #3
        if (ArmCondition.LE) goto B12;

    B10:
        if (x19 == 0) goto B18;
        return;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B17:
        UnresolvedCall();
        goto B22;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<AssetManager.<OnDownloadRetry>d__84>(/* … */);
        if (x21 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B18:
        UnresolvedCall();
    }

    private void OnDownloadFinished(AssetBundleManager.DownloadInfo downloadInfo)
    {
        if (x1 == 0) goto B6;
        // cmp w9, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B6;
        return;

    B4:
        if (x8 == 0) goto B6;
        return;

    B6:
        UnresolvedCall();
    }

    private void OnDownloadProgress(AssetBundleManager.DownloadInfo downloadInfo)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenLayerNetworkIndicator.UpdateDownloadProgress);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private IEnumerator OnDownloadRetry(AssetBundleManager.DownloadInfo downloadInfo)
    {
        // Generated implementations: 6, 352 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<AssetManager.<OnDownloadRetry>d__84>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    protected override void OnInitialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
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

    B14:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B9;

    B4:
        // cmp x28, x8
        if (ArmCondition.GE) goto B10;
        UnresolvedCall();
        CallConstructor<AssetManager.BundleElementLoadDevice>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B7:
        // cmp x28, x8
        if (ArmCondition.HS) goto B12;
        UnresolvedCall();
        if (x23 != 0) goto B4;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RegisterBundleElementCache(AssetManager.BundleElement elem)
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
        if (x19 == 0) goto B13;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B9;

    B7:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B9:
        if (x21 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void RegisterCacheLoadedResource(string bundleName, string fileName, Object loadedResource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.AssetManager.RegisterBundleElementCache);
    }

    public void RemoveProtectedAssetBundle(string assetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove);

    B4:
        UnresolvedCall();
    }

    private void SafeClearReferenceCountOf(string assetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private bool SafeDecrementReferenceCountOf(string assetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B6:
        if (x21 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x21 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #0
        return Result();

    B10:
        UnresolvedCall();
    }

    private void SafeIncrementReferenceCountOf(string assetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B6:
        if (x20 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private bool UpdateDownloadQueue()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        // cmp w19, #0
        if (ArmCondition.LE) goto B11;
        AssetManager.DequeueDownloadElement(/* … */);
        // cmp w19, #0
        return Result();

    B11:
        UnresolvedCall();
        // cmp w19, #0
        return Result();

    B6:
        UnresolvedCall();
    }

    private bool UpdateLoadQueue(AssetManager.BundleElementLoadDevice device)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x1 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w19, #0
        if (ArmCondition.LE) goto B13;
        AssetManager.DequeueLoadElement(/* … */);
        // cmp w19, #0
        return Result();

    B13:
        UnresolvedCall();
        // cmp w19, #0
        return Result();

    B7:
        UnresolvedCall();
    }

    public IEnumerator WaitForAllLoadBundleElementFinished()
    {
        // Generated implementations: 6, 388 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<AssetManager.<WaitForAllLoadBundleElementFinished>d__97>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public int get_BundleElementAllLoadingCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        if (x10 == 0) goto B18;
        if (x9 == 0) goto B17;
        if (x9 == 0) goto B17;
        // cmp x10, #1
        if (ArmCondition.EQ) goto B18;
        if (x11 == 0) goto B17;
        if (x11 == 0) goto B17;
        // cmp x10, #2
        if (ArmCondition.EQ) goto B18;
        if (x12 == 0) goto B17;
        if (x12 == 0) goto B17;
        // cmp x10, #3
        if (ArmCondition.EQ) goto B18;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x10 == 0) goto B17;
        return Result();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    public int get_BundleElementDownloadingCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public int get_BundleElementLoadingCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if (x10 == 0) goto B17;
        if (x9 == 0) goto B16;
        if (x9 == 0) goto B16;
        // cmp x10, #1
        if (ArmCondition.EQ) goto B17;
        if (x11 == 0) goto B16;
        if (x11 == 0) goto B16;
        // cmp x10, #2
        if (ArmCondition.EQ) goto B17;
        if (x12 == 0) goto B16;
        if (x12 == 0) goto B16;
        // cmp x10, #3
        if (ArmCondition.EQ) goto B17;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    public int get_BundleElementParallelLoadSize()
    {
        return Result();
    }

    public bool get_IsActive()
    {
        _ = AssetManager.BundleElementAllLoadingCount;
        // cmp w0, #0
        if (ArmCondition.LE) goto B2;
        return Result();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B21;
        if (x10 == 0) goto B20;
        if (x10 == 0) goto B9;
        return Result();

    B9:
        // cmp x9, #1
        if (ArmCondition.EQ) goto B21;
        if (x10 == 0) goto B20;
        if (x10 == 0) goto B13;
        return Result();

    B13:
        // cmp x9, #2
        if (ArmCondition.EQ) goto B21;
        if (x10 == 0) goto B20;
        if (x10 == 0) goto B17;
        return Result();

    B17:
        // cmp x9, #3
        if (ArmCondition.EQ) goto B21;
        if (x8 == 0) goto B20;
        // cmp x8, #0
        return Result();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public bool get_IsDownloading()
    {
        // cmp x8, #0
        return Result();
    }

    public bool get_IsResourceLoading()
    {
        if (x8 == 0) goto B16;
        if (x9 == 0) goto B17;
        if (x10 == 0) goto B16;
        if (x10 == 0) goto B5;
        return Result();

    B5:
        // cmp x9, #1
        if (ArmCondition.EQ) goto B17;
        if (x10 == 0) goto B16;
        if (x10 == 0) goto B9;
        return Result();

    B9:
        // cmp x9, #2
        if (ArmCondition.EQ) goto B17;
        if (x10 == 0) goto B16;
        if (x10 == 0) goto B13;
        return Result();

    B13:
        // cmp x9, #3
        if (ArmCondition.EQ) goto B17;
        if (x8 == 0) goto B16;
        // cmp x8, #0
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    public AssetLoader get_Item(string assetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public void set_BundleElementParallelLoadSize(int value)
    {
        // cmp w1, #4
        // cmp w1, #1
        return;
    }

    // Generated implementations without a unique parent method: 2.
}
