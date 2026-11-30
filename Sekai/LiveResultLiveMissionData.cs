// Sekai.LiveResultLiveMissionData
namespace Sekai;

class LiveResultLiveMissionData
{
    public LiveResultLiveMissionData(MasterLiveMissionPeriod period, int progress)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        LiveResultLiveMissionData.CreateNextLiveMissionModel(/* … */);
        UnresolvedCall();
        LiveResultLiveMissionData.CreateNextLiveMissionModel(/* … */);
        UnresolvedCall();
        LiveResultLiveMissionData.CreateNextLiveMissionModel(/* … */);
        UnresolvedCall();
        LiveResultLiveMissionData.CreatePrevLiveMissionModel(/* … */);
        UnresolvedCall();
        LiveResultLiveMissionData.CreateNextLiveMissionModel(/* … */);
        UnresolvedCall();
        LiveResultLiveMissionData.CreatePrevLiveMissionModel(/* … */);
        UnresolvedCall();
        LiveResultLiveMissionData.GetLiveMissionPassPurchaseStatus(/* … */);
        // tst w8, #0xfffffffd
        // cmp w9, #2
        return Result();
    }

    private MasterLiveMissionModel CreateNextLiveMissionModel(int progress, MasterLiveMissionModel.LiveMissionType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        MasterDataManager.GetNextLiveMission(/* … */);
        UnresolvedCall();
        CallConstructor<MasterLiveMissionModel>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    private MasterLiveMissionModel CreatePrevLiveMissionModel(int progress, MasterLiveMissionModel.LiveMissionType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        MasterDataManager.GetPrevLiveMission(/* … */);
        UnresolvedCall();
        CallConstructor<MasterLiveMissionModel>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    private UserLiveMissionModel.LiveMissionPurchaseStatusDefine GetLiveMissionPassPurchaseStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UserDataManager.GetLiveMission(/* … */);
        UnresolvedCall();
        CallConstructor<UserLiveMissionModel>(/* … */);
        if (x19 == 0) goto B8;
        _ = UserLiveMissionModel.Exist;
        if (w0 == 0) goto B7;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool UpdateBonusMissionMaster(float progress, int totalProgress, int bonusProgress)
    {
        LiveResultLiveMissionData.UpdateCurrentMissionMaster(/* … */);
        // fcmp s8, s0
        LiveResultLiveMissionData.CreateNextLiveMissionModel(/* … */);
        UnresolvedCall();
        LiveResultLiveMissionData.CreatePrevLiveMissionModel(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B3;
        _ = MasterLiveMissionModel.Requirement;
        if (x0 == 0) goto B4;
        _ = MasterLiveMissionModel.Requirement;
        // cmp w20, w0
        return Result();

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool UpdateCurrentMissionMaster(float progress)
    {
        // fcmp s0, s1
        LiveResultLiveMissionData.CreateNextLiveMissionModel(/* … */);
        UnresolvedCall();
        LiveResultLiveMissionData.CreatePrevLiveMissionModel(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B3;
        _ = MasterLiveMissionModel.Requirement;
        if (x0 == 0) goto B4;
        _ = MasterLiveMissionModel.Requirement;
        // cmp w20, w0
        return Result();

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public void UpdatePaidMissionMaster(int progress)
    {
        LiveResultLiveMissionData.CreateNextLiveMissionModel(/* … */);
        UnresolvedCall();
        LiveResultLiveMissionData.CreateNextLiveMissionModel(/* … */);
        TailCall(Unresolved);
    }

    public MasterLiveMissionModel get_MysekaiMission()
    {
        return Result();
    }

    public LiveMissionItemThumbnail.LiveMissionStatus get_MysekaiMissionStatus()
    {
        return Result();
    }

    public MasterLiveMissionModel get_NextBonusMission()
    {
        return Result();
    }

    public MasterLiveMissionModel get_NextMission()
    {
        return Result();
    }

    public MasterLiveMissionModel get_PremiumMission()
    {
        return Result();
    }

    public LiveMissionItemThumbnail.LiveMissionStatus get_PremiumMissionStatus()
    {
        return Result();
    }

    public MasterLiveMissionModel get_PrevBonusMission()
    {
        return Result();
    }

    public MasterLiveMissionModel get_PrevMission()
    {
        return Result();
    }

    private void set_MysekaiMission(MasterLiveMissionModel value)
    {
        TailCall(Unresolved);
    }

    private void set_NextBonusMission(MasterLiveMissionModel value)
    {
        TailCall(Unresolved);
    }

    private void set_NextMission(MasterLiveMissionModel value)
    {
        TailCall(Unresolved);
    }

    private void set_PremiumMission(MasterLiveMissionModel value)
    {
        TailCall(Unresolved);
    }

    private void set_PrevBonusMission(MasterLiveMissionModel value)
    {
        TailCall(Unresolved);
    }

    private void set_PrevMission(MasterLiveMissionModel value)
    {
        TailCall(Unresolved);
    }

}
