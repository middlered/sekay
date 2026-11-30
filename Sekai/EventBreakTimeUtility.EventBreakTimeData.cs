// Sekai.EventBreakTimeUtility.EventBreakTimeData
namespace Sekai;

class EventBreakTimeUtility.EventBreakTimeData
{
    public EventBreakTimeData()
    {
        TailCall(System.Object..ctor);
    }

    public MasterEventBreakTime get_MasterBreakTime()
    {
        return Result();
    }

    public UserEventBreakTime get_UserBreakTime()
    {
        return Result();
    }

    public void set_MasterBreakTime(MasterEventBreakTime value)
    {
        TailCall(Unresolved);
    }

    public void set_UserBreakTime(UserEventBreakTime value)
    {
        TailCall(Unresolved);
    }

}
