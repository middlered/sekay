// Sekai.Multiplay.VirtualLiveStorageCache
namespace Sekai.Multiplay;

class VirtualLiveStorageCache
{
    public VirtualLiveStorageCache()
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

    public long get_AcccessTime()
    {
        return Result();
    }

    public VirtualLivePlayerProperty.JoinRoute get_JoinRoute()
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

    public void set_JoinRoute(VirtualLivePlayerProperty.JoinRoute value)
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
