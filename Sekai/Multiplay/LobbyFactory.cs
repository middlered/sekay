// Sekai.Multiplay.LobbyFactory
namespace Sekai.Multiplay;

class LobbyFactory
{
    public LobbyFactory()
    {
        TailCall(System.Object..ctor);
    }

    public static UniTask<VirtualLiveLobbyFieldViewBase> CreateAsync(string bundleName, Transform parent, CancellationToken token)
    {
        // Async MoveNext: 1172 bytes, 52 blocks, 15 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetBundleManager.ExistsBundleFile x1
        // Async call: Sekai.AssetBundleNames.GetVirtualLiveLobbyBundleName x2
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadGameObject_Old x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Object.Instantiate<object> x1
        // Generated implementations: 2, 1264 bytes total.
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
        return Result();
    }

    public static UniTask<LobbyFieldView> CreateSvlLobbyAsync(MasterVirtualLive masterVirtualLive, Transform parent, CancellationToken token)
    {
        // Async MoveNext: 1004 bytes, 44 blocks, 13 conditional branches.
        // Async call: Sekai.AssetBundleNames.GetSuperVirtualLiveLobbyBundleName x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadGameObject_Old x1
        // Async call: Sekai.Multiplay.LobbyFactory.GetLobbyAssetBundleNameFrom x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Object.Instantiate<object> x1
        // Generated implementations: 2, 1096 bytes total.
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
        return Result();
    }

    private static string GetLobbyAssetBundleNameFrom(MasterVirtualLive masterVirtualLive)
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
        if (x20 == 0) goto B31;
        if (x8 == 0) goto B31;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x8 == 0) goto B31;
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        AssetBundleNames.GetSuperVirtualLiveLobbyBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if (w0 == 0) goto B16;
        if (x8 == 0) goto B31;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        AssetBundleNames.GetSuperVirtualLiveLobbyBundleName(/* … */);
        if (x20 == 0) goto B31;
        AssetBundleManager.ExistsBundleFile(/* … */);
        // cmp w0, #0
        return Result();

    B16:
        UnresolvedCall();
        if (x8 == 0) goto B31;
        UnresolvedCall();
        if (x8 == 0) goto B31;
        System.String.Format(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B20:
        if (w8 == 0) goto B29;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        CP.LogUtility.LogError(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B14;
        goto B13;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B31:
        UnresolvedCall();
    }

    public static void UnloadSvlLobby(MasterVirtualLive masterVirtualLive)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        Multiplay.LobbyFactory.GetLobbyAssetBundleNameFrom(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetSuperVirtualLiveLobbyBundleName(/* … */);
        if (x19 == 0) goto B6;
        TailCall(Sekai.AssetManager.Dispose);

    B6:
        UnresolvedCall();
    }

}
