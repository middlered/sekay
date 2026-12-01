// Sekai.Core.Streaming.MovieMaterialManager
namespace Sekai.Core.Streaming;

class MovieMaterialManager
{
    static MovieMaterialManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public MovieMaterialManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void BindMovieMaterialPlayer(Action<int, MovieMaterialPlayer> binder)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        if (x19 == 0) goto B8;

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallIndirect(x8);
        if (x0 != 0) goto B5;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    private string Copy(MovieType movieType, string bundleName)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        if (x21 == 0) goto B92;
        if (x0 == 0) goto B27;
        if (w8 == 0) goto B27;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = UnityEngine.Application.temporaryCachePath;
        if (x22 == 0) goto B92;
        if (w8 == 0) goto B91;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B91;
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B92;
        System.String.ToLower(/* … */);
        // cmp w8, #2
        if (ArmCondition.LS) goto B91;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B91;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B91;
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.LS) goto B91;
        UnresolvedCall();
        if (x24 == 0) goto B92;
        // cmp w8, #6
        if (ArmCondition.LS) goto B91;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (w8 == 0) goto B30;
        System.IO.Path.GetDirectoryName(/* … */);
        System.IO.Directory.Exists(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;

    B24:
        System.IO.File.Exists(/* … */);
        if (w0 != 0) goto B34;

    B25:
        if (x21 != 0) goto B38;
        goto B92;

    B27:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B92;
        AssetManager.DisposeImmediate(/* … */);

    B29:
        return Result();

    B30:
        UnresolvedCall();
        System.IO.Path.GetDirectoryName(/* … */);
        System.IO.Directory.Exists(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        System.IO.Path.GetDirectoryName(/* … */);
        System.IO.Directory.CreateDirectory(/* … */);
        System.IO.File.Exists(/* … */);
        if (w0 == 0) goto B25;

    B34:
        UnresolvedCall();
        CallConstructor<System.IO.FileInfo>(/* … */);
        if (x22 == 0) goto B92;
        _ = System.IO.FileInfo.Length;
        // cmp x0, x8
        if (ArmCondition.NE) goto B37;
        goto B88;

    B37:
        System.IO.File.Delete(/* … */);
        if (x21 == 0) goto B92;

    B38:
        // cmp w8, #1
        if (ArmCondition.LT) goto B87;
        goto B41;

    B40:
        CP.LogUtility.LogError(/* … */);
        // cmp w22, w8
        if (ArmCondition.GE) goto B87;

    B41:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B92;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 == 0) goto B61;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B62;

    B46:
        UnresolvedCall();
        if (x0 == 0) goto B92;
        if (w8 == 0) goto B91;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B91;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B91;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B91;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B91;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B92;
        // cmp w9, #5
        if (ArmCondition.LS) goto B91;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (x8 == 0) goto B70;
        if ((w8 & (1UL << 0)) == 0) goto B71;

    B56:
        if (w8 == 0) goto B72;

    B57:
        if ((w8 & (1UL << 0)) != 0) goto B59;

    B58:
        UnresolvedCall();

    B59:
        if (w8 != 0) goto B40;
        UnresolvedCall();
        goto B40;

    B61:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B46;

    B62:
        if (x23 == 0) goto B92;
        _ = UnityEngine.TextAsset.bytes;
        UnresolvedCall();
        CallConstructor<System.IO.FileStream>(/* … */);
        // cmp x24, #0
        // ccmp x25, #0, #4, ne
        if (ArmCondition.EQ) goto B83;
        CallIndirect(x9);
        if (x25 == 0) goto B76;

    B65:
        if (x9 == 0) goto B69;

    B67:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B74;
        if (ArmCondition.NE) goto B67;

    B69:
        UnresolvedCall();
        goto B75;

    B70:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B56;

    B71:
        UnresolvedCall();
        if (w8 != 0) goto B57;

    B72:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B58;
        goto B59;

    B74:

    B75:
        CallIndirect(x8);

    B76:
        if (x24 != 0) goto B93;
        // cmp w26, #0xb
        if (ArmCondition.EQ) goto B79;
        if (w26 != 0) goto B90;

    B79:
        if (w8 != 0) goto B81;
        UnresolvedCall();

    B81:
        UnityEngine.Object.DestroyImmediate(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B41;
        goto B87;

    B83:
        UnresolvedCall();
        goto B94;
        // cmp w1, #1
        if (ArmCondition.NE) goto B95;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 != 0) goto B65;
        goto B76;

    B87:

    B88:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B92;
        AssetManager.DisposeImmediate(/* … */);
        goto B29;

    B90:
        goto B29;

    B91:
        UnresolvedCall();

    B92:
        UnresolvedCall();

    B93:
        UnresolvedCall();

    B94:

    B95:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MovieMaterialManager Create(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Type.GetTypeFromHandle(/* … */);
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B7:
        if (w8 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B12;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        UnityEngine.Transform.SetParent(/* … */);
        return Result();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

    public MovieMaterialPlayer GetBindMovieMaterialPlayer(string streamName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B8;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x0 != 0) goto B4;

    B8:
        UnresolvedCall();

    B9:

    B10:
        return Result();
    }

    public string GetPath(MovieType movieType, string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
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
        if ((w0 & (1UL << 0)) == 0) goto B10;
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

    public void PreLoadAsset(StreamingLiveData.VideoData videoData)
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
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B6:
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B30;
        // cmp w9, #2
        if (ArmCondition.NE) goto B31;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        AssetBundleNames.Get2DModeSekaiMVAssetBundleName(/* … */);
        if (x0 != 0) goto B22;
        goto B26;

    B30:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        AssetBundleNames.Get2DModeOriginalMVAssetBundleName(/* … */);
        if (x0 != 0) goto B22;
        goto B26;

    B31:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        AssetBundleNames.GetStreamingLiveVideoName(/* … */);
        if (x0 == 0) goto B26;

    B22:
        System.String.ToLower(/* … */);
        Core.Streaming.MovieMaterialManager.Copy(/* … */);
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    public void PreLoadAssets(StreamingLiveData.VideoData[] videoDatas)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Resources.UnloadUnusedAssets(/* … */);
        if (x19 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B6;

    B5:
        // cmp x21, x8
        if (ArmCondition.GE) goto B11;

    B6:
        Core.Streaming.MovieMaterialManager.PreLoadAsset(/* … */);
        if (w8 == 0) goto B9;
        if (w8 != 0) goto B5;
        goto B10;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B10:
        UnityEngine.Resources.UnloadUnusedAssets(/* … */);
        goto B5;

    B11:
        UnityEngine.Resources.UnloadUnusedAssets(/* … */);
        TailCall(CP.SystemUtility.GCCollect);

    B12:
        UnresolvedCall();
    }

    public void Release()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
    }

    public void Setup(int parallelPlaybackCount, Shader shader)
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
        if (x8 == 0) goto B29;
        // cmp w24, w19
        if (ArmCondition.GE) goto B10;

    B30:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x23 == 0) goto B29;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x23 == 0) goto B29;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B29;
        UnresolvedCall();
        // cmp w19, w24
        if (ArmCondition.NE) goto B30;

    B10:
        // cmp w19, #1
        if (ArmCondition.LT) goto B17;

    B12:
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x24 == 0) goto B29;
        Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.Setup(/* … */);
        _ = UnityEngine.Component.transform;
        if (x24 == 0) goto B29;
        Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.Setup(/* … */);
        // cmp w19, w22
        if (ArmCondition.NE) goto B12;

    B17:
        if (x8 == 0) goto B29;
        // cmp w21, w19
        if (ArmCondition.LT) goto B28;

    B20:
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B29;
        Core.Streaming.MovieMaterialPlayer.Release(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnityEngine.Object.Destroy(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        // cmp w21, w19
        if (ArmCondition.GE) goto B20;

    B28:
        return;

    B29:
        UnresolvedCall();
    }

}
