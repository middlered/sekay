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
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x1 != 0) goto B18;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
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

    private ConfirmCustomRoomMusicScoreCellViewData[] BuildConfirmCellDataList(MultiLivePartyInfo partyInfo)
    {
        // Generated implementations: 2, 196 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B71;
        if (x8 == 0) goto B71;
        if (x8 == 0) goto B71;
        if (x9 == 0) goto B71;
        if (x25 == 0) goto B71;
        if (x8 == 0) goto B71;
        goto B10;

    B9:
        if (x8 == 0) goto B71;

    B10:
        // cmp x26, x8
        if (ArmCondition.GE) goto B69;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B71;
        // cmp x26, x9
        if (ArmCondition.HS) goto B72;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        Result.ScreenLayerMultiLiveResult.CreateHonorInfosFromMember(/* … */);
        if (x27 == 0) goto B71;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);

    B19:
        UnresolvedCall();
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B71;
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B71;
        MultiLive.MultiLiveRoomBase.GetSelectedCustomScoreId(/* … */);
        if (x0 != 0) goto B26;

    B26:
        UnresolvedCall();

    B27:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B71;

    B29:
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B50;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B54;
        goto B55;

    B32:
        if (x8 == 0) goto B71;
        if (x8 == 0) goto B71;
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B71;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B38;

    B37:
        if (x19 != 0) goto B49;

    B38:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if ((w9 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B43;
        goto B44;

    B42:
        if ((w9 & (1UL << 0)) != 0) goto B44;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B37;
        if (x20 == 0) goto B37;
        if (x19 != 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B48:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x19 == 0) goto B38;

    B49:
        Utility.UserDataUtility.GetResolvedDisplayUserName(/* … */);
        goto B53;

    B50:
        goto B56;

    B51:
        goto B56;

    B52:

    B53:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B56;

    B54:

    B55:

    B56:
        UnresolvedCall();
        CallConstructor<Dialog.ConfirmCustomRoomMusicScoreCellViewData>(/* … */);
        if (x27 == 0) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B71;
        UnresolvedCall();
        goto B9;
        goto B65;
        goto B64;
        goto B64;
        goto B64;
        goto B64;

    B64:

    B65:
        // cmp w1, #1
        if (ArmCondition.NE) goto B74;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B73;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B29;
        goto B71;

    B69:
        if (x21 == 0) goto B71;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();
        UnresolvedCall();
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
        if ((w8 & (1UL << 0)) == 0) goto B11;
        Result.ScreenLayerMultiLiveResult.GetMyCompetitiveScore(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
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
        if ((w8 & (1UL << 0)) != 0) goto B12;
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

    B12:
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        // cmp w0, #0
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B10;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B16:
        TailCall(Sekai.Result.ScreenLayerMultiLiveResult.TransitionHome);

    B10:
        UnresolvedCall();
    }

    private static HonorInfo[] CreateHonorInfosFromMember(MultiLivePartyMember member)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<UserProfileHonor>(/* … */);
        if (x21 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<UserHonorMission>(/* … */);
        if (x8 == 0) goto B29;
        if (x22 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<Honor.HonorInfo>(/* … */);
        if (x20 == 0) goto B29;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B27;
        if (x20 == 0) goto B19;
        goto B13;

    B11:
        UnresolvedCall();
        CallConstructor<Honor.HonorInfo>(/* … */);
        UnresolvedCall();

    B12:
        if (x8 == 0) goto B29;

    B13:
        // cmp x28, x9
        if (ArmCondition.GE) goto B27;
        if (x21 == 0) goto B12;
        // cmp w9, #1
        if (ArmCondition.LT) goto B12;
        UnresolvedCall();
        CallConstructor<UserProfileHonor>(/* … */);
        if (x22 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<UserHonorMission>(/* … */);
        if (x23 != 0) goto B11;
        goto B29;

    B19:
        // cmp x9, #1
        if (ArmCondition.LT) goto B27;
        goto B22;

    B21:
        // cmp x21, x9
        if (ArmCondition.GE) goto B27;

    B22:
        if (x19 == 0) goto B21;
        // cmp w10, #1
        if (ArmCondition.LT) goto B21;
        UnresolvedCall();
        CallConstructor<UserProfileHonor>(/* … */);
        if (x20 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<UserHonorMission>(/* … */);
        if (x21 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<Honor.HonorInfo>(/* … */);
        UnresolvedCall();

    B27:
        if (x20 == 0) goto B29;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B29:
        UnresolvedCall();
    }

    private UniTaskVoid ExecuteCustomScoreReviewAsync()
    {
        // Async MoveNext: 2556 bytes, 157 blocks, 72 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask x2
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.AttachExternalCancellation<__Il2CppFullySharedGenericType> x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x2
        // Async call: Sekai.ScreenLayer.ScreenWillExitDone x2
        // Async call: Sekai.Service.CustomMusicScoreReviewService..ctor x1
        // Async call: Sekai.Service.CustomMusicScoreReviewService.ExecuteAsync x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 2, 2568 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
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

    B16:
        UnresolvedCall();

    B13:
        return Result();

    B14:
        if (x19 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();
    }

    private UserMultiLiveClearScoreRequest GetSelfUserScoreRequest()
    {
        // Generated implementations: 1, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B79;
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

    B79:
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
        if (w8 != 0) goto B80;
        UnresolvedCall();

    B80:

    B81:
        CP.LogUtility.LogError(/* … */);

    B82:
        return Result();

    B16:
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        MultiLive.MultiLiveRoomBase.GetPlayerInfo(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B83;
        if (x8 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B21:
        if (w8 == 0) goto B48;

    B22:
        if ((w8 & (1UL << 0)) == 0) goto B49;

    B23:
        if (w8 == 0) goto B87;

    B24:
        goto B81;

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

    B83:
        UnresolvedCall();
        CallConstructor<UserMultiLiveClearScoreRequest>(/* … */);
        System.Int64.Parse(/* … */);
        if (x22 == 0) goto B75;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B88;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x21 == 0) goto B75;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x9 == 0) goto B75;
        if ((w9 & (1UL << 0)) == 0) goto B96;
        goto B98;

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

    B87:
        UnresolvedCall();
        goto B24;

    B88:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B75;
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
        goto B91;

    B96:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B89;

    B98:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        goto B82;

    B89:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:

    B91:
        CP.LogUtility.LogError(/* … */);
        goto B82;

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
        if (x8 == 0) goto B5;
        return Result();

    B5:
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
        // Generated implementations: 2, 508 bytes total.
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
        // Async MoveNext: 2452 bytes, 187 blocks, 59 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x7
        // Async call: Sekai.CheerfulCarnival.MultiplayControllerBase<object>.DestroyObject x1
        // Async call: Sekai.CheerfulCarnival.MultiplayControllerBase<object>.get_InRoom x1
        // Async call: Sekai.MultiLive.LiveMultiLiveController.get_Instance x2
        // Async call: Sekai.MultiLive.MatchingRoom.FinishedLive x1
        // Async call: Sekai.MultiLive.MultiLiveRoomBase.GetPrivateRoomNumber x1
        // Async call: Sekai.MultiLive.MultiLiveRoomBase.get_IsPrivateRoom x1
        // Async call: Sekai.Multiplay.MultiLiveUtility.ShowErrorDisconnectedDialog x1
        // Async call: Sekai.Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreReviewButton.SetActive x1
        // Async call: Sekai.MusicUtility.GetUserMusicResult x2
        // Async call: Sekai.Result.ScreenLayerMultiLiveResult.<>n__0 x1
        // Async call: Sekai.Result.ScreenLayerMultiLiveResult.SetupEventBreakTimeGauge x1
        // Async call: Sekai.Result.ScreenLayerMultiLiveResult.SetupMatchingController x1
        // Async call: Sekai.Result.ScreenLayerMultiLiveResult.ShowResultLoadingMessage x1
        // Async call: Sekai.ScreenLayer.ScreenBootDone x2
        // Async call: Sekai.ScreenLayerLoading.SetMultiLiveResultText x1
        // Async call: System.Action..ctor x1
        // Async call: System.Random..ctor x1
        // Async call: UnityEngine.Events.UnityAction..ctor x1
        // Async call: UnityEngine.Events.UnityEvent.AddListener x1
        // Async call: UnityEngine.Events.UnityEventBase.RemoveAllListeners x1
        // Async call: UnityEngine.MonoBehaviour.StartCoroutine x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 2464 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B174;
        UnresolvedCall();

    B174:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnClickMusicScoreReviewButton(bool isReview)
    {
        return;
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
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B13;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B12:
        ScreenLayer.ScreenBootDone(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Multiplay.MultiLiveUtility.ShowErrorDisconnectedDialog(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;

    B13:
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        Result.ScreenLayerMultiLiveResult.StampEnd(/* … */);
        TailCall(Sekai.ScreenLayerLiveResultBase.TransitionEventResult);

    B5:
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
        if (x0 == 0) goto B18;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B16;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();

    B18:
        _ = MultiLive.LiveMultiLiveController.Instance;
        if (w9 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B12:
        _ = MultiLive.LiveMultiLiveController.Instance;
        if (x0 == 0) goto B16;
        TailJumpIndirect(x2);

    B20:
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
        goto B19;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B6:
        if (x0 == 0) goto B15;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B15;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B21:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Multiplay.MultiLiveUtility.ShowErrorDisconnectedDialog(/* … */);
        TailCall(Unresolved);

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B21;

    B13:
        return;

    B15:
        UnresolvedCall();
    }

    private void OnFinishUserMultiLiveClearAPI(APICore<UserMultiLiveClearRequest, UserMultiLiveClearResponse> param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B215;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B215:
        if (x20 == 0) goto B166;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        ScreenLayerLiveResultBase.SetHasActiveEvent(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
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
        if (w8 != 0) goto B219;
        UnresolvedCall();

    B219:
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        if (x8 == 0) goto B166;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        if (x21 == 0) goto B166;

    B28:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        if (x8 == 0) goto B166;
        if ((w8 & (1UL << 0)) == 0) goto B179;
        goto B180;

    B179:

    B180:
        if (x21 == 0) goto B166;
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
        if (x8 == 0) goto B233;
        if (x9 == 0) goto B225;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B233;

    B225:
        if (x8 == 0) goto B233;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (x0 == 0) goto B166;
        MasterDataManager.GetMasterCustomMusicScoreOfficialCreatorByScoreId(/* … */);
        if (x0 == 0) goto B231;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B232;

    B231:

    B232:

    B233:
        System.Enum.ToString(/* … */);
        if (x24 == 0) goto B166;
        // cmp x8, #0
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B187;
        if (x8 == 0) goto B166;

    B187:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        if (x8 == 0) goto B53;
        goto B236;

    B53:

    B236:
        UnresolvedCall();
        CallConstructor<Result.MultiLivePartyScoreDetail.Data>(/* … */);
        if (x8 == 0) goto B240;
        if (x0 == 0) goto B239;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B240;

    B239:

    B240:
        if ((w9 & (1UL << 0)) != 0) goto B243;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B244;
        goto B245;

    B243:
        if ((w9 & (1UL << 0)) != 0) goto B245;

    B244:
        UnresolvedCall();

    B245:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B166;
        if (w8 == 0) goto B248;
        Result.ScreenLayerMultiLiveResult.BuildConfirmCellDataList(/* … */);
        UnresolvedCall();

    B248:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B166;
        Result.MultiLivePartyScoreDetail.SetData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        if (x8 == 0) goto B166;
        if ((w8 & (1UL << 0)) == 0) goto B253;
        goto B254;

    B253:
        // cmp x8, #0

    B254:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B166;
        Result.SoloLiveScoreResult.SetData(/* … */);
        if (x20 == 0) goto B166;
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
        if ((w8 & (1UL << 0)) != 0) goto B68;
        if (x0 == 0) goto B166;
        Result.SoloLiveScoreResult.ShowScoreRank(/* … */);

    B68:
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B166;
        // cmp w8, #1
        if (ArmCondition.NE) goto B81;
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
        if (x21 == 0) goto B166;
        if ((w8 & (1UL << 0)) != 0) goto B202;
        UnresolvedCall();

    B202:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B264;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if (w0 == 0) goto B265;

    B264:
        if (x20 == 0) goto B166;
        if (x10 != 0) goto B167;
        goto B166;

    B265:
        if (x20 == 0) goto B166;
        if (x10 == 0) goto B166;

    B167:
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B119;
        _ = EventUtility.CheckExistInSession;
        if (w0 == 0) goto B119;
        EventUtility.GetMasterEventInSession(/* … */);
        EventUtility.GetEventState(/* … */);
        // cmp w8, #1
        if (ArmCondition.HI) goto B120;
        UnresolvedCall();
        CallConstructor<EventLiveResult.EventResultContent.ViewData>(/* … */);
        if (x23 == 0) goto B166;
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
        if (x23 == 0) goto B166;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B140;
        if (w8 != 0) goto B269;
        UnresolvedCall();

    B269:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B166;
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
        if (x23 == 0) goto B166;
        CheerfulCarnival.MultiplayControllerBase<object>.TimeToDisconnect(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B148:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B277;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (x22 == 0) goto B277;
        if ((w8 & (1UL << 0)) == 0) goto B277;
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
        InheritLimitData.Add(/* … */);

    B277:
        if (x8 == 0) goto B165;
        if (x21 == 0) goto B280;
        Utility.UserDataUtility.GetDisplayUserName(/* … */);
        goto B298;

    B280:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (x0 == 0) goto B166;
        MasterDataManager.GetMasterCustomMusicScoreOfficialCreatorByScoreId(/* … */);
        if (x0 == 0) goto B295;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        MasterDataManager.GetMasterCustomMusicScoreOfficialCreatorProfile(/* … */);
        if (x0 == 0) goto B291;
        if (x20 == 0) goto B291;
        if (x22 == 0) goto B292;

    B288:
        if (x23 == 0) goto B293;

    B289:
        if (x8 != 0) goto B296;
        goto B166;

    B291:
        if (x22 != 0) goto B288;

    B292:
        if (x23 != 0) goto B289;

    B293:
        if (x8 != 0) goto B296;
        goto B166;

    B295:
        if (x8 == 0) goto B166;

    B296:
        if (x8 == 0) goto B166;

    B298:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B166;
        MusicScoreMaker.OutGame.Common.MusicScoreReviewButton.Setup(/* … */);
        if (x0 == 0) goto B165;
        ApiData.CustomMusicScoreLiveResultResponse.GetCustomScoreId(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B165;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (x8 == 0) goto B166;
        if (w8 != 0) goto B306;
        UnresolvedCall();

    B306:
        MusicUtility.GetCustomMusicScorePlayResult(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        UserDataManager.UpdateCustomMusicScorePlayResult(/* … */);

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

    B7:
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
        if (w0 != 0) goto B7;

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
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B6;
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
        if (x23 == 0) goto B37;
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
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B18:
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;
        goto B21;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B19:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B21:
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

    public void SetActiveMusicScoreReviewButton(bool isActive)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp x21, x8
        if (ArmCondition.NE) goto B9;

    B7:
        if (x0 == 0) goto B14;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreReviewButton.SetActive);

    B9:
        if (w19 == 0) goto B12;
        if (x0 == 0) goto B14;
        MusicScoreMaker.OutGame.Common.MusicScoreReviewButton.ShowAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B12:
        if (x0 == 0) goto B14;
        MusicScoreMaker.OutGame.Common.MusicScoreReviewButton.HideAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B14:
        UnresolvedCall();
    }

    public void SetActiveToEventTopButton(bool isActive)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetupEventBreakTimeGauge()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.EventBreakTimeController.Initialize);

    B5:
        UnresolvedCall();
    }

    private void SetupMatchingController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        MultiLive.MultiLiveRoomMatchingController.SetupFromLive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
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
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B33:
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

    public void ShowDialogIfEventBreakPointMaxed()
    {
        if (x8 == 0) goto B5;
        TailCall(Sekai.ScreenLayerLiveResultBase.ShowDialogIfEventBreakPointMaxed);

    B5:
        UnresolvedCall();
    }

    public void ShowEventBreakTimeGauge()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.EventBreakTimeController.ShowGaugeWithRefresh);

    B3:
        UnresolvedCall();
    }

    private IEnumerator ShowResultLoadingMessage()
    {
        // Generated implementations: 6, 1240 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<Result.ScreenLayerMultiLiveResult.<ShowResultLoadingMessage>d__100>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();
    }

    public void StampEnd()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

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

    B12:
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
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x21 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B11;

    B25:
        ScreenLayerStamp.RegisterRect(/* … */);

    B10:
        // cmp x22, x8
        if (ArmCondition.GE) goto B22;

    B11:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x8 == 0) goto B27;
        // cmp w24, w9
        if (ArmCondition.HS) goto B23;
        if (x0 != 0) goto B25;

    B27:
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B27;
        ScreenLayerStamp.RegisteredRectClear(/* … */);
        if (x20 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;

    B20:
        if (x0 == 0) goto B27;
        ScreenLayerStamp.RegisterRect(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B20;

    B22:
        return;

    B23:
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
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_UsedCustomMusicScore()
    {
        // cmp x8, #0
        return Result();
    }

    private void set_CalculatedScoreRank(Nullable<ScoreRank> value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 1.
}
