// Sekai.LiveMissionViewData
namespace Sekai;

class LiveMissionViewData
{
    public LiveMissionViewData(MasterLiveMissionModel liveMissionMasterData, UserLiveMissionModel userLiveMission, UserMissionStatus userMissionStatus)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B2;
        _ = MasterLiveMissionModel.Requirement;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        LiveMissionViewData.GetCellStatus(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    private LiveMissionCellComponent.CellState ConvertMissionStatusToCellStatus(MissionStatus missionStatus)
    {
        // cmp w1, #1
        // cmp w1, #0
        return Result();
    }

    private LiveMissionCellComponent.CellState GetCellStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B13;
        if (w8 == 0) goto B15;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B10:
        if (x0 == 0) goto B17;
        _ = UserLiveMissionModel.IsPurchasedMysekaiPass;
        if (w0 != 0) goto B15;
        goto B17;

    B13:
        if (x0 == 0) goto B17;
        _ = UserLiveMissionModel.IsPurchasedPremiumPass;
        if (w0 == 0) goto B17;

    B15:
        if (x0 == 0) goto B25;
        _ = UserMissionStatus.MissionStatus;
        // cmp w0, #1
        // cmp w0, #0
        return Result();

    B17:
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B19:
        if (w8 == 0) goto B8;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogError(/* … */);

    B25:
        return Result();
    }

    private LiveMissionCellComponent.CellState GetFreeCellStatus()
    {
        if (x0 == 0) goto B2;
        _ = UserMissionStatus.MissionStatus;
        // cmp w0, #1
        // cmp w0, #0

    B2:
        return Result();
    }

    private LiveMissionCellComponent.CellState GetMysekaiCellStatus()
    {
        if (x0 == 0) goto B5;
        _ = UserLiveMissionModel.IsPurchasedMysekaiPass;
        if (w0 == 0) goto B5;
        if (x0 == 0) goto B4;
        _ = UserMissionStatus.MissionStatus;
        // cmp w0, #1
        // cmp w0, #0

    B4:
        return Result();

    B5:
        return Result();
    }

    private LiveMissionCellComponent.CellState GetPremiumCellStatus()
    {
        if (x0 == 0) goto B5;
        _ = UserLiveMissionModel.IsPurchasedPremiumPass;
        if (w0 == 0) goto B5;
        if (x0 == 0) goto B4;
        _ = UserMissionStatus.MissionStatus;
        // cmp w0, #1
        // cmp w0, #0

    B4:
        return Result();

    B5:
        return Result();
    }

    public bool get_CanReceiveReward()
    {
        if (x0 == 0) goto B2;
        _ = UserMissionStatus.MissionStatus;
        // cmp w0, #0

    B2:
        return Result();
    }

    public LiveMissionCellComponent.CellState get_CellStatus()
    {
        return Result();
    }

    public bool get_IsLast()
    {
        return Result();
    }

    public bool get_IsReceivedReward()
    {
        if (x0 == 0) goto B2;
        _ = UserMissionStatus.MissionStatus;
        // cmp w0, #1

    B2:
        return Result();
    }

    public MasterLiveMissionModel get_MasterLiveMission()
    {
        return Result();
    }

    public int get_Requirement()
    {
        return Result();
    }

    public MissionStatus get_Status()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UserMissionStatus.get_MissionStatus);

    B2:
        return Result();
    }

    public MasterLiveMissionModel.LiveMissionType get_Type()
    {
        return Result();
    }

    public UserLiveMissionModel get_UserLiveMission()
    {
        return Result();
    }

    public UserMissionStatus get_UserMissionStatus()
    {
        return Result();
    }

    public void set_IsLast(bool value)
    {
        return;
    }

}
