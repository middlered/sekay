// Sekai.AssetBundleLoader
namespace Sekai;

class AssetBundleLoader
{
    public AssetBundleLoader()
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<AssetLoader>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    private void AddResourceArrayCache(string name, Object[] caches)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w8 == 0) goto B6;
        if (x0 == 0) goto B8;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item);

    B6:
        if (x0 == 0) goto B8;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add);

    B8:
        UnresolvedCall();
    }

    protected void AddResourceCache(string name, Object cache)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w8 == 0) goto B6;
        if (x0 == 0) goto B8;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item);

    B6:
        if (x0 == 0) goto B8;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add);

    B8:
        UnresolvedCall();
    }

    public virtual bool ExistsAsset(string assetName)
    {
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.AssetBundle.Contains);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public virtual T FindAssetByPattern<T>(AssetBundleLoader loader, Regex pattern)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        if (x8 == 0) goto B19;

    B2:
        if (x21 == 0) goto B22;

    B3:
        if (x8 == 0) goto B22;
        if (w8 == 0) goto B26;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B22;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B8:
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UnityEngine.AssetBundle.GetAllAssetNames(/* … */);
        if (x0 == 0) goto B24;
        // cmp w8, #1
        if (x20 == 0) goto B21;
        if (ArmCondition.LT) goto B22;
        goto B16;

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B23;

    B15:
        // cmp x25, x8
        if (ArmCondition.GE) goto B22;

    B16:
        System.Text.RegularExpressions.Regex.IsMatch(/* … */);
        if (w0 == 0) goto B15;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 != 0) goto B14;
        UnresolvedCall();
        goto B14;

    B19:
        UnresolvedCall();
        if (x21 != 0) goto B3;
        goto B22;

    B21:
        if (ArmCondition.GE) goto B24;

    B22:

    B23:
        return Result();

    B24:
        UnresolvedCall();
    }

    public virtual string[] GetAllAssetNames()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B8;
        if (w8 == 0) goto B9;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B5:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.AssetBundle.GetAllAssetNames);

    B8:
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B10:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B12:
        if (w8 == 0) goto B17;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B14:
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B18:
        UnresolvedCall();
        return Result();

    B19:
        UnresolvedCall();
    }

    public T[] GetAsyncLoadedArrayResource<T>(string fileName)
    {
        if (x8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleLoader.GetResourceArrayCache(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(Unresolved);
    }

    public Sprite GetAsyncLoadedMultipleSprite(string fileName, string spriteName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleLoader.GetResourceArrayCache(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B8:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B13;
        // cmp x21, w8, sxtw
        if (ArmCondition.LT) goto B8;

    B11:

    B12:
        return Result();

    B13:
        // cmp w21, w8
        if (ArmCondition.HS) goto B16;
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    Il2CppObject* Sekai_AssetBundleLoader__GetAsyncLoadedResource_object_ (Sekai_AssetBundleLoader_o* __this, System_String_o* fileName, const MethodInfo_4768B48* method) // Native signature
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        AssetBundleLoader.GetResourceCache(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B10;
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    Il2CppObject* Sekai_AssetBundleLoader__GetAsyncLoadedResource_object_ (Sekai_AssetBundleLoader_o* __this, const MethodInfo_476892C* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B12;
        // cmp w9, #2
        if (ArmCondition.NE) goto B13;
        _ = UnityEngine.AssetBundleRequest.asset;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x20 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B28;

    B12:
        return Result();

    B13:
        if (w9 != 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B27;

    B16:
        System.Enum.ToString(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B20:
        if (x21 == 0) goto B27;

    B21:
        CallIndirect(x8);

    B22:
        return Result();

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B24:
        if (w8 == 0) goto B19;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B26:
        UnresolvedCall();
        if (x21 != 0) goto B21;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    public T[] GetAsyncLoadedaArrayResource<T>()
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B18;
        // cmp w9, #2
        if (ArmCondition.NE) goto B9;
        _ = UnityEngine.AssetBundleRequest.allAssets;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        TailCall(Unresolved);

    B9:
        if (w9 != 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B23;

    B12:
        System.Enum.ToString(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B14:
        if (w8 == 0) goto B21;

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B16:
        if (x21 == 0) goto B23;

    B17:
        CallIndirect(x8);

    B18:
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B22:
        UnresolvedCall();
        if (x21 != 0) goto B17;

    B23:
        UnresolvedCall();
    }

    public virtual string GetFullAssetName(string abbreviatedAssetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        UnityEngine.AssetBundle.GetAllAssetNames(/* … */);
        if (x20 == 0) goto B14;
        System.String.ToLower(/* … */);
        if (x19 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B8:
        if (x0 == 0) goto B14;
        System.String.Contains(/* … */);
        if (w0 != 0) goto B18;
        // cmp w22, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return Result();

    B18:
        // cmp w22, w8
        if (ArmCondition.HS) goto B15;
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private AssetBundleLoader.LoadSnippet GetLoadSnippet()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B21;
        // cmp w9, #1
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B11;

    B7:
        // cmp w20, w8
        if (ArmCondition.GE) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x0 != 0) goto B7;

    B11:
        UnresolvedCall();
        goto B43;

    B12:
        if (x0 == 0) goto B22;

    B14:
        return Result();

    B15:
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 != 0) goto B14;

    B17:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B23;
        UnresolvedCall();
        return Result();

    B19:
        UnresolvedCall();
        goto B43;

    B20:
        UnresolvedCall();
        goto B43;

    B21:
        UnresolvedCall();
        goto B43;

    B22:
        UnresolvedCall();
        goto B43;

    B23:
        UnresolvedCall();
        goto B43;

    B24:
        UnresolvedCall();
        goto B43;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B37;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B42:
        UnresolvedCall();
        UnresolvedCall();

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
    }

    private Object[] GetResourceArrayCache(string name)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        return Result();

    B7:
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    protected Object GetResourceCache(string name)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B7:
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;

    B10:
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    private Sprite GetSprite(ref Sprite[] sprites, int spriteIndex)
    {
        if (x8 == 0) goto B7;
        // cmp w9, w2
        if (ArmCondition.GE) goto B7;
        if (ArmCondition.LS) goto B8;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private Sprite GetSprite(ref Sprite[] sprites, string spriteName)
    {
        if (x8 == 0) goto B7;

    B2:
        // cmp w9, w10
        if (ArmCondition.GE) goto B7;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B8;
        if (x8 != 0) goto B2;

    B6:
        UnresolvedCall();

    B7:
        return Result();

    B8:
        if (x8 == 0) goto B6;
        // cmp w9, w10
        if (ArmCondition.HS) goto B11;
        return Result();

    B11:
        UnresolvedCall();
    }

    public virtual void LoadAssetBundle(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        AssetBundleManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        // cmp x8, #0
        return;

    B4:
        UnresolvedCall();
    }

    Il2CppObject* Sekai_AssetBundleLoader__LoadAssetBundle_object_ (Sekai_AssetBundleLoader_o* __this, System_String_o* bundleName, System_String_o* fileName, const MethodInfo_4768DEC* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        AssetBundleManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        // cmp x8, #0
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.AssetBundle.LoadAsset<object>);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public virtual void LoadAssetBundleAsync(string bundleName, MonoBehaviour mb, Action<AssetBundleLoader> onFinish, uint readBufferSize = 65536)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x1 == 0) goto B14;
        if (x19 == 0) goto B8;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B14:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B8;
        AssetBundleManager.LoadAssetBundleAsyncCore(/* … */);
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B8;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B8:
        UnresolvedCall();
    }

    public override T LoadResource<T>(string name)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        if (x8 == 0) goto B19;

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B20;

    B42:
        AssetBundleLoader.GetResourceCache(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x23 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (w8 == 0) goto B14;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B11:
        if (x8 == 0) goto B38;
        goto B23;

    B13:
        if (w8 != 0) goto B10;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B15:
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B26;
        UnityEngine.AssetBundle.LoadAsset<object>(/* … */);
        AssetBundleLoader.AddResourceCache(/* … */);
        if (x8 == 0) goto B27;
        goto B23;

    B19:
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.EQ) goto B42;

    B20:
        if (x8 == 0) goto B38;

    B22:

    B23:
        return Result();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B40;

    B26:
        UnresolvedCall();
        goto B40;

    B27:
        UnresolvedCall();
        goto B40;
        goto B29;

    B29:
        goto B33;
        goto B32;
        goto B32;

    B32:

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        CP.LogUtility.LogException(/* … */);
        if (x8 != 0) goto B22;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
    }

    Cysharp_Threading_Tasks_UniTask_T__o Sekai_AssetBundleLoader__LoadResourceAsync_object_ (Sekai_AssetBundleLoader_o* __this, System_String_o* name, System_Threading_CancellationToken_o ct, const MethodInfo_4769174* method) // Native signature
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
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

    int32_t Sekai_AssetBundleLoader__LoadResourceAsync_object_ (Sekai_AssetBundleLoader_o* __this, System_String_o* name, System_Action_T__o* onFinish, const MethodInfo_4769278* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B5;
        UnresolvedCall();
        TailJumpIndirect(x5);

    B5:
        UnresolvedCall();
    }

    int32_t Sekai_AssetBundleLoader__LoadResourceAsync_object_ (Sekai_AssetBundleLoader_o* __this, System_String_o* name, UnityEngine_MonoBehaviour_o* mb, System_Action_T__o* onFinish, const MethodInfo_4769324* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        AssetBundleLoader.GetLoadSnippet(/* … */);
        if (x0 == 0) goto B25;
        // cmp w8, #2
        if (ArmCondition.NE) goto B14;
        AssetBundleLoader.GetResourceCache(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x26 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        if (w8 == 0) goto B17;

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;
        goto B22;

    B14:
        if (x20 == 0) goto B24;
        goto B21;

    B16:
        if (w8 != 0) goto B12;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B18:
        if (x8 == 0) goto B22;
        if (x20 == 0) goto B24;

    B21:
        CallIndirect(x8);
        goto B24;

    B22:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B25;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B24:
        return Result();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    public virtual IEnumerator LoadResourceAsyncCore<T>(AssetBundleLoader.LoadSnippet snippet, string name, Action<T> onFinish)
    {
        if (x8 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B2:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<AssetBundleLoader.<LoadResourceAsyncCore>d__49<object>>(/* … */);
        if (x24 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B2;
        goto B8;

    B7:
        UnresolvedCall();
    }

    public Sprite LoadResourceMultipleSprite(string name, int spriteIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B11;
        AssetBundleLoader.GetResourceArrayCache(/* … */);
        UnresolvedCall();
        if (x0 != 0) goto B7;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnityEngine.AssetBundle.LoadAssetWithSubAssets<object>(/* … */);
        AssetBundleLoader.AddResourceArrayCache(/* … */);
        if (x22 == 0) goto B21;

    B7:
        // cmp w8, w20
        if (ArmCondition.GE) goto B20;
        if (ArmCondition.LS) goto B16;
        goto B21;

    B11:
        if (x8 == 0) goto B15;
        return Result();

    B20:

    B21:
        if (x8 == 0) goto B15;
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public Sprite LoadResourceMultipleSprite(string name, string spriteName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B14;
        AssetBundleLoader.GetResourceArrayCache(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        goto B16;

    B14:
        if (x8 == 0) goto B11;
        return Result();

    B4:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.AssetBundle.LoadAssetWithSubAssets<object>(/* … */);
        AssetBundleLoader.AddResourceArrayCache(/* … */);
        if (x22 == 0) goto B21;

    B16:
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;

    B18:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B22;
        // cmp x21, w8, sxtw
        if (ArmCondition.LT) goto B18;

    B21:
        if (x8 == 0) goto B11;

    B8:
        return Result();

    B22:
        // cmp w21, w8
        if (ArmCondition.HS) goto B24;
        if (x8 != 0) goto B8;

    B11:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    public int LoadResourceMultipleSpriteAsync(string name, string spriteName, MonoBehaviour mb, Action<Sprite> onFinish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        AssetBundleLoader.GetLoadSnippet(/* … */);
        if (x0 == 0) goto B13;
        // cmp w8, #2
        if (ArmCondition.NE) goto B7;
        AssetBundleLoader.GetResourceArrayCache(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B22;
        if (x20 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;

    B17:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B24;
        // cmp x22, w8, sxtw
        if (ArmCondition.LT) goto B17;

    B20:
        goto B26;

    B7:
        if (x20 == 0) goto B12;
        goto B27;

    B22:
        AssetBundleLoader.LoadResourceMultipleSpriteAsyncCore(/* … */);
        if (x22 == 0) goto B13;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        goto B12;

    B24:
        // cmp w22, w8
        if (ArmCondition.HS) goto B28;

    B26:

    B27:
        CallIndirect(x8);

    B12:
        return Result();

    B13:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    public IEnumerator LoadResourceMultipleSpriteAsyncCore(AssetBundleLoader.LoadSnippet snippet, string name, string spriteName, Action<Sprite> onFinish)
    {
        // Generated implementations: 6, 1048 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public Sprite[] LoadResourceMultipleSprites(string name)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B4;
        AssetBundleLoader.GetResourceArrayCache(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        return Result();

    B4:
        return Result();

    B6:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.AssetBundle.LoadAssetWithSubAssets<object>(/* … */);
        AssetBundleLoader.AddResourceArrayCache(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public virtual T[] LoadResources<T>()
    {
        if (x8 == 0) goto B5;
        // cmp w8, #2
        if (ArmCondition.NE) goto B6;

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.AssetBundle.LoadAllAssets<object>);

    B5:
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.EQ) goto B2;

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public override void OnDestroyUnload()
    {
        if (x0 == 0) goto B2;
        AssetBundleResource.CloseStream(/* … */);
        TailCall(Unresolved);

    B2:
        return;
    }

    private void OnLoadAssetBundleFinished(AssetBundleResource ab)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        // cmp x1, #0
        UnresolvedCall();
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public override void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B12;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        if (x19 == 0) goto B12;
        UnresolvedCall();
        if (w0 == 0) goto B10;
        // cmp w2, #1
        if (ArmCondition.LT) goto B11;
        TailCall(System.Array.Clear);

    B10:

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public override void Unload(bool unloadLoadedAssets)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B8;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void UnloadAssetBundleCore(bool unloadLoadedAssets)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B6;
        AssetBundleResource.Unload(/* … */);
        UnresolvedCall();
        return;

    B6:
        UnresolvedCall();
    }

    private IEnumerator UnloadAssetbundle(bool unloadLoadedAssets)
    {
        // Generated implementations: 6, 260 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public override void UnloadImmediate(bool unloadLoadedAssets)
    {
        if (x8 == 0) goto B2;
        TailCall(Sekai.AssetBundleLoader.UnloadAssetBundleCore);

    B2:
        return;
    }

    public IEnumerator WaitForLoadedAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public IEnumerator WaitForLoadedAssetBundle(float timeoutSec)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public IEnumerator WaitForLoadedResource(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public override IEnumerator WaitForLoadedResource()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public AssetBundle get_AB()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public AssetBundleElement get_AssetBundleElement()
    {
        if (x8 == 0) goto B6;
        return Result();

    B6:
        return Result();
    }

    public AssetLoader.LoadState get_AssetBundleLoadState()
    {
        return Result();
    }

    public AssetBundleResource get_AssetBundleResource()
    {
        return Result();
    }

    public override string get_AssetName()
    {
        return Result();
    }

    public string get_BundleName()
    {
        return Result();
    }

    public virtual bool get_HasAssetData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B5;
        if (w8 == 0) goto B6;

    B4:
        TailCall(UnityEngine.Object.op_Inequality);

    B5:
        if (w8 != 0) goto B4;

    B6:
        UnresolvedCall();
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public override AssetLoader.LoadState get_ResourceLoadState()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public float get_ResourceProgress()
    {
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.AsyncOperation.get_progress);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 34.
}
