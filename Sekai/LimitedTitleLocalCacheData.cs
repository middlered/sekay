// Sekai.LimitedTitleLocalCacheData
namespace Sekai;

class LimitedTitleLocalCacheData
{
    public LimitedTitleLocalCacheData()
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public static void DeleteCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    public static LimitedTitleLocalCacheData LoadFromStorage()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x0 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B2;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        PersistentDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();

    B9:
        UnresolvedCall();
        return Result();
    }

    public static void SaveToStorage(LimitedTitleLocalCacheData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    public List<MasterLimitedTitleScreen> get_limitedTitles()
    {
        return Result();
    }

    public void set_limitedTitles(List<MasterLimitedTitleScreen> value)
    {
        TailCall(Unresolved);
    }

}
