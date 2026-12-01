// Sekai.RankLive.Matching.FindOpponentState
namespace Sekai.RankLive.Matching;

class FindOpponentState
{
    public FindOpponentState(MatchingState parent)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    private UniTask GoToFixOpponentState()
    {
        // Async MoveNext: 1236 bytes, 90 blocks, 40 conditional branches.
        // Async call: Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo x1
        // Async call: Sekai.RankLive.Matching.FindOpponentView.ChangeToNextAnimation x1
        // Async call: Sekai.RankMatchUtility.UpdateLocalCachePenaltyReport x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Generated implementations: 2, 1248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnClickFixOpponentButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B54:
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B27;
        _ = RankLive.Realtime.RankMatchRoomMatchingController.IsMasterClient;
        if (w0 == 0) goto B57;
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.DecideMusicDifficultyRequest>(/* … */);
        if (x20 == 0) goto B27;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);

    B57:
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.UpdatePlayerStatusRequest>(/* … */);
        if (x20 == 0) goto B27;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (x8 == 0) goto B27;
        return;

    B27:
        UnresolvedCall();
    }

    public void OnDisconnected(MatchMakeDefine.DisconnectReason reason)
    {
        if (x0 == 0) goto B11;
        RankMatchUtility.SelfDisconnectBeforeLiveStart(/* … */);
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B7;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B7:
        return;

    B8:
        if (x0 == 0) goto B11;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B11;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    public void OnDissolution()
    {
        if (x19 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B73:
        if (x0 == 0) goto B67;
        // cmp x8, #0
        if (ArmCondition.LE) goto B103;
        UnresolvedCall();
        if (x8 == 0) goto B67;
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        RankLive.Matching.MatchingView.ShowFindOpponentView(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x8 == 0) goto B67;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B67;
        if (x8 == 0) goto B67;
        if (x8 == 0) goto B67;
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        MasterDataManager.GetMasterRankMatchSeason(/* … */);
        if (x8 == 0) goto B67;
        if ((w9 & (1UL << 0)) == 0) goto B81;
        goto B107;

    B103:
        if ((w8 & (1UL << 0)) != 0) goto B105;
        UnresolvedCall();

    B105:
        if (x0 == 0) goto B67;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        goto B111;

    B81:

    B107:
        RankMatchUtility.DecideMusicDifficultyId(/* … */);
        if (x8 == 0) goto B67;
        if (x8 == 0) goto B67;
        if (x8 == 0) goto B67;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B67;
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        goto B29;

    B28:
        UnresolvedCall();
        // cmp x0, x23
        if (ArmCondition.EQ) goto B32;

    B29:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B28;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B28;
        goto B38;

    B32:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        goto B36;

    B35:
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B112;

    B36:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B35;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B35;

    B38:
        UnresolvedCall();

    B112:
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B67;
        if (x20 == 0) goto B67;
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B47;

    B46:

    B47:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B51;
        UnresolvedCall();
        if (x0 == 0) goto B68;
        if (x9 != 0) goto B52;
        goto B55;

    B51:
        if (x9 == 0) goto B55;

    B52:

    B53:
        // cmp x11, x22
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B85;
        goto B67;

    B57:
        CallIndirect(x8);
        if (x8 == 0) goto B67;

    B85:
        if (x20 == 0) goto B67;
        if ((w8 & (1UL << 0)) == 0) goto B90;
        if (w8 == 0) goto B91;

    B88:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B111;

    B62:
        if (x0 == 0) goto B67;
        TailJumpIndirect(x2);

    B90:
        UnresolvedCall();
        if (w8 != 0) goto B88;

    B91:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B62;

    B111:
        return;

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B81:
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B62;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        goto B10;

    B9:
        UnresolvedCall();
        // cmp x0, x23
        if (ArmCondition.EQ) goto B13;

    B10:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B9;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B9;
        goto B19;

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        goto B17;

    B16:
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B84;

    B17:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B16;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B16;

    B19:
        UnresolvedCall();

    B84:
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x20 == 0) goto B62;
        if (x0 == 0) goto B101;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B101;
        if (x0 == 0) goto B62;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B62;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();

    B101:
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B62;
        if (x20 == 0) goto B62;
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B41;
        UnresolvedCall();
        if (x0 == 0) goto B63;
        if (x9 != 0) goto B42;
        goto B87;

    B41:
        if (x9 == 0) goto B87;

    B42:

    B43:
        // cmp x11, x22
        if (ArmCondition.EQ) goto B88;
        if (ArmCondition.NE) goto B43;

    B87:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B89;
        goto B62;

    B88:
        CallIndirect(x8);
        if (x20 == 0) goto B62;

    B89:
        if ((w8 & (1UL << 0)) != 0) goto B91;
        UnresolvedCall();

    B91:
        if (x0 == 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w9, #3
        if (ArmCondition.NE) goto B96;
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B96:
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x19 == 0) goto B62;
        if (x0 == 0) goto B62;
        RankLive.Matching.FindOpponentView.HideRelatedView(/* … */);
        if (x0 == 0) goto B62;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B62;
        TailCall(UnityEngine.GameObject.SetActive);

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
    }

    private void OnFinishCountDown()
    {
        if (x19 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void OnResponseRoomUpdate(ResponseStatus status, Response<MatchingRoomStatusDefine.MessageId> response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w21, #0xc8
        if (ArmCondition.NE) goto B6;
        if (x20 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B7;

    B6:
        return;

    B7:
        // cmp w8, #2
        if (ArmCondition.NE) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

}
