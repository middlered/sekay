// Sekai.MusicCacheSettingDataModel
namespace Sekai;

class MusicCacheSettingDataModel
{
    public MusicCacheSettingDataModel()
    {
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        PersistentDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public MusicCacheNumType get_CacheNumType()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int[] get_CachedMusicIds()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        return Result();

    B5:
        TailCall(Unresolved);
    }

    public bool get_Exists()
    {
        // cmp x8, #0
        return Result();
    }

}
