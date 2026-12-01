// Sekai.RankLive.Realtime.LivePlayerStatusHandler
namespace Sekai.RankLive.Realtime;

class LivePlayerStatusHandler
{
    public LivePlayerStatusHandler(IPlayerStatus playerStatusHandler, ILiveScoreSendable scoreSendHandler)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void ClearAllCallbacks()
    {
        TailCall(Unresolved);
    }

    public void Send(Request<LivePlayerStatusDefine.MessageId> request, bool isReliable = false)
    {
        // Generated implementations: 1, 388 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B41;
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

    B41:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B38;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B43;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        // cmp w11, w10
        if (ArmCondition.LO) goto B8;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B44;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x8 == 0) goto B12;
        CallIndirect(x9);

    B12:
        return;

    B43:
        TailCall(Sekai.RankLive.Realtime.LivePlayerStatusHandler.SendMyScore);

    B14:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B16:
        if (w8 == 0) goto B24;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        return;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B44:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B38;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B38;

    B32:
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B40;

    B37:
        CallIndirect(x8);
        if (x19 != 0) goto B32;

    B38:
        UnresolvedCall();

    B39:

    B40:
        TailJumpIndirect(x4);
    }

    private void SendMyScore(Request<LivePlayerStatusDefine.MessageId> request, bool reliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B16;

    B5:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogError);

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        goto B8;

    B16:
        if (x20 == 0) goto B24;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        return;

    B24:
        UnresolvedCall();
    }

    public Action<ResponseStatus, Response<LivePlayerStatusDefine.MessageId>> get_Response()
    {
        return Result();
    }

    public void set_Response(Action<ResponseStatus, Response<LivePlayerStatusDefine.MessageId>> value)
    {
        TailCall(Unresolved);
    }

}
