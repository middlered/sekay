// Sekai.StreamingLive.LobbyController
namespace Sekai.StreamingLive;

class LobbyController
{
    public LobbyController()
    {
        TailCall(Sekai.SuperVirtualLive.LobbyControllerBase..ctor);
    }

    public override void CheckGoToAfterEvent()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B68;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B68;

    B6:
        ScreenManager.GetCurrentUIScreenType(/* … */);
        // cmp w0, #0x6e
        if (ArmCondition.NE) goto B80;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B68;
        ScreenManager.ExistsDialog(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B80:
        return;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B68;
        if (x22 == 0) goto B43;
        if (x20 == 0) goto B51;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x8 == 0) goto B68;
        // cmp w12, w11
        if (ArmCondition.LO) goto B68;
        // cmp x10, x9
        if (ArmCondition.NE) goto B68;
        if (x21 == 0) goto B80;
        if ((w8 & (1UL << 0)) != 0) goto B94;
        UnresolvedCall();

    B94:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B68;
        if ((w8 & (1UL << 0)) == 0) goto B96;

    B83:
        _ = StreamingLive.LobbyController.MultiplayController;
        if (x0 == 0) goto B68;
        _ = StreamingLive.LobbyMultiplayController.Room;
        if (x0 == 0) goto B68;
        SuperVirtualLive.RoomBase.GetScheduleId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B68;
        MasterDataManager.GetMasterVirtualLiveSchedule(/* … */);
        if (x0 == 0) goto B68;
        SuperVirtualLive.LobbyFieldController.EnableIconTap(/* … */);
        _ = StreamingLive.LobbyController.MultiplayController;
        if (x0 == 0) goto B68;
        if (x8 == 0) goto B68;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B90;
        UnresolvedCall();

    B90:
        // cmp w24, #1
        TailCall(Sekai.StreamingLive.Utility.StreamingLiveUtility.ShowEnterStreamingLiveDialog);

    B43:
        if (x8 == 0) goto B60;
        if ((w8 & (1UL << 0)) == 0) goto B61;

    B45:
        if (w8 == 0) goto B62;

    B46:
        if ((w8 & (1UL << 0)) != 0) goto B48;

    B47:
        UnresolvedCall();

    B48:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        goto B86;

    B51:
        if (x8 == 0) goto B64;
        if ((w8 & (1UL << 0)) == 0) goto B65;

    B53:
        if (w8 == 0) goto B66;

    B54:
        if ((w8 & (1UL << 0)) != 0) goto B56;

    B55:
        UnresolvedCall();

    B56:
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:

    B86:
        TailCall(CP.LogUtility.LogError);

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B45;

    B61:
        UnresolvedCall();
        if (w8 != 0) goto B46;

    B62:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B47;
        goto B48;

    B96:
        // cmp w8, #1
        if (ArmCondition.HI) goto B80;
        if (w8 == 0) goto B83;
        // cmp w8, #0x63
        if (ArmCondition.EQ) goto B83;
        // cmp w8, #3
        if (ArmCondition.NE) goto B80;
        goto B83;

    B64:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B53;

    B65:
        UnresolvedCall();
        if (w8 != 0) goto B54;

    B66:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B55;
        goto B56;

