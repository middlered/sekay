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
        if (w8 == 0) goto B20;

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B3:
        if (w8 == 0) goto B13;

    B4:
        if (x0 == 0) goto B6;
        LruAssetCache<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B6:
        UnresolvedCall();
        CallConstructor<LruAssetCacheDownload<object>>(/* … */);
        if (w8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B7:
        if (w8 == 0) goto B16;

    B19:
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B13:
        UnresolvedCall();
        goto B4;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B16:
        UnresolvedCall();
        goto B19;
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
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Unresolved);
    }

}
