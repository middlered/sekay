// Sekai.MusicCacheSettingData
namespace Sekai;

class MusicCacheSettingData
{
    public MusicCacheSettingData()
    {
        TailCall(System.Object..ctor);
    }

    public static void Delete()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.PersistentDataUtility.Delete<__Il2CppFullySharedGenericType>);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.PersistentDataUtility.Delete<__Il2CppFullySharedGenericType>);
    }

    public static MusicCacheSettingData LoadFromStorage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        PersistentDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public static void SaveToStorage(MusicCacheNumType cacheNumType, int[] cachedMusicIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.PersistentDataUtility.Save<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
    }

    public MusicCacheNumType get_CacheNumType()
    {
        return Result();
    }

    public int[] get_CachedMusicIds()
    {
        return Result();
    }

    public void set_CacheNumType(MusicCacheNumType value)
    {
        return;
    }

    public void set_CachedMusicIds(int[] value)
    {
        TailCall(Unresolved);
    }

}
