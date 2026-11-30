// Sekai.StreamingLiveLocalCacheData
namespace Sekai;

class StreamingLiveLocalCacheData
{
    public StreamingLiveLocalCacheData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public static void DeleteCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

    public static StreamingLiveLocalCacheData LoadFromStorage()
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
        if (x19 != 0) goto B8;
        UnresolvedCall();
        CallConstructor<StreamingLiveLocalCacheData>(/* … */);

    B8:
        UnresolvedCall();
        return Result();
    }

    public static void SaveToStorage(StreamingLiveLocalCacheData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    public List<int> get_EnterCutsceneReadIds()
    {
        return Result();
    }

    public List<int> get_ExitCutsceneReadIds()
    {
        return Result();
    }

    public void set_EnterCutsceneReadIds(List<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_ExitCutsceneReadIds(List<int> value)
    {
        TailCall(Unresolved);
    }

}
