// Sekai.Sandbox.EditorCore.EditorAssetBundleLoader
namespace Sekai.Sandbox.EditorCore;

class EditorAssetBundleLoader
{
    public EditorAssetBundleLoader()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public bool ExistsBundleFile(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B6;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool ExistsDependencies(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
        goto B27;

    B13:
        UnresolvedCall();
        goto B27;

    B14:
        UnresolvedCall();
        goto B27;

    B15:
        UnresolvedCall();
        goto B27;
        goto B21;
        goto B21;
        goto B21;
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B26:
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
    }

    public string[] GetDependencies(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B9;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private string GetStorageAssetBundleName(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = UnityEngine.Application.streamingAssetsPath;
        System.String.Concat(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B9;

    B11:
        System.String.Format(/* … */);
        return Result();

    B19:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B11;

    B9:
        System.String.Format(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    public void Init()
    {
        TailCall(Sekai.Sandbox.EditorCore.EditorAssetBundleLoader.LoadClientAssetBundleInfo);
    }

    public AssetBundleResource LoadAssetBundle(string bundleName, uint readBufferSize = 65536)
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
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        Sandbox.EditorCore.EditorAssetBundleLoader.GetStorageAssetBundleName(/* … */);
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B51;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B51;
        if ((w8 & (1UL << 0)) == 0) goto B33;
        UnityEngine.AssetBundle.LoadFromFile(/* … */);
        goto B34;

    B10:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        goto B44;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B22:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B24:
        if (w8 == 0) goto B48;

    B25:
        if ((w8 & (1UL << 0)) == 0) goto B49;

    B26:
        if (w8 == 0) goto B50;

    B27:
        CP.LogUtility.LogError(/* … */);
        goto B44;

    B33:
        UnresolvedCall();
        CallConstructor<System.IO.FileStream>(/* … */);
        UnresolvedCall();
        CallConstructor<AssetBundleStream>(/* … */);
        UnityEngine.AssetBundle.LoadFromStream(/* … */);

    B34:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B56;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B57;

    B38:
        if (x8 == 0) goto B58;
        if ((w8 & (1UL << 0)) == 0) goto B59;

    B40:
        if (w8 == 0) goto B60;

    B41:
        if ((w8 & (1UL << 0)) == 0) goto B61;

    B42:
        if (w8 == 0) goto B62;

    B54:
        CP.LogUtility.LogError(/* … */);
        Sandbox.EditorCore.AssetBundleResource.Unload(/* … */);

    B44:

    B55:
        return Result();

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B49:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B50:
        UnresolvedCall();
        goto B27;

    B56:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B38;

    B57:
        goto B55;

    B58:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B59:
        UnresolvedCall();
        if (w8 != 0) goto B41;

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B42;

    B61:
        UnresolvedCall();
        if (w8 != 0) goto B54;

    B62:
        UnresolvedCall();
        goto B54;

    B51:
        UnresolvedCall();
    }

    private void LoadClientAssetBundleInfo()
    {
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
        _ = UnityEngine.Application.persistentDataPath;
        System.String.Concat(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.IO.Path.Combine(/* … */);
        System.IO.File.Exists(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        CP.FileUtility.ReadAllBytes(/* … */);
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B8:
        return;

    B9:
        UnresolvedCall();
        CallConstructor<AssetBundleInfo>(/* … */);
        UnresolvedCall();
        goto B8;
        goto B13;
        goto B13;
        goto B13;

    B13:
        // cmp w1, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<AssetBundleInfo>(/* … */);
        UnresolvedCall();
        return;

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

}
