// Sekai.SuperVirtualLive.ConnectionStorageCache
namespace Sekai.SuperVirtualLive;

class ConnectionStorageCache
{
    public ConnectionStorageCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public static void Delete()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TemporaryCacheDataUtility.Delete<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    public static ConnectionStorageCache LoadFromStorage()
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
        TemporaryCacheDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B11;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();

    B11:
        UnresolvedCall();
        return Result();
    }

    public static void SaveToStorage(ConnectionStorageCache data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TemporaryCacheDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    public long get_AcccessTime()
    {
        return Result();
    }

    public static bool get_Exists()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.TemporaryCacheDataUtility.Exists<__Il2CppFullySharedGenericType>);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.TemporaryCacheDataUtility.Exists<__Il2CppFullySharedGenericType>);
    }

    public bool get_HasTicket()
    {
        return Result();
    }

    public PlayerPropertyConst.JoinRoute get_JoinRoute()
    {
        return Result();
    }

    public int get_PositionIndex()
    {
        return Result();
    }

    public string get_RoomName()
    {
        return Result();
    }

    public int get_VirtualLiveId()
    {
        return Result();
    }

    public int get_VirtualLiveScheduleId()
    {
        return Result();
    }

    public void set_AcccessTime(long value)
    {
        return;
    }

    public void set_HasTicket(bool value)
    {
        return;
    }

    public void set_JoinRoute(PlayerPropertyConst.JoinRoute value)
    {
        return;
    }

    public void set_PositionIndex(int value)
    {
        return;
    }

    public void set_RoomName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_VirtualLiveId(int value)
    {
        return;
    }

    public void set_VirtualLiveScheduleId(int value)
    {
        return;
    }

}
