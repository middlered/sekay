// Sekai.ScreenLayerOtherProfileBase
namespace Sekai;

class ScreenLayerOtherProfileBase
{
    protected ScreenLayerOtherProfileBase()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void ActiveBlockListButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        BlockListButton.UpdateStatus(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    private bool CanFriendRequest()
    {
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = AnotherUserConfig.FriendRequestStatus;
        if (w0 == 0) goto B7;
        // cmp w0, #1
        if (ArmCondition.NE) goto B8;
        // cmp w8, #3
        return Result();

    B7:
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private void CompleteStandby()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CustomProfile.CustomProfileUtility.UseCustomProfile(/* … */);
        if (x0 != 0) goto B6;
        goto B29;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CustomProfile.CustomProfileUtility.UseCustomProfile(/* … */);
        if (x0 == 0) goto B29;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;

    B12:
        if (w20 == 0) goto B26;

    B13:
        if (x8 == 0) goto B29;
        if (w9 == 0) goto B33;
        CustomProfile.CustomProfileUtility.GetCardGroupData(/* … */);
        if (w8 == 0) goto B34;

    B18:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileViewer.BootArgs>(/* … */);
        if (x21 == 0) goto B29;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        ScreenManager.AddScreen(/* … */);
        goto B28;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B22:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x21 == 0) goto B29;
        ScreenLayerHeader.SetRankInfo(/* … */);
        if (w20 != 0) goto B13;

    B26:
        if (x0 == 0) goto B29;
        UserProfileView.Setup(/* … */);

    B28:
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B33:
        UnresolvedCall();
        CustomProfile.CustomProfileUtility.GetCardGroupData(/* … */);
        if (w8 != 0) goto B18;

    B34:
        UnresolvedCall();
        goto B18;

    B29:
        UnresolvedCall();
    }

    private TotalPowerDataModel CreateTotalPowerDataModel()
    {
        TailCall(Sekai.EventUtility.CreateCurrentEventTotalPowerDataModel);
    }

