// Sekai.ScreenLayerMission
namespace Sekai;

class ScreenLayerMission
{
    public ScreenLayerMission()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void BonusMissionAchieved(EventMissionCellViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B29;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x20 == 0) goto B29;
        if (x0 == 0) goto B29;
        _ = MasterEventMissionModel.Rewards;
        if (x0 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x27 == 0) goto B29;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B29;
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B12;

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        _ = MasterEventMissionModel.EventId;
        if (x21 == 0) goto B29;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B29;
        if (w8 == 0) goto B27;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;

    B21:
        if (x0 == 0) goto B29;
        _ = MasterEventMissionModel.Id;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        if (x0 == 0) goto B29;
        if (w8 == 0) goto B30;
        TailCall(Sekai.ScreenLayerMission.ExecuteApi);

    B27:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B28:
        TailCall(Sekai.ScreenLayerMission.ShowMissionTimeOverDialog);

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
    }

    private void CheckData()
    {
        // Generated implementations: 3, 280 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B60;
        MasterDataManager.GetMasterLiveMissionPeriodNow(/* … */);
        if (x0 == 0) goto B51;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B60;
        MasterDataManager.GetMasterLiveMissionsFromPeriodId(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B59;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B60;
        MasterDataManager.GetMasterEventMissionsByEventId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B60;

    B8:
        UserDataManager.GetMissionStatusMap(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B79;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x23 == 0) goto B80;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B81;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        UnresolvedCall();
        CallConstructor<ScreenLayerMission.<>c__DisplayClass57_0>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B165;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B165:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B72;
        UnresolvedCall();
        if (x0 == 0) goto B73;
        _ = UserMissionStatus.MissionStatus;
        if (w0 != 0) goto B12;
        if (x0 == 0) goto B74;
        _ = UserMissionStatus.MissionType;
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B75;
        _ = UserMissionStatus.MissionType;
        // cmp w0, #6
        if (ArmCondition.EQ) goto B12;
        if (x0 == 0) goto B76;
        _ = UserMissionStatus.MissionType;
        // cmp w0, #7
        if (ArmCondition.EQ) goto B12;
        if (x0 == 0) goto B77;
        _ = UserMissionStatus.MissionType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B83;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Exists(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B31:
        if (x0 == 0) goto B78;
        _ = UserMissionStatus.MissionType;
        // cmp w0, #5
        if (ArmCondition.NE) goto B37;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x25 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<MasterEventMissionModel>(/* … */);
        if (x23 == 0) goto B92;
        _ = MasterEventMissionModel.IsCompleteSelectableReward;

    B37:
        if (x0 == 0) goto B84;
        _ = UserMissionStatus.MissionType;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.Sum(/* … */);
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w23, w0
        if (ArmCondition.LT) goto B12;

    B39:

    B40:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B82;
        // cmp w22, #0xa
        if (ArmCondition.EQ) goto B43;
        if (w22 != 0) goto B67;

    B43:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #0
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #0
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #0
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #0
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #0
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #0
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B85;
        _ = BeginnerMissionData.MissionDisplayType;
        if (w0 == 0) goto B61;
        // cmp w0, #1
        if (ArmCondition.NE) goto B67;
        MissionUtility.GetIdByPageType(/* … */);
        if (x20 == 0) goto B86;
        // cmp w0, w8
        if (ArmCondition.HS) goto B88;
        if (x0 == 0) goto B90;
        ScreenLayerMission.TabCellData.SetShowBadge(/* … */);
        goto B67;

    B51:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B68;
        if ((w8 & (1UL << 0)) == 0) goto B69;

    B53:
        if (w8 == 0) goto B70;

    B54:
        if ((w8 & (1UL << 0)) != 0) goto B56;

    B55:
        UnresolvedCall();

    B56:
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        CP.LogUtility.LogError(/* … */);
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 != 0) goto B6;

    B59:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B8;

    B60:
        UnresolvedCall();

    B61:
        MissionUtility.GetIdByPageType(/* … */);
        if (x20 == 0) goto B87;
        // cmp w0, w8
        if (ArmCondition.HS) goto B89;
        if (x0 == 0) goto B91;
        ScreenLayerMission.TabCellData.SetShowBadge(/* … */);

    B67:
        return;

    B68:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B53;

    B69:
        UnresolvedCall();
        if (w8 != 0) goto B54;

    B70:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B55;
        goto B56;

    B72:
        UnresolvedCall();
        goto B158;

    B73:
        UnresolvedCall();
        goto B158;

    B74:
        UnresolvedCall();
        goto B158;

    B75:
        UnresolvedCall();
        goto B158;

    B76:
        UnresolvedCall();
        goto B158;

    B77:
        UnresolvedCall();
        goto B158;

    B78:
        UnresolvedCall();
        goto B158;

    B79:
        UnresolvedCall();
        goto B158;

    B80:
        UnresolvedCall();
        goto B158;

    B81:
        UnresolvedCall();
        goto B158;

    B82:
        UnresolvedCall();
        goto B158;

    B83:
        UnresolvedCall();
        goto B158;

    B84:
        UnresolvedCall();
        goto B158;

    B85:
        UnresolvedCall();
        goto B158;

    B86:
        UnresolvedCall();
        goto B158;

    B87:
        UnresolvedCall();
        goto B158;

    B88:
        UnresolvedCall();
        goto B158;

    B89:
        UnresolvedCall();
        goto B158;

    B90:
        UnresolvedCall();
        goto B158;

    B91:
        UnresolvedCall();
        goto B158;

    B92:
        UnresolvedCall();
        goto B158;
        goto B148;
        goto B148;
        goto B136;
        goto B136;
        goto B148;
        goto B148;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B148;
        goto B148;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B136;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B136;
        goto B136;
        goto B136;
        goto B136;

    B136:
        goto B152;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;

    B148:
        // cmp w21, #1
        if (ArmCondition.NE) goto B151;
        UnresolvedCall();
        UnresolvedCall();
        goto B40;

    B151:
        UnresolvedCall();

    B152:
        // cmp w21, #1
        if (ArmCondition.NE) goto B159;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B157;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B156;
        UnresolvedCall();

    B156:
        CP.LogUtility.LogException(/* … */);
        goto B67;

    B157:
        UnresolvedCall();
        UnresolvedCall();

    B158:
        UnresolvedCall();

    B159:
        UnresolvedCall();
        UnresolvedCall();
    }

    private ScreenLayerMission.TabCellData CreateBeginnerMissionTabCellData(BeginnerMissionData.DisplayType beginnerMissionDisplayType)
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
        // cmp w19, #1
        if (ArmCondition.EQ) goto B31;
        if (w19 != 0) goto B11;
        UnresolvedCall();
        CallConstructor<ScreenLayerMission.TabCellData>(/* … */);
        if (x19 == 0) goto B23;
        if (w8 != 0) goto B10;

    B26:
        UnresolvedCall();

    B10:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        return Result();

    B31:
        UnresolvedCall();
        CallConstructor<ScreenLayerMission.TabCellData>(/* … */);
        if (x19 == 0) goto B23;
        if (w8 != 0) goto B10;
        goto B26;

    B11:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B13:
        if (w8 == 0) goto B21;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B23:
        UnresolvedCall();
    }

    private void CreateEventMissionList()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.EventMissionView.CreateMissionList);

    B5:
        UnresolvedCall();
    }

    private void CreateHonorMissionList()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.HonorMissionView.CreateMissionList);

    B5:
        UnresolvedCall();
    }

    private void CreateLiveMissionList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterLiveMissionPeriodNow(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.LiveMissionView.CreateMissionList);

    B6:
        if (x0 == 0) goto B9;
        UI.LiveMissionView.ShowOutOfPeriod(/* … */);
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B9:
        UnresolvedCall();
    }

    private void CreateMissionList(ScreenLayerMission.PageType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        // cmp w20, #2
        if (ArmCondition.GT) goto B36;
        if (w20 == 0) goto B4;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B42;
        // cmp w20, #2
        if (ArmCondition.NE) goto B30;
        TailCall(Sekai.ScreenLayerMission.CreateLiveMissionList);

    B36:
        // cmp w20, #3
        if (ArmCondition.EQ) goto B6;
        // cmp w20, #4
        if (ArmCondition.EQ) goto B11;
        // cmp w20, #5
        if (ArmCondition.NE) goto B30;
        if (x0 == 0) goto B31;
        UI.HonorMissionView.CreateMissionList(/* … */);
        if (x0 == 0) goto B31;
        _ = UI.HonorMissionView.HasMission;
        if ((w8 & (1UL << 0)) == 0) goto B23;
        if (x0 == 0) goto B31;
        goto B21;

    B4:
        if (x0 == 0) goto B31;
        TailCall(Sekai.UI.BeginnerMissionV2View.CreateMissionList);

    B6:
        if (x0 == 0) goto B31;
        TailCall(Sekai.UI.EventMissionView.CreateMissionList);

    B42:
        if (x0 == 0) goto B31;
        TailCall(Sekai.UI.BeginnerMissionView.CreateMissionList);

    B11:
        if (x0 == 0) goto B31;
        UI.NormalMissionView.CreateMissionList(/* … */);
        if (x0 == 0) goto B31;
        _ = UI.NormalMissionView.HasMission;
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if (x0 == 0) goto B31;

    B21:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B31;
        goto B29;

    B23:
        if (x0 == 0) goto B31;
        goto B27;

    B25:
        if (x0 == 0) goto B31;

    B27:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B31;

    B29:
        UnityEngine.Behaviour.set_enabled(/* … */);

    B30:
        return;

    B31:
        UnresolvedCall();
    }

    private void CreateTabCellData()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B29;
        _ = BeginnerMissionData.MissionDisplayType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B38;
        if (x0 == 0) goto B29;
        _ = BeginnerMissionData.MissionDisplayType;
        ScreenLayerMission.CreateBeginnerMissionTabCellData(/* … */);
        if (x20 == 0) goto B29;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<ScreenLayerMission.TabCellData>(/* … */);
        if (x21 == 0) goto B29;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B29;
        _ = UI.EventMissionView.HasMission;
        if (w0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<ScreenLayerMission.TabCellData>(/* … */);
        if (x21 == 0) goto B29;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B29;
        _ = UI.NormalMissionView.HasMission;
        if (w0 == 0) goto B41;
        if (x8 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B41;
        UnresolvedCall();
        CallConstructor<ScreenLayerMission.TabCellData>(/* … */);
        if (x21 == 0) goto B29;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<ScreenLayerMission.TabCellData>(/* … */);
        if (x21 == 0) goto B29;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        TailCall(Unresolved);

    B29:
        UnresolvedCall();
    }

    private void ExecuteApi(int id, MissionType missionType, int eventMissionSelectableRewardId = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B5;
        if (w8 == 0) goto B6;
        TailCall(Sekai.ScreenLayerMission.ExecuteApi);

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    private void ExecuteApi(int[] ids, MissionType missionType, int eventMissionSelectableRewardId = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<ScreenLayerMission.<>c__DisplayClass51_0>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserMissionReceiveRequest>(/* … */);
        if (x22 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PutUserMissionReceiveAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B6;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void Initialize()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerMission.ResetNothings(/* … */);
        ScreenLayerMission.SetCallback(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B17;
        UI.LiveMissionView.Initialize(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UI.LiveMissionView.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        UI.NormalMissionView.Initialize(/* … */);
        if (x0 == 0) goto B17;
        UI.NormalMissionView.CreateMissionList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        UI.HonorMissionView.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        UI.BeginnerMissionView.Initialize(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UI.BeginnerMissionView.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        UI.BeginnerMissionV2View.Initialize(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UI.BeginnerMissionV2View.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        UI.EventMissionView.Initialize(/* … */);
        if (x0 == 0) goto B17;
        UI.EventMissionView.CreateMissionList(/* … */);
        TailCall(Sekai.ScreenLayerMission.SetTab);

    B17:
        UnresolvedCall();
    }

    private void InitializeScreenView(ScreenLayerMission.PageType type, bool isContentsPositioning = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerMission.CheckData(/* … */);
        ScreenLayerMission.CreateMissionList(/* … */);
        if (x0 == 0) goto B37;
        UI.UIPartsLeftTabListBase.Refresh(/* … */);
        // cmp w21, #2
        if (ArmCondition.GT) goto B44;
        if (w21 == 0) goto B5;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B13;
        // cmp w21, #2
        if (ArmCondition.NE) goto B12;
        TutorialUtility.ShowTutorialSlideByType(/* … */);
        if (x0 == 0) goto B37;
        UI.LiveMissionView.Refresh(/* … */);
        if (w20 == 0) goto B43;
        if (x0 == 0) goto B37;
        UI.LiveMissionView.SetContentFirstIndex(/* … */);

    B43:
        if (x0 == 0) goto B37;
        UI.LiveMissionView.SetupMissionScreen(/* … */);
        if (x0 == 0) goto B37;

    B11:
        TailCall(UnityEngine.Behaviour.set_enabled);

    B44:
        // cmp w21, #3
        if (ArmCondition.EQ) goto B50;
        // cmp w21, #4
        if (ArmCondition.EQ) goto B30;
        // cmp w21, #5
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B37;
        UI.HonorMissionView.Refresh(/* … */);
        if (x0 == 0) goto B37;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        if (x0 == 0) goto B37;
        UI.BeginnerMissionV2View.Refresh(/* … */);
        if (w1 == 0) goto B9;
        if (x0 == 0) goto B37;
        UI.BeginnerMissionView.SetContentFirstIndex(/* … */);
        ScreenLayerMission.ShowBeginnerMissionDetailDialog(/* … */);

    B9:
        if (x0 == 0) goto B37;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B50:
        if (x0 == 0) goto B37;
        UI.EventMissionView.Refresh(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B36;
        // cmp w8, #0
        if (x0 != 0) goto B11;
        goto B37;

    B12:
        return;

    B13:
        if (x0 == 0) goto B37;
        UI.BeginnerMissionView.Refresh(/* … */);
        if (w1 == 0) goto B17;
        if (x0 == 0) goto B37;
        UI.BeginnerMissionView.SetContentFirstIndex(/* … */);
        ScreenLayerMission.ShowBeginnerMissionDetailDialog(/* … */);

    B17:
        if (x0 == 0) goto B37;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B30:
        if (x0 == 0) goto B37;
        UI.NormalMissionView.Refresh(/* … */);
        if (x0 == 0) goto B37;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B36:
        if (x0 != 0) goto B11;

    B37:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B19;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;

    B6:
        ScreenManager.ShowBackground(/* … */);
        ScreenLayer.ScreenBootDone(/* … */);
        UnresolvedCall();
        CallConstructor<BeginnerMissionData>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B8;

    B7:
        return;

    B8:
        if (x8 == 0) goto B19;
        // cmp w8, #0
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B7;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        if (x0 == 0) goto B19;
        // cmp x8, x9
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    private void OnClickAdReward()
    {
        // Generated implementations: 1, 636 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.AdRewardManager.DisplayAd);

    B4:
        UnresolvedCall();
    }

    private void OnClickBeginnerMissionCell(BeginnerMissionCell.ViewData viewData, bool isAchieved)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w21 == 0) goto B7;
        if (x21 == 0) goto B22;
        UnresolvedCall();
        if (w0 == 0) goto B8;
        // cmp w2, #1
        if (ArmCondition.LT) goto B9;
        System.Array.Clear(/* … */);
        goto B9;

    B7:
        TailCall(Sekai.ScreenLayerMission.ShowBeginnerMissionDetailDialog);

    B8:

    B9:
        if (x20 == 0) goto B22;
        if (x21 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x27 == 0) goto B22;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B22;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B13;

    B17:
        // cmp w8, #1
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        if (x0 == 0) goto B22;
        if (w8 == 0) goto B23;
        ScreenLayerMission.ExecuteApi(/* … */);
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    private void OnClickColorfulPass()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        if (x19 == 0) goto B7;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        ScreenManager.PushUIScreen(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void OnClickEventMissionCell(EventMissionCellViewData viewData, bool isAchieved)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w21 == 0) goto B7;
        if (x19 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = MasterEventMissionModel.IsCompleteSelectableReward;
        if (w0 == 0) goto B16;
        TailCall(Sekai.ScreenLayerMission.ShowBonusMissionRewardSelectDialog);

    B7:
        if (x19 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B18;
        _ = MasterEventMissionModel.Requirement1;
        if (x0 != 0) goto B19;
        goto B23;

    B17:
        TailCall(Sekai.ScreenLayerMission.SetupOldBonusMissionDetailDialog);

    B16:
        TailCall(Sekai.ScreenLayerMission.BonusMissionAchieved);

    B18:
        _ = MasterEventMissionModel.Requirement1;
        if (x0 == 0) goto B23;

    B19:
        _ = MasterEventMissionModel.Requirement2;
        if (x0 == 0) goto B23;
        _ = MasterEventMissionModel.Sentence;
        if (x0 == 0) goto B23;
        _ = MasterEventMissionModel.Rewards;
        if (x20 == 0) goto B23;
        BonusMissionDetailDialog.Setup(/* … */);
        return;

    B23:
        UnresolvedCall();
    }

    private void OnClickHonorMissionCell(HonorMissionCell.ViewData viewData, bool isAchieved)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w21 == 0) goto B7;
        if (x21 == 0) goto B36;
        UnresolvedCall();
        if (w0 == 0) goto B14;
        // cmp w2, #1
        if (ArmCondition.LT) goto B15;
        System.Array.Clear(/* … */);
        goto B15;

    B7:
        if (x19 == 0) goto B36;
        if (x8 == 0) goto B36;
        // cmp w9, #1
        if (ArmCondition.HI) goto B30;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;
        goto B34;

    B14:

    B15:
        if (x19 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x21 == 0) goto B36;
        // cmp w9, #1
        if (ArmCondition.LT) goto B25;

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x27 == 0) goto B36;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B36;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B20;
        if (x8 == 0) goto B36;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        if (x0 == 0) goto B36;
        if (w8 == 0) goto B37;
        TailCall(Sekai.ScreenLayerMission.ExecuteApi);

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;

    B34:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B36;
        TailCall(Sekai.HonorMissionDetailDialog.Setup);

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
    }

    private void OnClickLiveMissionCell(LiveMissionViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B24;
        _ = LiveMissionViewData.CanReceiveReward;
        if (w0 == 0) goto B8;
        if (x21 == 0) goto B24;
        UnresolvedCall();
        if (w0 == 0) goto B9;
        // cmp w2, #1
        if (ArmCondition.LT) goto B10;
        System.Array.Clear(/* … */);
        goto B10;

    B8:
        return;

    B9:

    B10:
        if (x0 == 0) goto B24;
        _ = MasterLiveMissionModel.Rewards;
        if (x0 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x27 == 0) goto B24;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B24;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B14;

    B18:
        if (x0 == 0) goto B24;
        _ = MasterLiveMissionModel.Id;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (w8 == 0) goto B25;
        TailCall(Sekai.ScreenLayerMission.ExecuteApi);

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

    private void OnClickLiveMissionPass()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        if (x19 == 0) goto B7;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        ScreenManager.PushUIScreen(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void OnClickNormalMissionCell(NormalMissionCell.ViewData viewData, bool isAchieved)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w21 == 0) goto B7;
        if (x21 == 0) goto B28;
        UnresolvedCall();
        if (w0 == 0) goto B12;
        // cmp w2, #1
        if (ArmCondition.LT) goto B13;
        System.Array.Clear(/* … */);
        goto B13;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B28;
        TailCall(Sekai.NormalMissionDetailDialog.Setup);

    B12:

    B13:
        if (x19 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x21 == 0) goto B28;
        // cmp w9, #1
        if (ArmCondition.LT) goto B23;

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x27 == 0) goto B28;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B28;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B18;
        if (x8 == 0) goto B28;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        if (x0 == 0) goto B28;
        if (w8 == 0) goto B29;
        TailCall(Sekai.ScreenLayerMission.ExecuteApi);

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
    }

    private void OnClickReceiveAll()
    {
        // cmp w8, #2
        if (ArmCondition.GT) goto B38;
        if (w8 == 0) goto B2;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #2
        if (ArmCondition.NE) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x0 == 0) goto B29;
        UI.LiveMissionView.GetReceivableMissionAll(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        TailCall(Sekai.ScreenLayerMission.ExecuteApi);

    B38:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B18;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #5
        if (ArmCondition.NE) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        if (x0 == 0) goto B29;
        UI.HonorMissionView.GetReceivableMissionAll(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        TailCall(Sekai.ScreenLayerMission.ExecuteApi);

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B29;
        UI.BeginnerMissionV2View.GetReceivableMissionAll(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        TailCall(Sekai.ScreenLayerMission.ExecuteApi);

    B18:
        TailCall(Sekai.ScreenLayerMission.ReceiveAllEventMission);

    B7:
        return;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B29;
        UI.BeginnerMissionView.GetReceivableMissionAll(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        TailCall(Sekai.ScreenLayerMission.ExecuteApi);

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B29;
        UI.NormalMissionView.GetReceivableMissionAll(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        TailCall(Sekai.ScreenLayerMission.ExecuteApi);

    B29:
        UnresolvedCall();
    }

    private void OnExecutedMissionReceiveAPICallBackResponse(APICore<UserMissionReceiveRequest, UserMissionReceiveResponse> param, MissionType missionType)
    {
        // Generated implementations: 2, 216 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B57;
        if (x8 == 0) goto B57;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B53;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B57;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B21;

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if ((w9 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B54;
        MasterResourceBox.IsExistDetails(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (x27 == 0) goto B55;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B19:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        // cmp x28, x8
        if (ArmCondition.LT) goto B19;
        goto B8;

    B21:

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B33;
        if ((w9 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B73:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B54;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B22;
        if (x8 == 0) goto B55;
        // cmp w9, #0
        if (ArmCondition.LE) goto B22;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        goto B56;

    B33:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B74:
        if ((w8 & (1UL << 0)) == 0) goto B76;
        MissionUtility.HasBeginnerMissions(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;

    B76:
        if (w8 == 0) goto B43;

    B37:
        if (x22 == 0) goto B44;

    B38:
        System.Delegate.Combine(/* … */);
        if (x0 != 0) goto B47;
        goto B48;

    B42:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B37;

    B43:
        UnresolvedCall();
        if (x22 != 0) goto B38;

    B44:
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B48;

    B47:
        // cmp x8, x1
        if (ArmCondition.NE) goto B58;

    B48:
        if (x20 == 0) goto B57;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        UserDataManager.GetUnreadTopics(/* … */);
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        UIUtility.ShowRewardDialog(/* … */);

    B53:
        ScreenLayerMission.InitializeScreenView(/* … */);
        return;

    B54:
        UnresolvedCall();
        goto B56;

    B55:
        UnresolvedCall();

    B56:

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;

    B77:
        // cmp w1, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B74;
        UnresolvedCall();

    B80:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        TailCall(Sekai.ScreenLayerMission.Initialize);
    }

    private void OnItemSelect(MasterEventMissionSelectableRewardModel selectedReward, EventMissionCellViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B24;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B24;
        if (x0 == 0) goto B24;
        _ = MasterEventMissionModel.EventId;
        if (x22 == 0) goto B24;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B24;
        if (w9 == 0) goto B28;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B24;
        _ = MasterEventMissionSelectableRewardModel.ResourceBoxId;
        if (x22 == 0) goto B24;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        _ = MasterEventMissionModel.Id;
        _ = MasterEventMissionSelectableRewardModel.Id;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (w8 == 0) goto B25;
        TailCall(Sekai.ScreenLayerMission.ExecuteApi);

    B28:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B23:
        TailCall(Sekai.ScreenLayerMission.ShowMissionTimeOverDialog);

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnSelectCellTabList(ScreenLayerMission.TabCellData data)
    {
        UnresolvedCall();
        if (x20 == 0) goto B17;
        // cmp w8, #2
        if (ArmCondition.GT) goto B23;
        if (w8 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B28;
        // cmp w8, #2
        if (ArmCondition.NE) goto B15;
        ScreenLayerMission.SetActiveView(/* … */);
        if (x0 == 0) goto B17;
        UI.LiveMissionView.SetActive(/* … */);
        goto B15;

    B23:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B5;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B7;
        // cmp w8, #5
        if (ArmCondition.NE) goto B15;
        ScreenLayerMission.SetActiveView(/* … */);
        if (x0 == 0) goto B17;
        UI.HonorMissionView.SetActive(/* … */);
        goto B15;

    B3:
        ScreenLayerMission.SetActiveView(/* … */);
        if (x0 == 0) goto B17;
        UI.BeginnerMissionV2View.SetActive(/* … */);
        goto B15;

    B5:
        ScreenLayerMission.SetActiveView(/* … */);
        if (x0 == 0) goto B17;
        UI.EventMissionView.SetActive(/* … */);
        goto B15;

    B28:
        ScreenLayerMission.SetActiveView(/* … */);
        if (x0 == 0) goto B17;
        UI.BeginnerMissionView.SetActive(/* … */);
        goto B15;

    B7:
        ScreenLayerMission.SetActiveView(/* … */);
        if (x0 == 0) goto B17;
        UI.NormalMissionView.SetActive(/* … */);

    B15:
        if (x0 == 0) goto B17;
        UI.LiveMissionView.DisableComingSoonText(/* … */);
        TailCall(Sekai.ScreenLayerMission.InitializeScreenView);

    B17:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void ReceiveAllBeginnerMission()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UI.BeginnerMissionView.GetReceivableMissionAll(/* … */);
        if (x0 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        TailCall(Sekai.ScreenLayerMission.ExecuteApi);

    B5:
        UnresolvedCall();
    }

    private void ReceiveAllBeginnerMissionV2()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UI.BeginnerMissionV2View.GetReceivableMissionAll(/* … */);
        if (x0 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        TailCall(Sekai.ScreenLayerMission.ExecuteApi);

    B5:
        UnresolvedCall();
    }

    private void ReceiveAllEventMission()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = UI.EventMissionView.IsWithinCurrentTime;
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x0 == 0) goto B8;
        UI.EventMissionView.GetReceivableMissionAll(/* … */);
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        TailCall(Sekai.ScreenLayerMission.ExecuteApi);

    B7:
        TailCall(Sekai.ScreenLayerMission.ShowMissionTimeOverDialog);

    B8:
        UnresolvedCall();
    }

    private void ReceiveAllHonorMission()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UI.HonorMissionView.GetReceivableMissionAll(/* … */);
        if (x0 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        TailCall(Sekai.ScreenLayerMission.ExecuteApi);

    B5:
        UnresolvedCall();
    }

    private void ReceiveAllLiveMission()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UI.LiveMissionView.GetReceivableMissionAll(/* … */);
        if (x0 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        TailCall(Sekai.ScreenLayerMission.ExecuteApi);

    B5:
        UnresolvedCall();
    }

    private void ReceiveAllNormalMission()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UI.NormalMissionView.GetReceivableMissionAll(/* … */);
        if (x0 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        TailCall(Sekai.ScreenLayerMission.ExecuteApi);

    B5:
        UnresolvedCall();
    }

    private void ResetNothings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B4;

    B12:

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B16;

    B14:
        return;

    B15:
        UnresolvedCall();
        goto B31;

    B16:
        UnresolvedCall();
        goto B31;
        goto B18;

    B18:
        goto B25;
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        goto B13;

    B23:

    B24:
        UnresolvedCall();

    B25:
        // cmp w19, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        CP.LogUtility.LogException(/* … */);
        return;

    B30:
        UnresolvedCall();
        UnresolvedCall();

    B31:
        goto B24;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetActiveView(bool value)
    {
        if (x0 == 0) goto B7;
        UI.EventMissionView.SetActive(/* … */);
        if (x0 == 0) goto B7;
        UI.LiveMissionView.SetActive(/* … */);
        if (x0 == 0) goto B7;
        UI.NormalMissionView.SetActive(/* … */);
        if (x0 == 0) goto B7;
        UI.HonorMissionView.SetActive(/* … */);
        if (x0 == 0) goto B7;
        UI.BeginnerMissionView.SetActive(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.BeginnerMissionV2View.SetActive);

    B7:
        UnresolvedCall();
    }

    private void SetCallback()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B7:
        UnresolvedCall();
    }

    private void SetTab()
    {
        // Generated implementations: 4, 360 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerMission.CreateTabCellData(/* … */);
        ScreenLayerMission.CheckData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B4;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x23 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B14;
        if (x21 == 0) goto B14;
        CallIndirect(x9);
        ScreenLayerMission.OnSelectCellTabList(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void SetupBeginnerScreen()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    private void SetupBeginnerV2Screen()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    private void SetupEventScreen()
    {
        if (x0 == 0) goto B5;
        UI.EventMissionView.Refresh(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        // cmp w8, #0
        goto B9;

    B8:

    B9:
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void SetupFirstViewDetail(ScreenLayerMission.PageType page, int missionId)
    {
        return;
    }

    private void SetupHonorScreen()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    private void SetupLiveMissionScreen()
    {
        if (x0 == 0) goto B3;
        UI.LiveMissionView.SetupMissionScreen(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    private void SetupOldBonusMissionDetailDialog(EventMissionCellViewData viewData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x19 == 0) goto B16;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B11;
        _ = MasterEventMissionModel.Requirement1;
        if (x0 != 0) goto B12;
        goto B16;

    B11:
        _ = MasterEventMissionModel.Requirement1;
        if (x0 == 0) goto B16;

    B12:
        _ = MasterEventMissionModel.Requirement2;
        if (x0 == 0) goto B16;
        _ = MasterEventMissionModel.Sentence;
        if (x0 == 0) goto B16;
        _ = MasterEventMissionModel.Rewards;
        if (x20 == 0) goto B16;
        MissionDetailDialog.Setup(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    private void ShowBeginnerMissionDetailDialog(BeginnerMissionCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.BeginnerMissionDetailDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void ShowBonusMissionRewardSelectDialog(EventMissionCellViewData viewData)
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<ScreenLayerMission.<>c__DisplayClass36_0>(/* … */);
        if (x19 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(Sekai.BonusMissionRewardSelectDialog.Setup);

    B9:
        UnresolvedCall();
    }

    private void ShowMissionTimeOverDialog()
    {
        // Generated implementations: 1, 144 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B8;
        if (x23 == 0) goto B9;

    B6:
        if (x19 == 0) goto B12;

    B7:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B8:
        UnresolvedCall();
        if (x23 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
