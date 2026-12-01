// Sekai.UI.UIAtlasImageLoader
namespace Sekai.UI;

class UIAtlasImageLoader
{
    public UIAtlasImageLoader()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void HideTargetGraphic()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    private void Load(string assetBundleName, string atlasName, string imageName, LruAssetCacheGeneral<Object> lruCache)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B4:
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B5:
        if (w8 == 0) goto B16;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B8:
        if (w8 == 0) goto B20;

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B10:
        if (x22 == 0) goto B27;

    B11:
        UI.UIAtlasImageLoader.LoadWithLruCache(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B25;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B13:
        if (x0 == 0) goto B26;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B17:
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B21:
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x22 != 0) goto B11;

    B27:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B26;
        AssetManager.LoadAssetBundleAndDownload(/* … */);

    B25:
        LruAssetCacheHandle<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        return;

    B26:
        UnresolvedCall();
    }

    public void Load(string assetBundleName, string atlasName, string imageName, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError, LruAssetCacheGeneral<Object> lruCache)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B6:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B8:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<AssetManager.BundleElement>(/* … */);
        if (x23 == 0) goto B16;
        if (x21 == 0) goto B15;
        CallIndirect(x8);
        goto B15;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B12:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.NE) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B15;

    B14:
        UI.UIAtlasImageLoader.Load(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public UniTask<ValueTuple<bool, AssetManager.BundleElement>> LoadAsync(string assetBundleName, string atlasName, string fileName, LruAssetCacheGeneral<Object> lruCache, CancellationToken ct)
    {
        // Async MoveNext: 2000 bytes, 123 blocks, 43 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.UI.UIAtlasImageLoader.Load x1
        // Async call: Sekai.UI.UIAtlasImageLoader.ResetLoadingObject x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.Object.op_Inequality x4
        // Generated implementations: 5, 2452 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask LoadWithLruCache(string assetBundleName, string fileName, LruAssetCacheGeneral<Object> lruCache)
    {
        // Async MoveNext: 1208 bytes, 52 blocks, 17 conditional branches.
        // Async call: CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.AssetManager.BundleElement..ctor x1
        // Async call: Sekai.LruAssetCache<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetHandle x1
        // Async call: Sekai.LruAssetCacheHandle<__Il2CppFullySharedGenericType>.GetResultAsync x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1220 bytes total.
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
        return Result();
    }

    private void OnDisable()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.UI.UIAtlasImageLoader.Unload);

    B2:
        return;
    }

    private void OnLoadFinished(AssetManager.BundleElement element)
    {
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B57:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        UI.UIAtlasImageLoader.Load(/* … */);
        TailCall(Unresolved);

    B4:
        if (x20 == 0) goto B56;
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B15;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B8:
        if (x0 == 0) goto B56;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #8
        if (ArmCondition.EQ) goto B17;

    B10:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 == 0) goto B23;

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;
        goto B55;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B16:
        // cmp w8, #8
        if (ArmCondition.NE) goto B10;

    B17:
        if (w8 == 0) goto B26;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B19:
        if (x0 == 0) goto B56;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 != 0) goto B58;
        goto B29;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B55;

    B24:
        if (x0 == 0) goto B56;
        TailCall(UnityEngine.GameObject.SetActive);

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;

    B27:
        if (x8 == 0) goto B29;

    B58:
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B44;

    B29:
        if (x8 == 0) goto B56;
        if (x9 == 0) goto B32;
        // cmp w13, w12
        if (ArmCondition.HS) goto B34;

    B32:
        UnresolvedCall();
        if (x0 != 0) goto B35;
        goto B56;

    B34:
        // cmp x11, x10
        UnresolvedCall();
        if (x0 == 0) goto B56;

    B35:
        AtlasImage.set_SpriteName(/* … */);
        if (x8 == 0) goto B56;
        if (w9 == 0) goto B63;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B44;

    B38:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B68;
        if (w9 == 0) goto B69;

    B62:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B55;

    B41:
        if (x0 == 0) goto B56;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B63:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B38;

    B44:
        if ((w8 & (1UL << 0)) == 0) goto B66;
        if (w9 == 0) goto B67;

    B65:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B50;
        goto B52;

    B66:
        UnresolvedCall();
        if (w9 != 0) goto B65;

    B67:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B52;

    B50:
        if (x0 == 0) goto B56;
        UnityEngine.GameObject.SetActive(/* … */);

    B52:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B68:
        UnresolvedCall();
        if (w9 != 0) goto B62;

    B69:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B41;

    B55:
        return;

    B56:
        UnresolvedCall();
    }

    public void ResetLoadingObject()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B4:
        if (w8 == 0) goto B13;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B6:
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B10:
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void SetActiveLoadingObject(bool isActive)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetActiveNotFoundObject(bool isActive)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetupSize(Vector2 size)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B3:
        UnresolvedCall();
    }

    public void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        LruAssetCacheHandle<__Il2CppFullySharedGenericType>.IsValid(/* … */);
        if (w0 == 0) goto B4;
        LruAssetCacheHandle<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        TailCall(Unresolved);

    B4:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        AssetManager.Dispose(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public AtlasImage get_AtlasImage()
    {
        return Result();
    }

    public Func<AssetManager.BundleElement, bool> get_OnPreUpdate()
    {
        return Result();
    }

    public void set_OnPreUpdate(Func<AssetManager.BundleElement, bool> value)
    {
        TailCall(Unresolved);
    }

}
