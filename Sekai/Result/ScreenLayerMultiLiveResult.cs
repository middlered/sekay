// Sekai.Result.ScreenLayerMultiLiveResult
namespace Sekai.Result;

class ScreenLayerMultiLiveResult
{
    public ScreenLayerMultiLiveResult()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<FSM.StateMachine<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerLiveResultBase..ctor);
    }

    private List<int> BuildCompetitiveScores(MultiPlayCommonLiveClearData data)
    {
        // Generated implementations: 1, 224 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        if (x8 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x20 != 0) goto B13;
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.InvalidOperationException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private ScoreRank CalculateSoloScoreRank(ScoreRankType scoreRank, MultiPlayCommonLiveClearData data, List<int> competitiveCalculateTypeMemberScores)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (w8 == 0) goto B11;
        Result.ScreenLayerMultiLiveResult.GetMyCompetitiveScore(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(Sekai.Core.Live.ScoreGaugeCalculator.GetScoreRank);

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        MusicUtility.GetScoreRankStr(/* … */);
        TailCall(Sekai.MusicUtility.ScoreRankStrToEnum);

    B14:
        UnresolvedCall();
    }

    private void CancelAutoDisconnect()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B4;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        TailCall(Unresolved);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void ChangeStateTo(ScreenLayerMultiLiveResult.ResultState toState)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void CheckPrivateRoom()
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
        if (w8 == 0) goto B9;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        // cmp w0, #0
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B10;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B9:
        TailCall(Sekai.Result.ScreenLayerMultiLiveResult.TransitionHome);

    B10:
        UnresolvedCall();
    }

    private UserMultiLiveClearScoreResponse FindMyScore(UserMultiLiveClearResponse response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x19 == 0) goto B18;
        if (x0 == 0) goto B8;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B16;

    B8:
        if (x0 == 0) goto B10;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B16;

    B10:
        if (x0 == 0) goto B12;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B16;

    B12:
        if (x0 == 0) goto B14;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B16;

    B14:
        if (x9 == 0) goto B17;
        // cmp x10, x8

    B16:
        return Result();

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    private void FinishProcess()
    {
        TailCall(Sekai.Result.ScreenLayerMultiLiveResult.CheckPrivateRoom);
    }

    private int GetMyCompetitiveScore(MultiPlayCommonLiveClearData data, List<int> competitiveCalculateTypeMemberScores)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        if (x0 == 0) goto B16;

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        // cmp x24, x8
        if (ArmCondition.EQ) goto B14;
        if (x0 != 0) goto B5;
        goto B16;

    B13:
        return Result();

    B14:
        if (x19 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B16:
        UnresolvedCall();
    }

    private UserMultiLiveClearScoreRequest GetSelfUserScoreRequest()
    {
        // Generated implementations: 1, 64 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B6;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B16;

    B6:
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B8:
        if (w8 == 0) goto B27;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:

    B14:
        CP.LogUtility.LogError(/* … */);

    B15:
        return Result();

    B16:
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        MultiLive.MultiLiveRoomBase.GetPlayerInfo(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B29;
        if (x8 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B21:
        if (w8 == 0) goto B48;

    B22:
        if ((w8 & (1UL << 0)) == 0) goto B49;

    B23:
        if (w8 == 0) goto B50;

    B24:
        goto B14;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B29:
        UnresolvedCall();
        CallConstructor<UserMultiLiveClearScoreRequest>(/* … */);
        System.Int64.Parse(/* … */);
        if (x19 == 0) goto B75;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B51;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x22 == 0) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B61;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        goto B15;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B49:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B50:
        UnresolvedCall();
        goto B24;

    B51:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B75;
        if (x0 == 0) goto B54;
        UnresolvedCall();
        if (x0 == 0) goto B77;

    B54:
        if (w8 == 0) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B57;
        UnresolvedCall();
        if (x0 == 0) goto B77;

    B57:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B76;
        UnresolvedCall();
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        goto B74;

    B61:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B75;
        if (x0 == 0) goto B64;
        UnresolvedCall();
        if (x0 == 0) goto B77;

    B64:
        if (w8 == 0) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B67;
        UnresolvedCall();
        if (x0 == 0) goto B77;

    B67:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B76;
        UnresolvedCall();
        if (x20 == 0) goto B70;
        UnresolvedCall();
        if (x0 == 0) goto B77;

    B70:
        // cmp w8, #2
        if (ArmCondition.LS) goto B76;
        UnresolvedCall();
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:

    B74:
        CP.LogUtility.LogError(/* … */);
        goto B15;

    B75:
        UnresolvedCall();

    B76:
        UnresolvedCall();

    B77:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override bool IsPlayingResultVoice()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    protected override APIErrorHandleActionAssign LiveResultAPIErrorHandler(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B10;
        if (x8 == 0) goto B25;
        // cmp w8, #0x199
        if (ArmCondition.NE) goto B18;
        if (x20 == 0) goto B25;
        if (x8 == 0) goto B25;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;

    B9:
        TailJumpIndirect(x3);

    B10:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B12:
        if (w8 == 0) goto B21;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);

    B18:
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B23:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        TailJumpIndirect(x2);

    B25:
        UnresolvedCall();
    }

    protected override APIErrorHandleActionAssign LiveResultAlreadyEndErrorHandler()
    {
        // Generated implementations: 2, 504 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        MultiLive.MultiLiveRoomBase.UpdateMyPlayerBasicInfo(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        ScreenLayerLiveResultBase.ShowLiveAlreadyEndDialog(/* … */);
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    private void OnAllPlayerFinishedLive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Result.ScreenLayerMultiLiveResult.GetSelfUserScoreRequest(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.MultiLive.MatchingRoom.ReadyResult);

    B5:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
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

    B2:
        ScreenLayerLiveResultBase.OnBoot(/* … */);
        _ = MultiLive.LiveMultiLiveController.Instance;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        _ = MultiLive.LiveMultiLiveController.Instance;
        if (x0 == 0) goto B68;
        CheerfulCarnival.MultiplayControllerBase<object>.DestroyObject(/* … */);

    B7:
        Result.ScreenLayerMultiLiveResult.SetupMatchingController(/* … */);
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B63;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B64;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B65;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B66;
        ScreenLayerLoading.SetMultiLiveResultText(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus(/* … */);
        if (x0 == 0) goto B67;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if ((w0 & (1UL << 0)) == 0) goto B60;
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B70;
        MultiLive.MatchingRoom.FinishedLive(/* … */);
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B72;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoom;
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if (x8 == 0) goto B98;
        if (x0 == 0) goto B99;
        MultiLive.MultiLiveRoomBase.GetPrivateRoomNumber(/* … */);

    B24:
        UnresolvedCall();
        CallConstructor<System.Random>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        if (x8 == 0) goto B74;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B76;
        if (x20 == 0) goto B76;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        if (x8 == 0) goto B78;
        if (x8 == 0) goto B79;
        if (x8 == 0) goto B80;
        // cmp w20, w9
        if (ArmCondition.HS) goto B81;
        if (x8 != 0) goto B39;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B100;
        if (x8 == 0) goto B101;
        if (x8 == 0) goto B102;
        if (x8 == 0) goto B103;

    B39:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B82;
        if (x8 == 0) goto B83;
        if (x8 == 0) goto B84;
        if (x8 == 0) goto B85;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B86;
        if (x8 == 0) goto B87;
        if (x8 == 0) goto B88;
        if (x8 == 0) goto B89;
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        MusicUtility.GetUserMusicResult(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B90;
        if (x8 == 0) goto B91;
        if (x8 == 0) goto B92;
        if (x8 == 0) goto B93;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B94;
        if (x8 == 0) goto B95;
        if (x8 == 0) goto B96;
        if (x8 == 0) goto B97;
        MusicUtility.GetUserMusicResult(/* … */);
        if (x20 == 0) goto B61;

    B59:
        return;

    B60:
        ScreenLayer.ScreenBootDone(/* … */);
        goto B59;

    B61:
        return;

    B62:
        UnresolvedCall();
        goto B169;

    B63:
        UnresolvedCall();
        goto B169;

    B64:
        UnresolvedCall();
        goto B169;

    B65:
        UnresolvedCall();
        goto B169;

    B66:
        UnresolvedCall();
        goto B169;

    B67:
        UnresolvedCall();
        goto B169;

    B68:
        UnresolvedCall();
        goto B169;

    B69:
        UnresolvedCall();
        goto B169;

    B70:
        UnresolvedCall();
        goto B169;

    B71:
        UnresolvedCall();
        goto B169;

    B72:
        UnresolvedCall();
        goto B169;

    B73:
        UnresolvedCall();
        goto B169;

    B74:
        UnresolvedCall();
        goto B169;

    B75:
        UnresolvedCall();
        goto B169;

    B76:
        UnresolvedCall();
        goto B169;

    B77:
        UnresolvedCall();
        goto B169;

    B78:
        UnresolvedCall();
        goto B169;

    B79:
        UnresolvedCall();
        goto B169;

    B80:
        UnresolvedCall();
        goto B169;

    B81:
        UnresolvedCall();
        goto B169;

    B82:
        UnresolvedCall();
        goto B169;

    B83:
        UnresolvedCall();
        goto B169;

    B84:
        UnresolvedCall();
        goto B169;

    B85:
        UnresolvedCall();
        goto B169;

    B86:
        UnresolvedCall();
        goto B169;

    B87:
        UnresolvedCall();
        goto B169;

    B88:
        UnresolvedCall();
        goto B169;

    B89:
        UnresolvedCall();
        goto B169;

    B90:
        UnresolvedCall();
        goto B169;

    B91:
        UnresolvedCall();
        goto B169;

    B92:
        UnresolvedCall();
        goto B169;

    B93:
        UnresolvedCall();
        goto B169;

    B94:
        UnresolvedCall();
        goto B169;

    B95:
        UnresolvedCall();
        goto B169;

    B96:
        UnresolvedCall();
        goto B169;

    B97:
        UnresolvedCall();
        goto B169;

    B98:
        UnresolvedCall();
        goto B169;

    B99:
        UnresolvedCall();
        goto B169;

    B100:
        UnresolvedCall();
        goto B169;

    B101:
        UnresolvedCall();
        goto B169;

    B102:
        UnresolvedCall();
        goto B169;

    B103:
        UnresolvedCall();
        goto B169;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;

    B160:
        // cmp w1, #1
        if (ArmCondition.NE) goto B170;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B168;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B164;
        UnresolvedCall();

    B164:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B166;
        UnresolvedCall();

    B166:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B59;
        ScreenLayer.ScreenBootDone(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        Multiplay.MultiLiveUtility.ShowErrorDisconnectedDialog(/* … */);
        TailCall(Unresolved);

    B168:
        UnresolvedCall();
        UnresolvedCall();

    B169:
        UnresolvedCall();

    B170:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickNotFoundChoiceDialogRoom()
    {
        TailCall(Sekai.Result.ScreenLayerMultiLiveResult.TransitionHome);
    }

    private void OnClickReliveDialogCancel()
    {
        TailCall(Sekai.Result.ScreenLayerMultiLiveResult.TransitionHome);
    }

    private void OnClickReliveDialogOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B22;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B22;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if (w0 == 0) goto B14;
        EventUtility.GetMasterEventInSession(/* … */);
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if ((w0 & (1UL << 0)) != 0) goto B21;
        EventUtility.IsPlayableEvent(/* … */);
        if (w0 == 0) goto B21;
        if (x20 == 0) goto B22;
        // cmp w8, #2
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.EventUtility.ShowStartCheerfulCarnivalAnnounceDialog);

    B14:
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B22;
        MultiLive.MultiLiveRoomMatchingController.StartPrivateRoom(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B21:
        TailCall(Sekai.Result.ScreenLayerMultiLiveResult.TransitionPrivateRoom);

    B22:
        UnresolvedCall();
    }

    private void OnClickToEventTopButton()
    {
        // Generated implementations: 1, 172 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        Result.ScreenLayerMultiLiveResult.StampEnd(/* … */);
        if (x0 != 0) goto B6;
        goto B21;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        Result.ScreenLayerMultiLiveResult.StampEnd(/* … */);
        if (x0 == 0) goto B21;

    B6:
        CallIndirect(x9);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B21;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        ScreenManager.ClearScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        ScreenManager.PushScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B17;
        if (x20 == 0) goto B18;

    B15:
        if (x19 == 0) goto B21;

    B16:
        TailCall(Sekai.ScreenManager.ShowBackground);

    B17:
        UnresolvedCall();
        if (x20 != 0) goto B15;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B16;

    B21:
        UnresolvedCall();
    }

    private void OnErrorDisconnected()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        // cmp w8, #2
        if (ArmCondition.NE) goto B4;
        goto B8;

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.EQ) goto B8;

    B4:
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        ScreenLayer.ScreenBootDone(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Multiplay.MultiLiveUtility.ShowErrorDisconnectedDialog(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B8:
        return;
    }

    public void OnEventResultEnd()
    {
        TailCall(Sekai.Result.ScreenLayerMultiLiveResult.CheckPrivateRoom);
    }

    protected override void OnExitScene()
    {
        TailCall(Sekai.ScreenLayerLiveResultBase.OnExitScene);
    }

    protected override void OnExitStart()
    {
        TailCall(Sekai.ScreenLayerLiveResultBase.OnExitStart);
    }

    protected override void OnExited()
    {
        TailCall(Sekai.ScreenLayerLiveResultBase.OnExited);
    }

    protected override void OnFinishAllScreen()
    {
        if (w8 == 0) goto B2;
        Result.ScreenLayerMultiLiveResult.StampEnd(/* … */);
        TailCall(Sekai.ScreenLayerLiveResultBase.TransitionEventResult);

    B2:
        TailCall(Sekai.Result.ScreenLayerMultiLiveResult.CheckPrivateRoom);
    }

    private void OnFinishErrorDialog()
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
        ScreenManager.ChangeUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.ReleaseLoadingScreen(/* … */);
        Result.ScreenLayerMultiLiveResult.StampEnd(/* … */);
        if (x0 == 0) goto B10;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B16;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();

    B10:
        _ = MultiLive.LiveMultiLiveController.Instance;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B12:
        _ = MultiLive.LiveMultiLiveController.Instance;
        if (x0 == 0) goto B16;
        TailJumpIndirect(x2);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerLiveResultBase.OnFinishStartAnimation(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B12;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B6:
        if (x0 == 0) goto B18;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B18;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B12:
        if (w8 == 0) goto B14;

    B13:
        return;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Multiplay.MultiLiveUtility.ShowErrorDisconnectedDialog(/* … */);
        TailCall(Unresolved);

    B18:
        UnresolvedCall();
    }

    private void OnFinishUserMultiLiveClearAPI(APICore<UserMultiLiveClearRequest, UserMultiLiveClearResponse> param)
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
        if (x23 == 0) goto B166;
        if (x8 == 0) goto B166;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B165;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        ScreenLayerLiveResultBase.SetHasActiveEvent(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        // cmp w19, #0
        CallIndirect(x9);
        if (x8 == 0) goto B166;
        if (x0 == 0) goto B166;
        MultiLive.MultiLiveRoomBase.UpdateMyPlayerBasicInfo(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MultiPlayCommonLiveClearData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Result.ScreenLayerMultiLiveResult.FindMyScore(/* … */);
        Result.ScreenLayerMultiLiveResult.BuildCompetitiveScores(/* … */);
        if (x8 == 0) goto B166;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        MusicUtility.GetScoreRankStr(/* … */);
        MusicUtility.ScoreRankStrToEnum(/* … */);
        Result.ScreenLayerMultiLiveResult.GetMyCompetitiveScore(/* … */);
        LiveSettingData.LoadFromStorage(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (x0 == 0) goto B166;
        _ = MasterMusicDifficulty.MusicDifficulty;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (w8 != 0) goto B28;
        if (x25 == 0) goto B166;

    B28:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (w8 == 0) goto B33;
        if (x25 != 0) goto B34;
        goto B166;

    B33:
        if (x25 == 0) goto B166;

    B34:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        if (x8 == 0) goto B166;
        System.Enum.ToString(/* … */);
        if (x24 == 0) goto B166;
        UnresolvedCall();
        CallConstructor<Result.MultiLiveMusicInfo.Data>(/* … */);
        if (x0 == 0) goto B166;
        Result.MultiLiveMusicInfo.SetData(/* … */);
        UnresolvedCall();
        CallConstructor<Result.MultiLiveScoreSummary.Data>(/* … */);
        if (x0 == 0) goto B166;
        Result.MultiLiveScoreSummary.SetData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (w8 == 0) goto B50;
        if (x8 == 0) goto B166;

    B50:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        if (x8 == 0) goto B53;
        // cmp w8, #0
        goto B54;

    B53:

    B54:
        UnresolvedCall();
        CallConstructor<Result.MultiLivePartyScoreDetail.Data>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B166;
        Result.MultiLivePartyScoreDetail.SetData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        if (x8 == 0) goto B166;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B166;
        Result.SoloLiveScoreResult.SetData(/* … */);
        if (x19 == 0) goto B166;
        if (x0 == 0) goto B166;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B166;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B166;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B166;
        _ = UserMultiLiveClearResponse.ScoreRank;
        Result.ScreenLayerMultiLiveResult.CalculateSoloScoreRank(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (w8 != 0) goto B68;
        if (x0 == 0) goto B166;
        Result.SoloLiveScoreResult.ShowScoreRank(/* … */);

    B68:
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B166;
        if (w8 == 0) goto B81;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (x0 == 0) goto B166;
        Result.SoloLiveScoreResult.ShowFastRateFlick(/* … */);

    B81:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        UnresolvedCall();
        CallConstructor<Result.LiveReward.Data>(/* … */);
        if (x0 == 0) goto B166;
        Result.LiveReward.SetData(/* … */);
        if (w8 != 0) goto B89;
        UnresolvedCall();

    B89:
        DeckUtility.GetMainDeck(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        UnresolvedCall();
        CallConstructor<Result.ExpReward.Data>(/* … */);
        if (x0 == 0) goto B166;
        Result.ExpReward.SetData(/* … */);
        if (x0 == 0) goto B106;
        MasterEvent.IsPlayableEvent(/* … */);
        if (w0 == 0) goto B106;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        if ((w8 & (1UL << 0)) != 0) goto B97;
        UnresolvedCall();

    B97:
        UnresolvedCall();
        if (w8 == 0) goto B99;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if (w0 == 0) goto B102;

    B99:
        if (x19 == 0) goto B166;
        if (x10 != 0) goto B104;
        goto B166;

    B102:
        if (x19 == 0) goto B166;
        if (x10 == 0) goto B166;

    B104:
        UnresolvedCall();
        CallConstructor<Result.EventResult.Data>(/* … */);
        if (x0 == 0) goto B166;
        Result.EventResult.SetData(/* … */);

    B106:
        Result.ScreenLayerMultiLiveResult.SetupResultCharacter3D(/* … */);
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (w8 == 0) goto B119;
        _ = EventUtility.CheckExistInSession;
        if (w0 == 0) goto B120;
        EventUtility.GetMasterEventInSession(/* … */);
        EventUtility.GetEventState(/* … */);
        // cmp w8, #1
        if (ArmCondition.HI) goto B120;
        UnresolvedCall();
        CallConstructor<EventLiveResult.EventResultContent.ViewData>(/* … */);
        if (x22 == 0) goto B166;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        UnresolvedCall();
        UnresolvedCall();
        goto B120;

    B119:

    B120:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B166;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        System.Int32.ToString(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        AdjustManager.TrackEvent(/* … */);
        ScreenLayerLiveResultBase.CheckFinishedScreenBootDone(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        if (w8 == 0) goto B140;
        if (w8 != 0) goto B138;
        UnresolvedCall();

    B138:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B166;
        ScreenManager.Show1ButtonDialog<object>(/* … */);

    B140:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B166;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if (w0 == 0) goto B148;
        if (x8 == 0) goto B166;
        if (x0 == 0) goto B166;
        _ = MultiLive.MultiLiveRoomBase.MyPlayerIsPurePrivateRoomMember;
        if ((w0 & (1UL << 0)) != 0) goto B148;
        Multiplay.MultiLiveUtility.GetResultAutoDisconnectTime(/* … */);
        if (x0 == 0) goto B166;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x22 == 0) goto B166;
        CheerfulCarnival.MultiplayControllerBase<object>.TimeToDisconnect(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B148:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B165;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (x21 == 0) goto B165;
        if (w8 == 0) goto B165;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        // cmp w19, #0
        InheritLimitData.Add(/* … */);

    B165:
        return;

    B166:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerLiveResultBase.OnInitComponent(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B13;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B6:
        if (x0 == 0) goto B14;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        Result.ResultCharacter3D.MovePosition(/* … */);
        if (x0 == 0) goto B14;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void OnInterruptionAPI()
    {
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        TailCall(Sekai.MultiLive.MultiLiveRoomMatchingController.LeaveRoom);

    B3:
        UnresolvedCall();
    }

    private void OnJoinFailed()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B3:
        ScreenLayer.ScreenBootDone(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Multiplay.MultiLiveUtility.ShowErrorDisconnectedDialog(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B6:
        return;
    }

    private void OnJoinRoom()
    {
        TailCall(Sekai.Result.ScreenLayerMultiLiveResult.TransitionPrivateRoom);
    }

    private void OnMatchingFailed(ErrorReason reason)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnProgressEvent()
    {
        EventUtility.GetMasterEventInSession(/* … */);
        EventUtility.IsPlayableEvent(/* … */);
        if (w0 == 0) goto B4;
        if (x20 == 0) goto B5;
        // cmp w8, #2
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.Result.ScreenLayerMultiLiveResult.TransitionHome);

    B4:
        TailCall(Sekai.Result.ScreenLayerMultiLiveResult.CheckPrivateRoom);

    B5:
        UnresolvedCall();
    }

    public void OnRewardEnd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Result.ScreenLayerMultiLiveResult.StampEnd(/* … */);
        if (x0 == 0) goto B9;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B9;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B8:
        Result.ScreenLayerMultiLiveResult.CheckPrivateRoom(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        TailCall(Sekai.ScreenLayerLiveResultBase.OnScreenStart);
    }

    private void OnStartResult(MultiLiveRoomResult roomResult)
    {
        // Generated implementations: 1, 112 bytes total.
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

    B2:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B36;
        UnresolvedCall();
        CallConstructor<UserLiveCharacterArchiveVoiceModel>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        if (x8 == 0) goto B37;
        ResultUtility.GetUnreadPlayedCutInVoiceGroupIds(/* … */);
        if (x20 == 0) goto B37;
        if (x0 == 0) goto B37;
        if (x8 == 0) goto B37;
        // cmp w9, #0
        UnresolvedCall();
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoom;
        if (w0 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<UserPrivateRoomSettings>(/* … */);
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        System.Enum.ToString(/* … */);
        if (x21 == 0) goto B37;
        UnresolvedCall();
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerLowerLimit;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerUpperLimit;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        if (w0 == 0) goto B30;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        MultiLive.MultiLiveRoomBase.GetCustomRoomSettingData(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x23 != 0) goto B29;
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();

    B30:
        if (x0 == 0) goto B37;
        UnresolvedCall();

    B32:
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        MultiLive.MatchingRoom.GetLiveId(/* … */);
        UnresolvedCall();
        CallConstructor<PutUserMultiLiveClearAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B37;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);

    B36:
        return;

    B37:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B9:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B10:
        UnresolvedCall();
    }

    private void PreProcessExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Result.ScreenLayerMultiLiveResult.StampEnd(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        TailCall(Sekai.CheerfulCarnival.MultiplayControllerBase<object>.Destroy);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void SetActiveToEventTopButton(bool isActive)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B2:
        UnresolvedCall();
    }

    private void SetupMatchingController()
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

    B2:
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        MultiLive.MultiLiveRoomMatchingController.SetupFromLive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        _ = MultiLive.MultiLiveRoomMatchingController.RoomAdapter;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        _ = MultiLive.MultiLiveRoomMatchingController.RoomAdapter;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B13;
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
    }

    private void SetupResultCharacter3D(UserMultiLiveClearScoreResponse myScore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Random>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x21 == 0) goto B31;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        // cmp w21, w9
        if (ArmCondition.HS) goto B32;
        if (x8 == 0) goto B14;
        goto B19;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B31;
        ResultUtility.GetLiveClearVoiceType(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x9 == 0) goto B31;
        if (x0 == 0) goto B31;
        MultiLive.MatchingRoom.GetLiveId(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B31;
        Result.ResultCharacter3D.SetData(/* … */);
        return;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
    }

    protected override void SetupResultStateMachine(bool isPlayableEvent, bool isEventMaintenance)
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
        if (x0 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.MultiScoreSummaryState>(/* … */);
        if (x21 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.MultiPartyScoreSummaryState>(/* … */);
        if (x21 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.MultiScoreDetailState>(/* … */);
        if (x21 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.MultiItemRewardState>(/* … */);
        if (x21 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.MultiExpRewardState>(/* … */);
        if (x21 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (w20 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<Result.State.MultiEventResultState>(/* … */);
        if (x20 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private IEnumerator ShowResultLoadingMessage()
    {
        // Generated implementations: 6, 1240 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void StampEnd()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B11;
        ScreenLayerStamp.AllowStampReceive(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.RemoveScreen(/* … */);
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    public void StampSetup(ScreenLayerStamp.StampSetMode mode, MultiLiveStamp.StampSize size)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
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
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        ScreenLayerStamp.AllowStampReceive(/* … */);
        if (x0 == 0) goto B11;
        ScreenLayerStamp.SetStampSize(/* … */);
        if (x8 == 0) goto B11;
        TailCall(Sekai.Result.ScreenLayerMultiLiveResult.UpdateStampPosition);

    B11:
        UnresolvedCall();
    }

    private void TransitionHome()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        Result.ScreenLayerMultiLiveResult.StampEnd(/* … */);
        if (x0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        Result.ScreenLayerMultiLiveResult.StampEnd(/* … */);
        if (x0 == 0) goto B13;

    B6:
        CallIndirect(x9);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B13;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.ScreenManager.ChangeUIScreen);

    B13:
        UnresolvedCall();
    }

    private void TransitionPrivateRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        MultiLive.MatchingRoom.ReStartLive(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.ClearScreenStack(/* … */);
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B11;
        // cmp w8, #2
        if (ArmCondition.NE) goto B11;
        if (w8 != 0) goto B13;
        goto B12;

    B11:
        if (w8 != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.PushScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.PushScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.PushScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        TailCall(Sekai.ScreenManager.ChangeUIScreen);

    B18:
        UnresolvedCall();
    }

    public void UpdateStampPoint(ScreenLayerStamp.StampSetMode mode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;
        // cmp w20, #3
        if (ArmCondition.EQ) goto B17;
        // cmp w20, #1
        if (ArmCondition.NE) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x21 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B12;

    B11:
        // cmp x22, x8
        if (ArmCondition.GE) goto B22;

    B12:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x8 == 0) goto B23;
        // cmp w24, w9
        if (ArmCondition.HS) goto B24;
        if (x0 == 0) goto B23;
        ScreenLayerStamp.RegisterRect(/* … */);
        goto B11;

    B17:
        ScreenLayerStamp.RegisteredRectClear(/* … */);
        if (x20 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;

    B20:
        if (x0 == 0) goto B23;
        ScreenLayerStamp.RegisterRect(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B20;

    B22:
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    private void UpdateStampPosition(ScreenLayerStamp.StampSetMode mode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #3
        if (ArmCondition.EQ) goto B16;
        // cmp w20, #1
        if (ArmCondition.NE) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x21 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B11;

    B10:
        // cmp x22, x8
        if (ArmCondition.GE) goto B22;

    B11:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x8 == 0) goto B23;
        // cmp w24, w9
        if (ArmCondition.HS) goto B24;
        if (x0 == 0) goto B23;
        ScreenLayerStamp.RegisterRect(/* … */);
        goto B10;

    B16:
        if (x0 == 0) goto B23;
        ScreenLayerStamp.RegisteredRectClear(/* … */);
        if (x20 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;

    B20:
        if (x0 == 0) goto B23;
        ScreenLayerStamp.RegisterRect(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B20;

    B22:
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    public Nullable<ScoreRank> get_CalculatedScoreRank()
    {
        return Result();
    }

    public EventResult get_EventResult()
    {
        return Result();
    }

    public ExpReward get_ExpReward()
    {
        return Result();
    }

    public LiveReward get_LiveReward()
    {
        return Result();
    }

    public MultiLivePartyScoreDetail get_MultiLivePartyScoreDetail()
    {
        return Result();
    }

    public MultiLiveScoreSummary get_MultiLiveScoreSummary()
    {
        return Result();
    }

    public MultiLiveMusicInfo get_MusicInfo()
    {
        return Result();
    }

    public ResultCharacter3D get_ResultCharacterModel()
    {
        return Result();
    }

    public SoloLiveScoreResult get_SoloLiveScoreResult()
    {
        return Result();
    }

    public ScoreRankType get_SoloScoreRankType()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private void set_CalculatedScoreRank(Nullable<ScoreRank> value)
    {
        return;
    }

}
