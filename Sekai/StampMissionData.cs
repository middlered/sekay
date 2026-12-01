// Sekai.StampMissionData
namespace Sekai;

class StampMissionData
{
    public StampMissionData()
    {
        TailCall(System.Object..ctor);
    }

    public void CreateCompleteMissionData(int sheetId, int requirement, int progress, MasterPanelMissionReward[] rewards)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        UserDataManager.GetMissionStatus(/* … */);
        if (x0 == 0) goto B7;
        _ = UserMissionStatus.MissionStatus;
        // cmp w0, #1
        goto B8;

    B7:

    B8:
        TailCall(Sekai.StampMissionData.CreateRewardData);

    B9:
        UnresolvedCall();
    }

    public void CreateData(MasterPanelMission missionMaster, int missionProgress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UserDataManager.GetMissionStatus(/* … */);
        if (x0 == 0) goto B6;
        _ = UserMissionStatus.MissionStatus;
        // cmp w0, #1
        goto B7;

    B6:

    B7:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        StampMissionData.CreateRewardData(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public void CreateDataMultipleProgress(MasterPanelMission missionMaster, int missionProgress_1, int missionProgress_2)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UserDataManager.GetMissionStatus(/* … */);
        if (x0 == 0) goto B6;
        _ = UserMissionStatus.MissionStatus;
        // cmp w0, #1
        goto B7;

    B6:

    B7:
        StampMissionData.CreateRewardData(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void CreateRewardData(MasterPanelMissionReward[] rewards)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x25 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B7;

    B6:
        // cmp w23, w8
        if (ArmCondition.GE) goto B19;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B20;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B19;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x25 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B14:
        UnresolvedCall();
        CallConstructor<PanelMissionRewardData>(/* … */);
        if (x19 == 0) goto B20;
        if (x21 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        // cmp w26, w8
        if (ArmCondition.LT) goto B14;
        goto B6;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public void Receive()
    {
        return;
    }

    public void UpdateProgressData(int progress)
    {
        return;
    }

    public string get_Description()
    {
        return Result();
    }

    public bool get_HasMultipleProgress()
    {
        // cmp w8, #0x15
        if (ArmCondition.NE) goto B3;
        // cmp w8, #2
        if (ArmCondition.NE) goto B3;
        // cmp w8, #0
        return Result();

    B3:
        return Result();
    }

    public bool get_IsClear()
    {
        // cmp w9, #1
        if (ArmCondition.LT) goto B2;

    B2:
        // cmp w9, #1
        // cmp w8, w9
        return Result();
    }

    public bool get_IsCompleteMission()
    {
        return Result();
    }

    public bool get_IsReceived()
    {
        return Result();
    }

    public string get_MissionName()
    {
        return Result();
    }

    public MissionType get_MissionType()
    {
        return Result();
    }

    public PanelMissionType get_PanelMissionType()
    {
        return Result();
    }

    public int get_Progress()
    {
        // cmp w9, #1
        if (ArmCondition.LT) goto B2;

    B2:
        return Result();
    }

    public int get_Progress_1()
    {
        return Result();
    }

    public int get_Progress_2()
    {
        return Result();
    }

    public int get_Requirement()
    {
        // cmp w8, #1
        return Result();
    }

    public int get_Requirement_1()
    {
        return Result();
    }

    public int get_Requirement_2()
    {
        return Result();
    }

    public List<PanelMissionRewardData> get_RewardDataList()
    {
        return Result();
    }

    public int get_StampMissionId()
    {
        return Result();
    }

    private void set_Description(string value)
    {
        TailCall(Unresolved);
    }

    private void set_IsCompleteMission(bool value)
    {
        return;
    }

    private void set_IsReceived(bool value)
    {
        return;
    }

    private void set_MissionName(string value)
    {
        TailCall(Unresolved);
    }

    private void set_MissionType(MissionType value)
    {
        return;
    }

    private void set_PanelMissionType(PanelMissionType value)
    {
        return;
    }

    private void set_Progress_1(int value)
    {
        return;
    }

    private void set_Progress_2(int value)
    {
        return;
    }

    private void set_Requirement_1(int value)
    {
        return;
    }

    private void set_Requirement_2(int value)
    {
        return;
    }

    private void set_RewardDataList(List<PanelMissionRewardData> value)
    {
        TailCall(Unresolved);
    }

    private void set_StampMissionId(int value)
    {
        return;
    }

}