    private void EnabledCommunityReportButton(long userId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        CommunityReportUtility.CanReportUserId(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (x0 == 0) goto B11;
        UI.CustomButton.HideCover(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        CommunityReportUtility.CanReportUserId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        if (x0 == 0) goto B11;
        UI.CustomButton.ShowCover(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B11:
        UnresolvedCall();
    }

    private void ExecuteBlockAPI()
    {
        // Generated implementations: 2, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B48;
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

    B48:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B33;
        UnresolvedCall();
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        // cmp w8, #8
        if (ArmCondition.NE) goto B15;
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiRoomKickoutRequest>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B33;
        if (x9 == 0) goto B35;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B11;

    B35:
        UnresolvedCall();
        CallIndirect(x9);
        if (x20 != 0) goto B20;
        goto B33;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<PostUserBlockAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B33;
        goto B44;

    B38:
        CallIndirect(x9);
        if (x20 == 0) goto B33;

    B20:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B33;
        if (x9 == 0) goto B40;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B40:
        UnresolvedCall();
        goto B41;

    B27:

    B41:
        CallIndirect(x9);
        CP.TextUtility.StringToLong(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<Api.PostUserMysekaiRoomKickoutApi>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B33;

    B44:
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B33:
        UnresolvedCall();
    }

    private UniTask ExecuteMysekaiCommunityReportAsync(long userId, CommunityReportUtility.CommunityReportType[] communityReportTypeList)
    {
        // Async MoveNext: 2492 bytes, 121 blocks, 44 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.CommunityReportUtility.ExecuteMysekaiHousingCompetitionReportAsync x1
        // Async call: Sekai.CommunityReportUtility.ExecuteMysekaiHousingReportAsync x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.Mysekai.CommunityReport.MysekaiHousingCommunityReportDialog.ShowAsync x1
        // Async call: Sekai.Mysekai.CommunityReport.MysekaiHousingCompetitionCommunityReportDialog.ShowAsync x1
        // Async call: Sekai.ScreenLayerOtherProfileBase.EnabledCommunityReportButton x2
        // Async call: System.Action..ctor x2
        // Generated implementations: 2, 2504 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ExecuteProfileCommunityReport(CommunityReportUtility.CommunityReportType[] communityReportTypeList)
    {
        // Generated implementations: 2, 80 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        CustomProfile.CustomProfileUtility.UseCustomProfile(/* … */);
        if (w0 == 0) goto B13;

    B3:
        if (x9 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x9 == 0) goto B21;
        if (w10 == 0) goto B22;
        if (x9 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(Sekai.CommunityReportUtility.ExecuteCustomProfileCommunityReport);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        CustomProfile.CustomProfileUtility.UseCustomProfile(/* … */);
        if (w0 != 0) goto B3;

    B13:
        if (x9 == 0) goto B21;
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x8 == 0) goto B19;
        if (w8 != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        TailCall(Sekai.CommunityReportUtility.ExecuteProfileCommunityReport);

    B19:
        if (w8 != 0) goto B18;
        goto B17;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    private void ExecuteProfileScreenCommunityReportAPI(CommunityReportUtility.CommunityReportCategory category, long userId, CommunityReportUtility.CommunityReportType[] communityReportTypeList)
    {
        // cmp w1, #3
        if (ArmCondition.EQ) goto B12;
        // cmp w1, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w1, #1
        if (ArmCondition.NE) goto B14;
        TailCall(Sekai.ScreenLayerOtherProfileBase.ExecuteProfileCommunityReport);

    B11:
        TailCall(Sekai.ScreenLayerOtherProfileBase.ExecuteUserNameCommunityReport);

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B14:
        return;
    }

    private void ExecuteUserNameCommunityReport(long userId, CommunityReportUtility.CommunityReportType[] communityReportTypeList)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x8 == 0) goto B6;
        if (w8 != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        TailCall(Sekai.CommunityReportUtility.ExecuteUserNameCommunityReport);

    B6:
        if (w8 != 0) goto B5;
        goto B4;
    }

    private void GetProfileAPI()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<GetUserProfileAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B5;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public override object GetStackObject()
    {
        return Result();
    }

    private bool IsEnabledMysekaiButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();

    B25:
        // cmp w8, #9
        // ccmp w8, #0, #4, ls
        if (ArmCondition.EQ) goto B6;

    B26:
        return Result();

    B6:
        if (x8 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        _ = Mysekai.MysekaiTutorialUtility.RequireTutorial;
        if ((w0 & (1UL << 0)) != 0) goto B27;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;

    B27:
        return Result();

    B28:
        // cmp w8, #8
        if (ArmCondition.NE) goto B29;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Exsits;
        if (w0 == 0) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        System.Int64.ToString(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B29:
        return Result();

    B21:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B36:
        EventUtility.CreateCurrentEventTotalPowerDataModel(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        ScreenManager.GetBootData<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B11;
        if (x8 == 0) goto B14;
        // cmp w12, w10
        if (ArmCondition.HS) goto B15;
        // cmp w12, w10
        if (ArmCondition.LO) goto B16;

    B10:
        // cmp x10, x9
        goto B17;

    B11:
        if (x8 == 0) goto B20;
        ScreenLayerOtherProfileBase.GetProfileAPI(/* … */);
        if (x0 != 0) goto B19;
        goto B29;

    B14:
        goto B17;

    B15:
        // cmp x11, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B10;

    B16:

    B17:
        UnresolvedCall();

    B18:
        ScreenLayerOtherProfileBase.CompleteStandby(/* … */);
        if (x0 == 0) goto B29;

    B19:
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B20:
        if (x8 != 0) goto B18;
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B23:
        if (w8 == 0) goto B32;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CP.LogUtility.LogError(/* … */);
        if (x0 != 0) goto B19;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;
    }

    private void OnChangeBlockListEvent(BlockListButton.BlockStatus currentStatus)
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (w21 == 0) goto B7;
        TailCall(Sekai.ScreenLayerOtherProfileBase.ExecuteBlockAPI);

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<DeleteUserBlockAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B11;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void OnClickBlockListButton(BlockListButton.BlockStatus status)
    {
        // Generated implementations: 4, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B27;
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

    B27:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B25;
        UnresolvedCall();
        if (w19 == 0) goto B14;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x25 != 0) goto B12;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B12:
        if (x19 == 0) goto B25;
        goto B24;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x25 != 0) goto B22;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B22:
        if (x19 == 0) goto B25;

    B24:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B25:
        UnresolvedCall();
    }

    private void OnClickCommunityReportButton()
    {
        // Generated implementations: 1, 140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x20 == 0) goto B19;
        UnresolvedCall();
        if (x21 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x21 == 0) goto B20;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B20;

    B12:
        UnresolvedCall();

    B20:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        CommunityReportUtility.ShowCommunityReportDialog(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        return;

    B38:
        CallIndirect(x8);
        if (w0 != 0) goto B12;
        goto B20;

    B19:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UserProfileView.Release);

    B5:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        ScreenLayer.OnFinishStartAnimation(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.UserProfileView.PlayMemorialAnimation);

    B2:
        UnresolvedCall();
    }

    private void OnFinishUserProfileAPI(APICore<EmptyRequest, GetAnotherProfileResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerOtherProfileBase.CompleteStandby);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnFinishedRequest(APIState apiState, long userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #0x12
        if (ArmCondition.NE) goto B27;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        ScreenLayerOtherProfileBase.ShowUpdateBlockListResultDialog(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B30;
        BlockListButton.UpdateStatus(/* … */);

    B8:
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = AnotherUserConfig.FriendRequestStatus;
        if (w0 == 0) goto B13;
        // cmp w0, #1
        if (ArmCondition.NE) goto B14;
        // cmp w8, #3
        goto B15;

    B13:
        goto B15;

    B14:

    B15:
        FriendUtility.GetApprovalStatusTypeOf(/* … */);
        if (x0 == 0) goto B30;
        FriendButtonForEachStatus.Refresh(/* … */);
        // cmp w21, #3
        if (ArmCondition.NE) goto B20;
        if (x0 == 0) goto B30;
        FriendButtonForEachStatus.set_Enable(/* … */);
        if (x8 != 0) goto B22;
        goto B23;

    B20:
        if (x0 == 0) goto B30;
        // cmp w21, #0
        FriendButtonForEachStatus.set_Enable(/* … */);
        if (x8 == 0) goto B23;

    B22:
        CallIndirect(x9);

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        ScreenLayerOtherProfileBase.IsEnabledMysekaiButton(/* … */);
        if (x21 == 0) goto B30;
        UnityEngine.Behaviour.set_enabled(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        // cmp w22, #7
        if (ArmCondition.EQ) goto B28;
        if ((w0 & (1UL << 0)) == 0) goto B28;

    B27:
        return;

    B28:
        if (x8 == 0) goto B30;
        CallIndirect(x9);
        return;

    B30:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B29;
        if (x9 == 0) goto B29;
        if (x0 == 0) goto B29;
        _ = AnotherUserConfig.FriendRequestStatus;
        if (w0 == 0) goto B13;
        // cmp w0, #1
        if (ArmCondition.NE) goto B14;
        // cmp w8, #3
        goto B15;

    B13:
        goto B15;

    B14:

    B15:
        FriendUtility.GetApprovalStatusTypeOf(/* … */);
        if (x0 == 0) goto B29;
        FriendButtonForEachStatus.Refresh(/* … */);
        // cmp w20, #3
        if (ArmCondition.NE) goto B19;
        if (x0 == 0) goto B29;
        goto B21;

    B19:
        if (x0 == 0) goto B29;
        // cmp w20, #0

    B21:
        FriendButtonForEachStatus.set_Enable(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B29;
        FriendButtonForEachStatus.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        ScreenLayerOtherProfileBase.EnabledCommunityReportButton(/* … */);
        ScreenLayerOtherProfileBase.ActiveBlockListButton(/* … */);
        TailCall(Sekai.ScreenLayerOtherProfileBase.SetupGotoMysekaiButton);

    B29:
        UnresolvedCall();
    }

    private void OnPushedFriendButton()
    {
        // Async MoveNext: 1076 bytes, 72 blocks, 28 conditional branches.
        // Async call: Sekai.FriendButtonForEachStatus.Refresh x1
        // Async call: Sekai.FriendButtonForEachStatus.set_Enable x1
        // Async call: Sekai.FriendUtility.ExecuteForApprovalStatus x1
        // Async call: Sekai.FriendUtility.GetApprovalStatusTypeOf x2
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Generated implementations: 2, 1088 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask OnWillExitAsync()
    {
        // Async MoveNext: 1888 bytes, 114 blocks, 44 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: Sekai.ScreenLayer.ScreenWillExitDone x1
        // Async call: Sekai.ScreenManager.IsActiveScreen x1
        // Async call: Sekai.ScreenManager.RemoveScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.UserProfileView.DisposeMoviesAsync x1
        // Async call: System.String.Format x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1900 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetActiveFillCover(bool isShow)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    private void SetupGotoMysekaiButton()
    {
        // Generated implementations: 3, 824 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerOtherProfileBase.IsEnabledMysekaiButton(/* … */);
        if (x20 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B4:
        UnresolvedCall();
    }

    private void ShowUpdateBlockListResultDialog(bool isBlock)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #0
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B8:
        UnresolvedCall();
    }

    private FriendUtility.ApprovalStatusType UpdateFriendButtonStatus(long userId, bool canRequest)
    {
        FriendUtility.GetApprovalStatusTypeOf(/* … */);
        if (x0 == 0) goto B7;
        FriendButtonForEachStatus.Refresh(/* … */);
        // cmp w19, #3
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B7;
        goto B6;

    B4:
        if (x0 == 0) goto B7;
        // cmp w19, #0

    B6:
        FriendButtonForEachStatus.set_Enable(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public ScreenLayerOtherProfileBase.BootArgs get_LatestBootArgs()
    {
        return Result();
    }

    public Action<long> get_OnChangeBlockList()
    {
        return Result();
    }

    public Action<FriendUtility.ApprovalStatusType> get_OnFriendRequested()
    {
        return Result();
    }

    public void set_OnChangeBlockList(Action<long> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnFriendRequested(Action<FriendUtility.ApprovalStatusType> value)
    {
        TailCall(Unresolved);
    }

}
