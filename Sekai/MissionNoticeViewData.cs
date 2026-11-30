// Sekai.MissionNoticeViewData
namespace Sekai;

class MissionNoticeViewData
{
    public MissionNoticeViewData()
    {
        TailCall(System.Object..ctor);
    }

    public bool get_IsExMission()
    {
        return Result();
    }

    public string get_Message()
    {
        return Result();
    }

    public MissionType get_MissionType()
    {
        return Result();
    }

    public void set_IsExMission(bool value)
    {
        return;
    }

    public void set_Message(string value)
    {
        TailCall(Unresolved);
    }

    public void set_MissionType(MissionType value)
    {
        return;
    }

}
