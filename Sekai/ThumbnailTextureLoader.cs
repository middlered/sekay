// Sekai.ThumbnailTextureLoader
namespace Sekai;

class ThumbnailTextureLoader
{
    public ThumbnailTextureLoader(string thumbnailPathPrefix, string thumbnailPath)
    {
        CallConstructor<System.Object>(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B3;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B4;
        UnresolvedCall();
        TailCall(Unresolved);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        goto B5;

    B4:
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private string BuildThumbnailAccessUrl()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = EnvironmentConfig.SekaiGameAPIDomain;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(System.IO.Path.Combine);
    }

    private UniTask<Texture2D> DownloadThumbnailTextureAsync(CancellationToken token)
    {
        // Async MoveNext: 2164 bytes, 127 blocks, 51 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: CP.UnityWebRequestClient..ctor x1
        // Async call: CP.UnityWebRequestClient.SendRequest x1
        // Async call: CP.UnityWebRequestClient.SetUpRequest x1
        // Async call: CP.UnityWebRequestClient.WaitForResponse x1
        // Async call: CP.UnityWebRequestClient.get_ResponseTexture x1
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask x1
        // Async call: Sekai.ThumbnailTextureLoader.BuildThumbnailAccessUrl x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add x1
        // Async call: System.String.Format x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: UnityEngine.Networking.DownloadHandlerTexture..ctor x1
        // Generated implementations: 2, 2256 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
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
        return Result();
    }

    public UniTask<Texture2D> ExecuteAsync(CancellationToken token)
    {
        // Async MoveNext: 692 bytes, 25 blocks, 8 conditional branches.
        // Async call: Sekai.ThumbnailTextureLoader.DownloadThumbnailTextureAsync x1
        // Generated implementations: 2, 784 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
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
        return Result();
    }

}
