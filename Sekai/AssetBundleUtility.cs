// Sekai.AssetBundleUtility
namespace Sekai;

class AssetBundleUtility
{
    static AssetBundleUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Threading.SemaphoreSlim>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    private static void AddDownloadBundleName(string bundleName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void DownLoadAssetBundle(List<string> bundleNameList, Action callback)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        AssetBundleManager.InitBundleListDownloadInfo(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        if (x23 == 0) goto B8;
        TailCall(Sekai.AssetBundleManager.StartBundleListDownload);

    B12:
        TailCall(CP.SystemUtility.SafeCallback);

    B8:
        UnresolvedCall();
    }

    private static UniTask DownloadAssetBundleAsync(string bundleName, CancellationToken cancellationToken)
    {
        // Async MoveNext: 3076 bytes, 172 blocks, 69 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.AssetBundleManager.CheckNeedsDownload x1
        // Async call: Sekai.AssetBundleUtility.RemoveDownloadBundleName x1
        // Async call: Sekai.AssetManager.AbortDownload x1
        // Async call: Sekai.AssetManager.DownloadAssetBundle x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add x1
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains x1
        // Async call: System.Exception..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.OperationCanceledException..ctor x1
        // Async call: System.String.Concat x2
        // Generated implementations: 3, 3124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void EditorOverrideShader(GameObject obj)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x8 == 0) goto B8;

    B3:
        if (w8 == 0) goto B11;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B26;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B8:
        Mysekai.MysekaiGraphicsConfigLoader.LoadFromResource(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMaterialBuilder>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B12:
        if (x19 == 0) goto B27;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;

    B30:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        goto B21;

    B20:
        UnityEngine.Object.op_Inequality(/* … */);
        // cmp x25, x8
        if (ArmCondition.GE) goto B31;

    B21:
        if (w8 != 0) goto B20;
        UnresolvedCall();
        goto B20;

    B31:
        // cmp w21, w8
        if (ArmCondition.HS) goto B28;
        if (x0 == 0) goto B27;
        UnityEngine.Renderer.set_sharedMaterials(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B30;

    B26:
        return;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    public static void EditorOverrideShader(Material material)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Material.renderQueue;
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B3;
        _ = UnityEngine.Object.name;
        UnityEngine.Shader.Find(/* … */);
        UnityEngine.Material.set_shader(/* … */);
        TailCall(UnityEngine.Material.set_renderQueue);

    B3:
        UnresolvedCall();
    }

    public static void EditorOverrideShader(UIParticle uiParticle)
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
        if (x19 == 0) goto B22;
        if (w8 == 0) goto B64;
        if (x1 != 0) goto B66;
        goto B7;

    B64:
        UnresolvedCall();
        if (x1 != 0) goto B66;

    B7:
        if (w9 != 0) goto B65;
        UnresolvedCall();

    B65:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B66:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B71;
        if (x1 == 0) goto B72;

    B68:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B22;

    B69:
        if (x9 == 0) goto B70;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B15;

    B70:
        UnresolvedCall();
        goto B74;

    B71:
        UnresolvedCall();
        if (x1 != 0) goto B68;

    B72:
        if (w9 != 0) goto B73;
        UnresolvedCall();

    B73:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B69;

    B22:
        UnresolvedCall();

    B23:

    B74:
        CallIndirect(x9);
        goto B27;

    B25:
        UnresolvedCall();

    B26:
        CallIndirect(x8);

    B27:
        if (x19 == 0) goto B52;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if (x19 == 0) goto B53;
        if (x9 == 0) goto B25;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;
        goto B25;

    B41:
        goto B26;

    B42:
        if (x20 == 0) goto B50;

    B43:
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        goto B49;

    B48:

    B49:
        CallIndirect(x8);

    B50:
        if (x19 != 0) goto B55;
        return;

    B52:
        UnresolvedCall();
        goto B54;

    B53:
        UnresolvedCall();

    B54:

    B55:
        UnresolvedCall();
        goto B75;
        goto B75;
        goto B75;

    B75:
        // cmp w1, #1
        if (ArmCondition.NE) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B43;
        goto B50;

    B77:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void EditorOverrideShaderUI(GameObject obj)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B19;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B6:
        if (x19 == 0) goto B20;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B11;

    B22:
        // cmp w21, w8
        if (ArmCondition.GE) goto B19;

    B11:
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (w9 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;
        goto B26;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B26:
        // cmp w21, w8
        if (ArmCondition.HS) goto B21;
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        goto B22;

    B19:
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public static void EditorOverrideUIParticleShader(GameObject target)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (x19 == 0) goto B9;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B9;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    Il2CppObject* Sekai_AssetBundleUtility__LoadAsset_object_ (System_String_o* bundleName, System_String_o* resourceName, bool disposeAssetBundle, const MethodInfo_4648A4C* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B9;
        UnresolvedCall();
        CallIndirect(x8);
        if (w20 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        AssetManager.DisposeImmediate(/* … */);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    System_Object_array* Sekai_AssetBundleUtility__LoadAsset_object_ (System_String_o* bundleName, System_String_array* resourceNames, const MethodInfo_46488D0* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        AssetManager.LoadAssetBundle(/* … */);
        if (x20 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        if (x21 == 0) goto B15;
        if (x22 == 0) goto B16;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp x26, x8
        if (ArmCondition.HS) goto B14;
        UnresolvedCall();
        // cmp x26, x8
        if (ArmCondition.LT) goto B11;

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallIndirect(x8);
        UnresolvedCall();
    }

    private static AssetBundleLoader LoadAssetBundle(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B8;
        return Result();

    B6:
        UnresolvedCall();
        goto B21;

    B7:
        UnresolvedCall();
        goto B21;

    B8:
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B21;
        goto B15;
        goto B15;
        goto B15;
        goto B15;
        goto B15;
        goto B15;

    B15:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B20:
        UnresolvedCall();
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static T[] LoadAssets<T>(string bundleName, bool disposeAssetBundle = false)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B19;
        // cmp w8, #2
        if (ArmCondition.NE) goto B12;

    B7:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnityEngine.AssetBundle.LoadAllAssets<object>(/* … */);
        if (w20 != 0) goto B20;

    B18:
        return Result();

    B19:
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.EQ) goto B7;

    B12:
        if (w20 == 0) goto B18;

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        AssetManager.DisposeImmediate(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    public static GameObject LoadGameObject(string bundleName, string resourceName, bool disposeAssetBundle = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();
        CallIndirect(x8);
        if (w20 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        AssetManager.ForceDispose(/* … */);

    B11:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static GameObject LoadGameObject(string bundleName, string targetResourceName, string defaultResourceName, bool disposeAssetBundle = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B8;
        AssetBundleLoader.ExistsAsset(/* … */);
        UnresolvedCall();
        // cmp w24, #0
        CallIndirect(x8);
        if (w20 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        AssetManager.ForceDispose(/* … */);

    B12:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static Sprite LoadMultipleSprite(string bundleName, string resourceName, string spriteName, bool disposeAssetBundle = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B8;
        AssetBundleLoader.LoadResourceMultipleSprite(/* … */);
        if (w20 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        AssetManager.DisposeImmediate(/* … */);

    B12:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static UniTask<T> LoadOrDownloadAssetAsync<T>(string bundleName, string assetName, bool disposeAssetBundle = false, CancellationToken ct)
    {
        if (x8 != 0) goto B2;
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
        return Result();
    }

    public static UniTask<T> LoadOrDownloadAsset_Old<T>(string bundleName, string resourceName, bool disposeAssetBundle = false, CancellationToken ct)
    {
        if (x8 != 0) goto B2;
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
        return Result();
    }

    public static UniTask<AssetBundleLoader> LoadOrDownloadAsync(string bundleName, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1760 bytes, 102 blocks, 38 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.AssetBundleUtility.LoadAssetBundle x1
        // Async call: System.Threading.SemaphoreSlim.Release x1
        // Async call: System.Threading.SemaphoreSlim.WaitAsync x1
        // Generated implementations: 2, 1852 bytes total.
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
        return Result();
    }

    public static UniTask<GameObject> LoadOrDownloadGameObjectAsync(string bundleName, string assetName, bool disposeAssetBundle = false, CancellationToken ct)
    {
        // Async MoveNext: 972 bytes, 36 blocks, 11 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAssetAsync<object> x1
        // Generated implementations: 2, 1064 bytes total.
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

    public static UniTask<GameObject> LoadOrDownloadGameObject_Old(string bundleName, string resourceName, bool disposeAssetBundle = false)
    {
        // Async MoveNext: 756 bytes, 24 blocks, 8 conditional branches.
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<object> x1
        // Generated implementations: 2, 848 bytes total.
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
        return Result();
    }

    public static UniTask<AssetBundleLoader> LoadOrDownload_Old(string bundleName, CancellationToken cancellationToken)
    {
        // Async MoveNext: 4448 bytes, 292 blocks, 109 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.AssetBundleManager.CheckNeedsDownload x1
        // Async call: Sekai.AssetBundleUtility.RemoveDownloadBundleName x4
        // Async call: Sekai.AssetManager.DownloadAssetBundle x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add x2
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.OperationCanceledException..ctor x3
        // Async call: System.String.Concat x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 5, 4952 bytes total.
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
        return Result();
    }

    private static void OnDownloadError(AssetBundleManager.DownloadInfo info)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Debug.Log);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Debug.Log);
    }

    private static void OnDownloadProgress(AssetBundleManager.DownloadInfo info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        UnresolvedCall();
        if (w9 == 0) goto B9;
        UnityEngine.Debug.Log(/* … */);
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Debug.Log(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private static void RemoveDownloadBundleName(string bundleName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B12;

    B6:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B12;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public static void UnloadAssetBundle(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.AssetManager.Dispose);

    B4:
        UnresolvedCall();
    }

    private static UniTask WaitForDownloadCompletionAsync(string bundleName, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1604 bytes, 82 blocks, 31 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Exception..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.OperationCanceledException..ctor x1
        // Async call: System.String.Concat x2
        // Generated implementations: 3, 1788 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    // Generated implementations without a unique parent method: 9.
}
