// Sekai.LruAssetCache
namespace Sekai;

class LruAssetCache
{
    static LruAssetCache()
    {
        TailCall(Sekai.LruAssetCache.InitializeAll);
    }

    public static void InitializeAll()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B2:
        if (w8 == 0) goto B12;

    B3:
        if (w8 == 0) goto B13;

    B4:
        if (x0 == 0) goto B6;
        LruAssetCache<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B6:
        UnresolvedCall();
        CallConstructor<LruAssetCacheDownload<object>>(/* … */);
        if (w8 == 0) goto B14;
        if (w8 == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B13:
        UnresolvedCall();
        goto B4;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        goto B9;
    }

    public static LruAssetCacheGeneral<Object> get_MusicJacket()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    private static void set_MusicJacket(LruAssetCacheGeneral<Object> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Unresolved);
    }

}
