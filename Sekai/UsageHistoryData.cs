// Sekai.UsageHistoryData
namespace Sekai;

class UsageHistoryData
{
    public UsageHistoryData()
    {
        TailCall(System.Object..ctor);
    }

    public static void DeleteCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    private void Initialize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (x8 == 0) goto B6;

    B2:
        if (x8 == 0) goto B7;

    B3:
        if (x8 == 0) goto B8;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B7:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B4;

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public static UsageHistoryData LoadFromStorage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 != 0) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        PersistentDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);

    B10:
        UnresolvedCall();
        if (x0 == 0) goto B9;

    B8:
        UsageHistoryData.Initialize(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public static void SaveToStorage(UsageHistoryData data)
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

    public List<UserStamp> get_CheerfulStampHistories()
    {
        return Result();
    }

    public List<UserStamp> get_StampHistories()
    {
        return Result();
    }

    public List<VirtualLiveHistory> get_VirtualLiveHistories()
    {
        return Result();
    }

    public void set_CheerfulStampHistories(List<UserStamp> value)
    {
        TailCall(Unresolved);
    }

    public void set_StampHistories(List<UserStamp> value)
    {
        TailCall(Unresolved);
    }

    public void set_VirtualLiveHistories(List<VirtualLiveHistory> value)
    {
        TailCall(Unresolved);
    }

}
