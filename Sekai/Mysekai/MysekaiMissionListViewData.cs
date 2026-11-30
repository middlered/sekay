// Sekai.Mysekai.MysekaiMissionListViewData
namespace Sekai.Mysekai;

class MysekaiMissionListViewData
{
    public MysekaiMissionListViewData(MasterMysekaiNormalMissionSheet masterSheet, MysekaiMissionViewData completeMissionData, List<MysekaiMissionViewData> missionDataList)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public MysekaiMissionViewData get_CompleteMissionData()
    {
        return Result();
    }

    public MasterMysekaiNormalMissionSheet get_MasterMissionSheet()
    {
        return Result();
    }

    public List<MysekaiMissionViewData> get_MissionDataList()
    {
        return Result();
    }

    private void set_CompleteMissionData(MysekaiMissionViewData value)
    {
        TailCall(Unresolved);
    }

    private void set_MasterMissionSheet(MasterMysekaiNormalMissionSheet value)
    {
        TailCall(Unresolved);
    }

    private void set_MissionDataList(List<MysekaiMissionViewData> value)
    {
        TailCall(Unresolved);
    }

}
