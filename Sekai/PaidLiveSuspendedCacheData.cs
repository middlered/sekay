// Sekai.PaidLiveSuspendedCacheData
namespace Sekai;

class PaidLiveSuspendedCacheData
{
    public PaidLiveSuspendedCacheData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public static void DeleteCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    public static PaidLiveSuspendedData GetData(int masterStreamingLiveArchiveId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        PaidLiveSuspendedCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B8;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static PaidLiveSuspendedCacheData LoadFromStorage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B3;

    B11:
        return Result();

    B3:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        PersistentDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 != 0) goto B11;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void RemoveData(int masterStreamingLiveArchiveId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        PaidLiveSuspendedCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B12:
        UnresolvedCall();
    }

    public static void SaveToStorage(PaidLiveSuspendedCacheData data)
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

    public static void SetData(PaidLiveSuspendedData data, int masterStreamingLiveArchiveId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        PaidLiveSuspendedCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w8 == 0) goto B8;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B8:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B14:
        UnresolvedCall();
    }

    public Dictionary<int, PaidLiveSuspendedData> get_paidLiveSuspendedData()
    {
        return Result();
    }

    public void set_paidLiveSuspendedData(Dictionary<int, PaidLiveSuspendedData> value)
    {
        TailCall(Unresolved);
    }

}
