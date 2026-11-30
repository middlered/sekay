// Sekai.ThumbnailTextureFactory
namespace Sekai;

class ThumbnailTextureFactory
{
    public ThumbnailTextureFactory()
    {
        TailCall(System.Object..ctor);
    }

    public static IEnumerator GetCacheOrDownloadThumbnailTexture(string cacheDirectoryPath, string imagePath, string accessUrlPrefix, Action<Texture2D> callback)
    {
        // Generated implementations: 7, 3260 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
