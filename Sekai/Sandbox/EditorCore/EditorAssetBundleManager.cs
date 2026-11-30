// Sekai.Sandbox.EditorCore.EditorAssetBundleManager
namespace Sekai.Sandbox.EditorCore;

class EditorAssetBundleManager
{
    static EditorAssetBundleManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public EditorAssetBundleManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public static void EditorOverrideShader(GameObject obj)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B26;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B6:
        if (x19 == 0) goto B27;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;

    B10:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;
        goto B15;

    B14:
        // cmp x25, x8
        if (ArmCondition.GE) goto B23;

    B15:
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;
        goto B19;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B19:
        // cmp x25, x8
        if (ArmCondition.HS) goto B28;
        if (x21 == 0) goto B27;
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Object.name;
        UnityEngine.Shader.Find(/* … */);
        UnityEngine.Material.set_shader(/* … */);
        goto B14;

    B23:
        // cmp w23, w8
        if (ArmCondition.HS) goto B28;
        if (x0 == 0) goto B27;
        UnityEngine.Renderer.set_sharedMaterials(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B10;

    B26:
        return;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    public bool ExistsBundleFile(string bundleName)
    {
        if (x20 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B7;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public void Init()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Sandbox.EditorCore.EditorAssetBundleLoader.LoadClientAssetBundleInfo);

    B2:
        UnresolvedCall();
    }

    public T LoadAsset<T>(string bundleName, string resourceName)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        Sandbox.EditorCore.EditorAssetBundleManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.AssetBundle.LoadAsset<object>);

    B5:
        UnresolvedCall();
    }

    public AssetBundleResource LoadAssetBundle(string bundleName, bool loadDependencies = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B33;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B32;

    B10:
        if (w21 == 0) goto B26;
        if (x0 == 0) goto B38;
        Sandbox.EditorCore.EditorAssetBundleLoader.ExistsDependencies(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if (x21 == 0) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();

    B16:
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B39;
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B34;
        if (x21 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;

    B25:
        Sandbox.EditorCore.EditorAssetBundleManager.LoadAssetBundle(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B25;

    B26:
        if (x0 == 0) goto B36;
        Sandbox.EditorCore.EditorAssetBundleLoader.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B32;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x0 == 0) goto B37;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B32:
        return Result();

    B33:
        UnresolvedCall();
        goto B58;

    B34:
        UnresolvedCall();
        goto B58;

    B35:
        UnresolvedCall();
        goto B58;

    B36:
        UnresolvedCall();
        goto B58;

    B37:
        UnresolvedCall();
        goto B58;

    B38:
        UnresolvedCall();
        goto B58;

    B39:
        UnresolvedCall();
        goto B58;

    B40:
        UnresolvedCall();
        goto B58;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;

    B54:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B57;
        UnresolvedCall();
        goto B32;

    B57:
        UnresolvedCall();
        UnresolvedCall();

    B58:
        UnresolvedCall();

    B59:
        UnresolvedCall();
        UnresolvedCall();
    }

    public GameObject LoadGameObject(string bundleName, string resourceName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Sandbox.EditorCore.EditorAssetBundleManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.AssetBundle.LoadAsset<object>);

    B5:
        UnresolvedCall();
    }

    public GameObject LoadGameObject(string bundleName, string targetResourceName, string defaultResourceName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Sandbox.EditorCore.EditorAssetBundleManager.LoadAssetBundle(/* … */);
        if (x22 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (x21 == 0) goto B14;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.AssetBundle.LoadAsset<object>);

    B11:
        if (x21 == 0) goto B14;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.AssetBundle.LoadAsset<object>);

    B14:
        UnresolvedCall();
    }

    public void UnloadAssetBundle(string bundleName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B13;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B14;
        Sandbox.EditorCore.AssetBundleResource.Unload(/* … */);
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void UnloadAssetBundleAll()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B22;

    B4:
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
        if (x0 == 0) goto B22;

    B6:
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B21;
        Sandbox.EditorCore.AssetBundleResource.Unload(/* … */);
        goto B8;

    B16:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
