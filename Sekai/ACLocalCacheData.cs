// Sekai.ACLocalCacheData
namespace Sekai;

class ACLocalCacheData
{
    public ACLocalCacheData()
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public static void DeleteCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    public static ACLocalCacheData LoadFromStorage()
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
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        PersistentDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 != 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);

    B11:
        UnresolvedCall();
        return Result();
    }

    public static void SaveToStorage(ACLocalCacheData data)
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

    public long get_LastSNCAt()
    {
        return Result();
    }

    public void set_LastSNCAt(long value)
    {
        return;
    }

}
