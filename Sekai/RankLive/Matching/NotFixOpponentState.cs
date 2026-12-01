// Sekai.RankLive.Matching.NotFixOpponentState
namespace Sekai.RankLive.Matching;

class NotFixOpponentState
{
    public NotFixOpponentState(MatchingState parentState)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B24;
        UnresolvedCall();
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B24;
        if (x20 == 0) goto B24;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        if (x9 != 0) goto B16;
        goto B19;

    B15:
        if (x9 == 0) goto B19;

    B16:

    B17:
        // cmp x11, x22
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        RankLive.Matching.NotFixOpponentState.SafeDisconnect(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B25:
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B21;
        if (x19 == 0) goto B21;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B22;
        if (x9 != 0) goto B15;
        goto B18;

    B14:
        if (x9 == 0) goto B18;

    B15:

    B16:
        // cmp x11, x21
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        TailJumpIndirect(x3);

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    private void OnReceiveDisconnectResponse(ResponseStatus status, Response<MatchMakeDefine.MessageId> response)
    {
        if (x2 == 0) goto B10;
        // cmp w8, #4
        if (ArmCondition.NE) goto B8;
        // cmp w1, #0xc8
        if (ArmCondition.NE) goto B9;

    B8:
        return;

    B9:
        TailCall(Sekai.RankLive.Matching.NotFixOpponentState.SafeDisconnect);

    B10:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

    private UniTask RecoverToTopState()
    {
        // Async MoveNext: 1308 bytes, 93 blocks, 36 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo x1
        // Async call: Sekai.RankLive.Matching.ScreenLayerRankLiveMatching.ChangeStateTo x2
        // Async call: Sekai.RankLive.Matching.ScreenLayerRankLiveMatching.PlayNotFixedOpponentNoticeView x1
        // Async call: Sekai.RankMatchUtility.IsCurrentlyPlayableInSession x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1328 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SafeDisconnect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();

    B31:
        if ((w8 & (1UL << 0)) == 0) goto B35;
        if (w8 == 0) goto B36;

    B33:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;

    B34:
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.DisconnectRequest>(/* … */);
        if (x19 == 0) goto B13;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B38;

    B35:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;

    B37:
        return;

    B11:

    B38:
        TailJumpIndirect(x4);

    B13:
        UnresolvedCall();
    }

}
