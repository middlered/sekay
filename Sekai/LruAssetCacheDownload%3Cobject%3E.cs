// Sekai.LruAssetCacheDownload<object>
namespace Sekai;

class LruAssetCacheDownload<object>
{
    public LruAssetCacheDownload(int maxCachedAssetCount, string logName)
    {
        TailCall(Sekai.LruAssetCache<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor);
    }

    protected override UniTask<TAsset> LoadAsync(ValueTuple<string, string> key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override UniTask UnloadAsync(ValueTuple<string, string> key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AssetManager.Dispose(/* … */);
        if (w8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

}
