// Sekai.RankLive.Realtime.MatchingPlayerStatusHandler
namespace Sekai.RankLive.Realtime;

class MatchingPlayerStatusHandler
{
    public MatchingPlayerStatusHandler(Func<IPlayerStatus> playerStatusProvider, Func<MultiplayCore> coreProvider)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void ClearAllCallbacks()
    {
        TailCall(Unresolved);
    }

    private void HandleNotConnectedRequest(Request<MatchingPlayerStatusDefine.MessageId> request)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

    private void Log(string message)
    {
        return;
    }

    public void Send(Request<MatchingPlayerStatusDefine.MessageId> request, bool isReliable = false)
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

    B2:
        if (x8 == 0) goto B8;
        CallIndirect(x9);
        if (x22 == 0) goto B8;
        if (x8 == 0) goto B22;
        CallIndirect(x9);
        if (w8 == 0) goto B23;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        goto B35;

    B8:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B10:
        if (w8 == 0) goto B20;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:

    B16:
        CP.LogUtility.LogError(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B22:
        if (w8 != 0) goto B6;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;

    B24:
        if (x23 == 0) goto B57;
        _ = CP.Realtime.MultiplayCore<object>.IsConnected;
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if (x20 == 0) goto B57;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B39;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B37;
        // cmp w8, #1
        if (ArmCondition.NE) goto B41;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B53;

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        goto B17;

    B37:
        // cmp x9, x8
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();
        goto B17;

    B39:
        // cmp x9, x8
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();
        goto B17;

    B41:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B47;
        if ((w8 & (1UL << 0)) == 0) goto B48;

    B43:
        if (w8 == 0) goto B49;

    B44:
        if ((w8 & (1UL << 0)) == 0) goto B50;

    B45:
        if (w8 == 0) goto B51;

    B46:
        goto B16;

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B48:
        UnresolvedCall();
        if (w8 != 0) goto B44;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B45;

    B50:
        UnresolvedCall();
        if (w8 != 0) goto B46;

    B51:
        UnresolvedCall();
        goto B46;

    B52:

    B53:
        CallIndirect(x8);
        // cmp x9, x8
        if (ArmCondition.EQ) goto B56;
        if (x21 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.UpdateMyPlayerStatusResponse>(/* … */);
        CallIndirect(x8);
        goto B17;

    B56:
        UnresolvedCall();
        goto B17;

    B57:
        UnresolvedCall();
    }

    public Action<ResponseStatus, Response<MatchingPlayerStatusDefine.MessageId>> get_Response()
    {
        return Result();
    }

    public void set_Response(Action<ResponseStatus, Response<MatchingPlayerStatusDefine.MessageId>> value)
    {
        TailCall(Unresolved);
    }

}
