// Sekai.EventMissionCellViewData
namespace Sekai;

class EventMissionCellViewData
{
    public EventMissionCellViewData()
    {
        TailCall(System.Object..ctor);
    }

    public EventMissionCellViewData(bool isVersion2, MasterEventMissionModel eventMissionModel, MasterEventMissionSelectableRewardModel[] selectableRewardModels, UserEventMission userMissionData, UserMissionStatus userMissionStatusData)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public bool get_IsVersion2()
    {
        return Result();
    }

    public MasterEventMissionModel get_MasterEventMissionModel()
    {
        return Result();
    }

    public MasterEventMissionSelectableRewardModel[] get_SelectableRewardModels()
    {
        return Result();
    }

    public UserEventMission get_UserMissionData()
    {
        return Result();
    }

    public UserMissionStatus get_UserMissionStatusData()
    {
        return Result();
    }

}
