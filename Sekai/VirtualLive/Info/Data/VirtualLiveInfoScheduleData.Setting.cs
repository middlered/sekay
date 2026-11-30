// Sekai.VirtualLive.Info.Data.VirtualLiveInfoScheduleData.Setting
namespace Sekai.VirtualLive.Info.Data;

class VirtualLiveInfoScheduleData.Setting
{
    public MasterVirtualLiveBeginnerSchedule get_BeginnerSchedule()
    {
        return Result();
    }

    public int get_BeginnerScheduleIndex()
    {
        return Result();
    }

    public MasterVirtualLiveSchedule get_Schedule()
    {
        return Result();
    }

    public string get_ScheduleDay()
    {
        return Result();
    }

    public LiveScheduleStatus get_ScheduleStatus()
    {
        return Result();
    }

    public long get_StartAt()
    {
        return Result();
    }

    public void set_BeginnerSchedule(MasterVirtualLiveBeginnerSchedule value)
    {
        TailCall(Unresolved);
    }

    public void set_BeginnerScheduleIndex(int value)
    {
        return;
    }

    public void set_Schedule(MasterVirtualLiveSchedule value)
    {
        TailCall(Unresolved);
    }

    public void set_ScheduleDay(string value)
    {
        TailCall(Unresolved);
    }

    public void set_ScheduleStatus(LiveScheduleStatus value)
    {
        return;
    }

    public void set_StartAt(long value)
    {
        return;
    }

}
