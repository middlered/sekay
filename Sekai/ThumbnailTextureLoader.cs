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
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B9:
        _ = EnvironmentConfig.SekaiGameAPIDomain;
        if (w9 == 0) goto B13;

    B10:
        TailCall(System.IO.Path.Combine);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B12:
        UnresolvedCall();
        _ = EnvironmentConfig.SekaiGameAPIDomain;
        if (w9 != 0) goto B10;

    B13:
        UnresolvedCall();
        goto B10;
    }

    private UniTask<Texture2D> DownloadThumbnailTextureAsync(CancellationToken token)
    {
        // Async MoveNext: 2140 bytes, 125 blocks, 49 conditional branches.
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
        // Generated implementations: 2, 2232 bytes total.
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

    public UniTask<Texture2D> ExecuteAsync(CancellationToken token)
    {
        // Async MoveNext: 696 bytes, 25 blocks, 8 conditional branches.
        // Async call: Sekai.ThumbnailTextureLoader.DownloadThumbnailTextureAsync x1
        // Generated implementations: 2, 788 bytes total.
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

}
