// Sekai.PostUserVirtualLiveStageLogAPI.Setting
namespace Sekai;

class PostUserVirtualLiveStageLogAPI.Setting
{
    public Setting()
    {
        TailCall(System.Object..ctor);
    }

    public VirtualLiveLogAccessType get_AccessType()
    {
        return Result();
    }

    public int get_LiveTicketId()
    {
        return Result();
    }

    public VirtualLiveLogPlatformType get_PlatformType()
    {
        return Result();
    }

    public string get_RoomId()
    {
        return Result();
    }

    public int get_ScheduleId()
    {
        return Result();
    }

    public string get_TransactionId()
    {
        return Result();
    }

    public int get_VirtualLiveId()
    {
        return Result();
    }

    public void set_AccessType(VirtualLiveLogAccessType value)
    {
        return;
    }

    public void set_LiveTicketId(int value)
    {
        return;
    }

    public void set_PlatformType(VirtualLiveLogPlatformType value)
    {
        return;
    }

    public void set_RoomId(string value)
    {
        TailCall(Unresolved);
    }

    public void set_ScheduleId(int value)
    {
        return;
    }

    public void set_TransactionId(string value)
    {
        TailCall(Unresolved);
    }

    public void set_VirtualLiveId(int value)
    {
        return;
    }

}
