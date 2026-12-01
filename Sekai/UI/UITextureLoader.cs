// Sekai.UI.UITextureLoader
namespace Sekai.UI;

class UITextureLoader
{
    public UITextureLoader()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ClearTexture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        // cmp w9, w11
        if (ArmCondition.LO) goto B5;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B8;

    B5:
        // cmp w9, w11
        if (ArmCondition.LO) goto B9;
        // cmp x8, x10
        if (ArmCondition.NE) goto B9;
        UnityEngine.UI.Image.set_sprite(/* … */);
        goto B9;

    B8:
        UnityEngine.UI.RawImage.set_texture(/* … */);

    B9:
        LruAssetCacheHandle<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        return;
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

    private void Load(string assetBundleName, string fileName, LruAssetCacheGeneral<Object> lruCache)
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
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B4:
        if (w8 == 0) goto B13;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B6:
        if (w8 == 0) goto B16;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B8:
        if (x22 == 0) goto B23;

    B9:
        UI.UITextureLoader.LoadWithLruCache(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        goto B21;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B11:
        if (x0 == 0) goto B22;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B5;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B14:
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B7;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B17:
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x22 != 0) goto B9;

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B22;
        AssetManager.LoadAssetBundleAndDownload(/* … */);

    B21:
        LruAssetCacheHandle<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        return;

    B22:
        UnresolvedCall();
    }

    public void Load(string assetBundleName, string fileName, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError, LruAssetCacheGeneral<Object> lruCache)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B16;

    B6:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B14;

    B8:
        if (w8 == 0) goto B15;

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B16;

    B10:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<AssetManager.BundleElement>(/* … */);
        if (x23 == 0) goto B20;
        if (x21 == 0) goto B19;
        CallIndirect(x8);
        goto B19;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B14:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B16:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.NE) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B19;

    B18:
        UI.UITextureLoader.Load(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public UniTask<ValueTuple<bool, AssetManager.BundleElement>> LoadAsync(string assetBundleName, string targetFile, LruAssetCacheGeneral<Object> lruCache, CancellationToken ctx)
    {
        // Async MoveNext: 1936 bytes, 123 blocks, 41 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.UI.UITextureLoader.Load x1
        // Async call: Sekai.UI.UITextureLoader.ResetLoadingObject x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.Object.op_Inequality x4
        // Generated implementations: 5, 2388 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void LoadSync(string assetBundleName, string fileName, Action onSuccess, Action onError)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B6:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B8:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B17;
        goto B14;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B12:
        if (w8 == 0) goto B9;

    B13:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B17;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        LruAssetCacheHandle<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B17;
        // cmp w8, #3
        if (ArmCondition.NE) goto B20;

    B17:
        if (x21 == 0) goto B19;
        CallIndirect(x8);

    B19:
        return;

    B20:
        if (x23 == 0) goto B41;
        // cmp w9, w11
        if (ArmCondition.LO) goto B23;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B55;

    B23:
        // cmp w9, w11
        if (ArmCondition.LO) goto B41;
        // cmp x8, x10
        if (ArmCondition.NE) goto B41;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B41;
        UnresolvedCall();
        CallIndirect(x8);
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B39;

    B31:
        if (x21 != 0) goto B40;
        goto B41;

    B55:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B41;
        UnresolvedCall();
        CallIndirect(x8);
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B31;

    B39:
        if (x20 == 0) goto B41;

    B40:
        CallIndirect(x8);

    B41:
        if (w8 == 0) goto B47;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B48;

    B43:
        if (x0 == 0) goto B52;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B49;

    B45:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;
        goto B50;

    B47:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B43;

    B48:
        if (w8 == 0) goto B45;

    B49:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B50:
        if (x0 == 0) goto B52;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B19;

    B52:
        UnresolvedCall();
    }

    private UniTaskVoid LoadWithLruCache(string assetBundleName, string fileName, LruAssetCacheGeneral<Object> lruCache)
    {
        // Async MoveNext: 1136 bytes, 43 blocks, 12 conditional branches.
        // Async call: CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.AssetManager.BundleElement..ctor x1
        // Async call: Sekai.LruAssetCache<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetHandle x1
        // Async call: Sekai.LruAssetCacheHandle<__Il2CppFullySharedGenericType>.GetResultAsync x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void OnDisable()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B2:
        return;
    }

    private void OnLoadFinished(AssetManager.BundleElement element)
    {
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B52:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        UI.UITextureLoader.Load(/* … */);
        TailCall(Unresolved);

    B4:
        if (x20 == 0) goto B51;
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B7:
        // cmp w8, #8
        if (ArmCondition.NE) goto B15;

    B8:
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;

    B10:
        if (x8 != 0) goto B53;
        goto B22;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B13:
        if (x0 == 0) goto B51;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #8
        if (ArmCondition.EQ) goto B8;

    B15:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B32;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B33;

    B17:
        return;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B19:
        if (x0 == 0) goto B51;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B22;

    B53:
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B44;

    B22:
        if (x21 == 0) goto B44;
        // cmp w9, w11
        if (ArmCondition.LO) goto B25;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B35;

    B25:
        // cmp w9, w11
        if (ArmCondition.LO) goto B44;
        // cmp x8, x10
        if (ArmCondition.NE) goto B44;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B44;
        if (x8 == 0) goto B42;
        // cmp x10, x9
        goto B43;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B33:
        if (x0 == 0) goto B51;
        TailCall(UnityEngine.GameObject.SetActive);

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B44;
        if (x8 == 0) goto B40;
        // cmp x10, x9
        goto B41;

    B40:

    B41:
        UnityEngine.UI.RawImage.set_texture(/* … */);
        goto B44;

    B42:

    B43:
        UnityEngine.UI.Image.set_sprite(/* … */);

    B44:
        if (w8 == 0) goto B47;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B48;
        goto B50;

    B47:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B50;

    B48:
        if (x0 == 0) goto B51;
        UnityEngine.GameObject.SetActive(/* … */);

    B50:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B51:
        UnresolvedCall();
    }

    public void ResetLoadingObject()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B3:
        if (w8 == 0) goto B11;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B5:
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B9:
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void SetLoadOption(bool doCache, bool showIndicator)
    {
        return;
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

    public string get_BundleName()
    {
        return Result();
    }

    public bool get_DoCache()
    {
        return Result();
    }

    public string get_FileName()
    {
        return Result();
    }

    public AssetManager.BundleElementLoadStatus get_LoadStatus()
    {
        return Result();
    }

    public LruAssetCacheLoadingState get_LruCacheState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.LruAssetCacheHandle<__Il2CppFullySharedGenericType>.get_State);
    }

    public Action<AssetManager.BundleElement> get_OnError()
    {
        return Result();
    }

    public Func<AssetManager.BundleElement, bool> get_OnPreUpdate()
    {
        return Result();
    }

    public Action<AssetManager.BundleElement> get_OnSuccess()
    {
        return Result();
    }

    public RawImage get_RawImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp w12, w11
        if (ArmCondition.HS) goto B5;

    B4:
        return Result();

    B5:
        // cmp x10, x9
        return Result();
    }

    public bool get_ShowIndicator()
    {
        return Result();
    }

    public Graphic get_TargetGraphic()
    {
        return Result();
    }

    public void set_DoCache(bool value)
    {
        return;
    }

    public void set_OnError(Action<AssetManager.BundleElement> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPreUpdate(Func<AssetManager.BundleElement, bool> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnSuccess(Action<AssetManager.BundleElement> value)
    {
        TailCall(Unresolved);
    }

    public void set_ShowIndicator(bool value)
    {
        return;
    }

}
