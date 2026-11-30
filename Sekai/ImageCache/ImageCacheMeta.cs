// Sekai.ImageCache.ImageCacheMeta
namespace Sekai.ImageCache;

class ImageCacheMeta
{
    public ImageCacheMeta()
    {
        TailCall(System.Object..ctor);
    }

    public bool HasExpired()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.DateTime.Today;
        System.DateTime.Subtract(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = System.TimeSpan.Days;
        return Result();
    }

    public string get_AssetName()
    {
        return Result();
    }

    public DateTime get_ExpiredDate()
    {
        return Result();
    }

    public void set_AssetName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_ExpiredDate(DateTime value)
    {
        return;
    }

}