    B68:
        UnresolvedCall();
    }

    public override void CheckGoToLive()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B67;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B67;

    B6:
        ScreenManager.GetCurrentUIScreenType(/* … */);
        // cmp w0, #0x6e
        if (ArmCondition.NE) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B67;
        ScreenManager.ExistsDialog(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B11:
        return;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B67;
        if (x23 == 0) goto B33;
        if (x20 == 0) goto B41;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x8 == 0) goto B67;
        // cmp w12, w11
        if (ArmCondition.LO) goto B67;
        // cmp x10, x9
        if (ArmCondition.NE) goto B67;
        if (x21 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B101;
        UnresolvedCall();

    B101:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B67;
        if ((w8 & (1UL << 0)) == 0) goto B104;

    B22:
        _ = StreamingLive.LobbyController.MultiplayController;
        if (x0 == 0) goto B67;
        _ = StreamingLive.LobbyMultiplayController.Room;
        if (x0 == 0) goto B67;
        SuperVirtualLive.RoomBase.GetScheduleId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B67;
        MasterDataManager.GetMasterVirtualLiveSchedule(/* … */);
        _ = StreamingLive.LobbyController.MultiplayController;
        if (x0 == 0) goto B67;
        if (x0 == 0) goto B67;
        _ = StreamingLive.NoticeGroup.IsEntranceLimitOfTicket;
        if (w0 == 0) goto B58;
        if (x22 == 0) goto B67;
        // cmp w9, #1
        if (ArmCondition.NE) goto B64;
        if (w8 != 0) goto B95;
        UnresolvedCall();

    B95:
        TailCall(Sekai.StreamingLive.Utility.StreamingLiveUtility.ShowAfterEventRecommendTicketDialog);

    B33:
        if (x8 == 0) goto B50;
        if ((w8 & (1UL << 0)) == 0) goto B51;

    B35:
        if (w8 == 0) goto B52;

    B36:
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        goto B49;

    B41:
        if (x8 == 0) goto B79;
        if ((w8 & (1UL << 0)) == 0) goto B80;

    B43:
        if (w8 == 0) goto B81;

    B44:
        if ((w8 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:

    B49:
        TailCall(CP.LogUtility.LogError);

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B51:
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B37;
        goto B38;

    B104:
        // cmp w8, #1
        if (ArmCondition.HI) goto B11;
        if (w8 == 0) goto B22;
        // cmp w8, #0x63
        if (ArmCondition.EQ) goto B22;
        // cmp w8, #3
        if (ArmCondition.NE) goto B11;
        goto B22;

    B79:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B80:
        UnresolvedCall();
        if (w8 != 0) goto B44;

    B81:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B58:
        if (x0 == 0) goto B67;
        SuperVirtualLive.LobbyFieldController.EnableIconTap(/* … */);
        _ = StreamingLive.LobbyController.MultiplayController;
        if (x0 == 0) goto B67;
        if (x8 == 0) goto B67;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B96;
        UnresolvedCall();

    B96:
        // cmp w24, #1
        TailCall(Sekai.StreamingLive.Utility.StreamingLiveUtility.ShowEnterStreamingLiveDialog);

    B64:
        if (w8 != 0) goto B97;
        UnresolvedCall();

    B97:
        TailCall(Sekai.StreamingLive.Utility.StreamingLiveUtility.ShowRecommendTicketDialog);

    B67:
        UnresolvedCall();
    }

    private void CreateUIScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B6:
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        TailCall(Sekai.ScreenManager.ChangeUIScreen);

    B11:
        UnresolvedCall();
    }

    private void DisableInput(bool disableTap = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.DisableTapScreen(/* … */);
        goto B11;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.EnableTapScreen(/* … */);

    B11:
        if (x0 == 0) goto B14;
        SuperVirtualLive.LobbyInputHandler.set_Enabled(/* … */);
        if (x0 == 0) goto B14;
        TailCall(Sekai.SuperVirtualLive.LobbyFieldController.EnableIconTap);

    B14:
        UnresolvedCall();
    }

    private void EnableInput()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.EnableTapScreen(/* … */);
        if (x0 == 0) goto B9;
        SuperVirtualLive.LobbyInputHandler.set_Enabled(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.SuperVirtualLive.LobbyFieldController.EnableIconTap);

    B9:
        UnresolvedCall();
    }

    private void GoToLive(StreamingLiveUtility.EnteringState enteringState)
    {
        // Generated implementations: 1, 48 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B109;
        // cmp w12, w11
        if (ArmCondition.LO) goto B109;
        // cmp x10, x9
        if (ArmCondition.NE) goto B109;
        if (x21 == 0) goto B109;
        if ((w8 & (1UL << 0)) != 0) goto B97;
        UnresolvedCall();

    B97:
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (w9 == 0) goto B106;
        StreamingLive.Utility.StreamingLiveUtility.HasLiveTicket(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B107;

    B12:
        StreamingLive.LobbyController.DisableInput(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();

    B62:
        if (x21 == 0) goto B109;
        // cmp w11, w10
        if (ArmCondition.LO) goto B109;
        // cmp x9, x8
        if (ArmCondition.NE) goto B109;
        if ((w8 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();

    B79:
        if (x8 == 0) goto B109;
        // cmp w12, w11
        if (ArmCondition.LO) goto B109;
        // cmp x10, x9
        if (ArmCondition.NE) goto B109;
        if (x20 == 0) goto B109;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B109;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();

    B82:
        if (x21 == 0) goto B109;
        // cmp w11, w10
        if (ArmCondition.LO) goto B109;
        // cmp x9, x8
        if (ArmCondition.NE) goto B109;
        if ((w8 & (1UL << 0)) != 0) goto B100;
        UnresolvedCall();

    B100:
        if (x9 == 0) goto B87;
        // cmp w13, w12
        if (ArmCondition.HS) goto B102;

    B87:
        goto B103;

    B102:
        // cmp x11, x10

    B103:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B109;
        StreamingLive.LobbyRoom.MoveLobbyToLive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x8 == 0) goto B109;
        // cmp w12, w11
        if (ArmCondition.LO) goto B109;
        // cmp x10, x9
        if (ArmCondition.NE) goto B109;
        if (x8 == 0) goto B109;
        TailCall(Sekai.SuperVirtualLive.LobbyControllerBase.OpenWaitingDialog);

    B106:
        UnresolvedCall();
        StreamingLive.Utility.StreamingLiveUtility.HasLiveTicket(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B107:
        if (w8 != 0) goto B108;
        UnresolvedCall();

    B108:
        TailCall(Sekai.StreamingLive.Utility.StreamingLiveUtility.ShowRecommendTicketDialog);

    B109:
        UnresolvedCall();
    }

    private void OnFinishMoveRoom(MoveRoomResult result)
    {
        // Generated implementations: 3, 432 bytes total.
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
        SuperVirtualLive.LobbyControllerBase.CloseWaitingDialog(/* … */);
        StreamingLive.LobbyController.EnableInput(/* … */);
        if (w20 == 0) goto B21;
        // cmp w20, #0x32
        if (ArmCondition.NE) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B30;
        // cmp w12, w11
        if (ArmCondition.LO) goto B30;
        // cmp x10, x9
        if (ArmCondition.NE) goto B30;
        if (x19 == 0) goto B30;
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x22 != 0) goto B18;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B18:
        if (x19 == 0) goto B30;
        ScreenManager.Show1ButtonDialog<object>(/* … */);

    B20:
        return;

    B21:
        if (x0 == 0) goto B30;
        SuperVirtualLive.LobbyPlayerController.ReadyForLive(/* … */);
        StreamingLive.LobbyController.DisableInput(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.ContinueWith(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B25:
        // cmn w8, #2
        if (ArmCondition.LO) goto B20;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        CP.Realtime.ActionLogger.Log(/* … */);
        if (x0 == 0) goto B30;
        TailCall(Sekai.SuperVirtualLive.MultiplayControllerBase.ShowDisconnectErrorDialog);

    B30:
        UnresolvedCall();
    }

    private UniTask OnGotoLiveFinished(bool isSuccess)
    {
        // Async MoveNext: 1508 bytes, 94 blocks, 39 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.APIManager.WaitAllAPIFinished x1
        // Async call: Sekai.StreamingLive.NoticeGroup.Exit x1
        // Async call: Sekai.SuperVirtualLive.LobbyControllerBase.RequestScene x1
        // Async call: Sekai.VirtualLiveBootData.SetUpColorfulPassItemMaster x1
        // Async call: System.Action..ctor x1
        // Generated implementations: 3, 1528 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnReceiveAnnouceText(uint noticeNo, OperationNoticeAnnouceData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        return;

    B4:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (w9 == 0) goto B16;
        TailCall(Sekai.StreamingLive.Utility.StreamingLiveUtility.ShowOperationMessage);

    B16:
        UnresolvedCall();
        TailCall(Sekai.StreamingLive.Utility.StreamingLiveUtility.ShowOperationMessage);

    B8:
        UnresolvedCall();
    }

    private void OnReceiveEmergency(uint noticeNo, NoticeGroup.EmergencyType emergencyType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #2
        if (ArmCondition.NE) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B13;
        UserDataManager.AddTemporaryCache(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B13;
        // cmp w11, w10
        if (ArmCondition.LO) goto B13;
        // cmp x9, x8
        if (ArmCondition.NE) goto B13;
        TailCall(Sekai.SuperVirtualLive.MultiplayControllerBase.ForceExitRoom);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void OnReceiveStageState(uint noticeNo, NoticeGroup.StageState stageState)
    {
        return;
    }

    private UniTask PlayEnterLobbyCutscene(CancellationToken token)
    {
        // Async MoveNext: 2748 bytes, 189 blocks, 72 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ScreenLayerStreamingLiveLobbyCutscene.DisableSkip x1
        // Async call: Sekai.ScreenManager.WhiteIn x1
        // Async call: Sekai.ScreenManager.WhiteOut x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.StreamingLive.LobbyController.DisableInput x1
        // Async call: Sekai.StreamingLive.LobbyController.EnableInput x1
        // Async call: Sekai.StreamingLive.LobbyController.SetUICutsceneState x2
        // Async call: Sekai.StreamingLive.LobbyCutscenePlayer.SetActiveCutscene x2
        // Async call: Sekai.StreamingLive.Utility.StreamingLiveUtility.SetReadEnterCutscene x1
        // Async call: Sekai.StreamingLiveLocalCacheData.LoadFromStorage x1
        // Async call: Sekai.SuperVirtualLive.LobbyCamera.ActivateCutscene x2
        // Async call: Sekai.SuperVirtualLive.LobbyFieldController.SetViewUIContents x2
        // Async call: System.Action..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 2780 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlayExitLobbyCutscene()
    {
        // Async MoveNext: 1496 bytes, 98 blocks, 37 conditional branches.
        // Async call: Sekai.ScreenLayerStreamingLiveLobbyCutscene.DisableSkip x1
        // Async call: Sekai.StreamingLive.LobbyController.DisableInput x2
        // Async call: Sekai.StreamingLive.LobbyController.SetUICutsceneState x1
        // Async call: Sekai.StreamingLive.LobbyCutscenePlayer.SetActiveCutscene x2
        // Async call: Sekai.StreamingLive.LobbyCutscenePlayer.Stop x1
        // Async call: Sekai.SuperVirtualLive.LobbyCamera.ActivateCutscene x1
        // Async call: Sekai.SuperVirtualLive.LobbyFieldController.SetViewUIContents x1
        // Async call: System.Action..ctor x1
        // Generated implementations: 3, 1536 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PlayLobbyCutscene()
    {
        if (x0 == 0) goto B3;
        StreamingLive.LobbyCutscenePlayer.SetActiveCutscene(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.StreamingLive.LobbyCutscenePlayer.PlayLoop);

    B3:
        UnresolvedCall();
    }

    protected override void PreExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        SuperVirtualLive.LobbyControllerBase.PreExit(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B62;

    B61:
        if (x23 != 0) goto B6;
        goto B44;

    B4:
        UnresolvedCall();
        SuperVirtualLive.LobbyControllerBase.PreExit(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B61;

    B62:
        UnresolvedCall();
        if (x23 == 0) goto B44;

    B6:
        // cmp w11, w10
        if (ArmCondition.LO) goto B44;
        // cmp x9, x8
        if (ArmCondition.NE) goto B44;
        if ((w8 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();

    B65:
        if (x0 == 0) goto B44;
        // cmp w11, w10
        if (ArmCondition.LO) goto B44;
        // cmp x10, x9
        if (ArmCondition.NE) goto B44;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();

    B70:
        if (x20 == 0) goto B44;
        // cmp w11, w10
        if (ArmCondition.LO) goto B44;
        // cmp x9, x8
        if (ArmCondition.NE) goto B44;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B44;
        // cmp w11, w10
        if (ArmCondition.LO) goto B44;
        // cmp x9, x8
        if (ArmCondition.NE) goto B44;
        CP.Realtime.Room.DestroySpawnedNetworkObjectAll(/* … */);
        if (w9 == 0) goto B56;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;

    B25:
        if (x0 == 0) goto B27;

    B74:
        StreamingLive.LobbyCutscenePlayer.Dispose(/* … */);

    B27:
        if (x0 == 0) goto B76;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B76;
        TailCall(System.Threading.CancellationTokenSource.Dispose);

    B76:
        return;

    B56:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B32:
        if (x8 == 0) goto B44;
        if (w8 == 0) goto B79;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B37;
        goto B40;

    B79:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B40;

    B37:
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B44;
        UnresolvedCall();

    B40:
        if (x0 == 0) goto B44;
        SuperVirtualLive.PlayerManager.DestroyAllPlayers(/* … */);
        if (x0 == 0) goto B44;
        SuperVirtualLive.PlayerManager.Destroy(/* … */);
        if (x0 != 0) goto B74;
        goto B27;

    B44:
        UnresolvedCall();
    }

    private void SetUICutsceneState(bool isCutscene, bool useSkip, Action onSkip)
    {
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w21 == 0) goto B9;
        if (x0 == 0) goto B11;
        TailCall(Sekai.ScreenLayerStreamingLiveLobbyCutscene.StartCutscene);

    B9:
        if (x0 == 0) goto B11;
        TailCall(Sekai.ScreenLayerStreamingLiveLobbyCutscene.StopCutscene);

    B11:
        UnresolvedCall();
    }

    public override UniTask StartLobby()
    {
        // Async MoveNext: 4992 bytes, 320 blocks, 119 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.ScreenManager.FadeIn x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.StreamingLive.LobbyController.CreateUIScreen x1
        // Async call: Sekai.StreamingLive.LobbyCutscenePlayer..ctor x1
        // Async call: Sekai.StreamingLive.LobbyCutscenePlayer.PlayLoop x1
        // Async call: Sekai.StreamingLive.LobbyCutscenePlayer.SetActiveCutscene x1
        // Async call: Sekai.StreamingLive.LobbyCutscenePlayer.Setup x1
        // Async call: Sekai.StreamingLive.LobbyMultiplayController.CreateInstance x1
        // Async call: Sekai.StreamingLive.LobbyMultiplayController.get_InNoiceGroup x1
        // Async call: Sekai.StreamingLive.NoticeGroup.RequestSync x1
        // Async call: Sekai.StreamingLive.Utility.StreamingLiveUtility.ShowKickoutMessage x1
        // Async call: Sekai.SuperVirtualLive.LobbyControllerBase.Initialize x1
        // Async call: Sekai.SuperVirtualLive.LobbyControllerBase.PreSetupMultiplayController x1
        // Async call: Sekai.SuperVirtualLive.LobbyControllerBase.ShowTutorialDialog x1
        // Async call: Sekai.SuperVirtualLive.MatchingController.Destroy x1
        // Async call: Sekai.SuperVirtualLive.MatchingController.get_Exsits x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.GameObject..ctor x1
        // Async call: UnityEngine.GameObject.get_transform x3
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x3
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x1
        // Async call: UnityEngine.Transform.set_localPosition x1
        // Async call: UnityEngine.Transform.set_parent x1
        // Generated implementations: 2, 5004 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void Update()
    {
        TailCall(Sekai.SuperVirtualLive.LobbyControllerBase.Update);
    }

    public LobbyMultiplayController get_MultiplayController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp w12, w11
        if (ArmCondition.HS) goto B5;

    B4:
        return Result();

    B5:
        // cmp x10, x9
        return Result();
    }

}
