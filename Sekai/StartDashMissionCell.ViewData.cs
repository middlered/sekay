// Sekai.StartDashMissionCell.ViewData
namespace Sekai;

class StartDashMissionCell.ViewData
{
    public ViewData()
    {
        TailCall(System.Object..ctor);
    }

    public MasterNormalMission get_MasterMissionData()
    {
        return Result();
    }

    public UserNormalMission get_UserMissionData()
    {
        return Result();
    }

    public UserMissionStatus get_UserMissionStatusData()
    {
        return Result();
    }

    public void set_MasterMissionData(MasterNormalMission value)
    {
        TailCall(Unresolved);
    }

    public void set_UserMissionData(UserNormalMission value)
    {
        TailCall(Unresolved);
    }

    public void set_UserMissionStatusData(UserMissionStatus value)
    {
        TailCall(Unresolved);
    }

}
