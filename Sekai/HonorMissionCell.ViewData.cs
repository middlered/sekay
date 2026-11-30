// Sekai.HonorMissionCell.ViewData
namespace Sekai;

class HonorMissionCell.ViewData
{
    public ViewData()
    {
        TailCall(System.Object..ctor);
    }

    public MasterHonorMission get_MasterMissionData()
    {
        return Result();
    }

    public UserHonorMission get_UserMissionData()
    {
        return Result();
    }

    public UserMissionStatus get_UserMissionStatusData()
    {
        return Result();
    }

    public void set_MasterMissionData(MasterHonorMission value)
    {
        TailCall(Unresolved);
    }

    public void set_UserMissionData(UserHonorMission value)
    {
        TailCall(Unresolved);
    }

    public void set_UserMissionStatusData(UserMissionStatus value)
    {
        TailCall(Unresolved);
    }

}
