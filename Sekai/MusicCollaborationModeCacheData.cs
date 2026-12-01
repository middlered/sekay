// Sekai.MusicCollaborationModeCacheData
namespace Sekai;

class MusicCollaborationModeCacheData
{
    public MusicCollaborationModeCacheData()
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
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

    public static MusicCollaborationModeCacheData LoadFromStorage()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B9;

    B7:
        PersistentDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B6;

    B8:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B9:
        UnresolvedCall();
        PersistentDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B8;

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public static void SaveToStorage(MusicCollaborationModeCacheData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.PersistentDataUtility.Save<__Il2CppFullySharedGenericType>);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.PersistentDataUtility.Save<__Il2CppFullySharedGenericType>);
    }

}
