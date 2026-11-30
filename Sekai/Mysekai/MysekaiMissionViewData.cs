// Sekai.Mysekai.MysekaiMissionViewData
namespace Sekai.Mysekai;

class MysekaiMissionViewData
{
    public MysekaiMissionViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<ApiData.MasterMysekaiNormalMission>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiNormalMission>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public MysekaiMissionViewData(MasterMysekaiNormalMission masterData, UserMysekaiNormalMission userData, List<MysekaiMissionRewardData> rewards)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B3;
        if (x20 == 0) goto B3;
        // cmp w8, #2
        return Result();

    B3:
        UnresolvedCall();
    }

    public void ForceComplete(bool isComplete)
    {
        return;
    }

    public void UpdateProgress(int progress)
    {
        // cmp w8, w1
        return;
    }

    public int get_CurrentProgress()
    {
        return Result();
    }

    public bool get_IsComplete()
    {
        return Result();
    }

    public MasterMysekaiNormalMission get_MasterNormalMission()
    {
        return Result();
    }

    public int get_MaxProgress()
    {
        return Result();
    }

    public List<MysekaiMissionRewardData> get_Rewards()
    {
        return Result();
    }

    public UserMysekaiNormalMission get_UserMissionStatusData()
    {
        return Result();
    }

    private void set_CurrentProgress(int value)
    {
        return;
    }

    private void set_IsComplete(bool value)
    {
        return;
    }

    private void set_MasterNormalMission(MasterMysekaiNormalMission value)
    {
        TailCall(Unresolved);
    }

    private void set_MaxProgress(int value)
    {
        return;
    }

    private void set_Rewards(List<MysekaiMissionRewardData> value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMissionStatusData(UserMysekaiNormalMission value)
    {
        TailCall(Unresolved);
    }

}
