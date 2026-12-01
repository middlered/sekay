// Sekai.RankLive.Realtime.MatchingRoomHandler
namespace Sekai.RankLive.Realtime;

class MatchingRoomHandler
{
    public MatchingRoomHandler(Func<IMatchingRoomHandler> roomHandler)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void ClearAllCallbacks()
    {
        TailCall(Unresolved);
    }

    public void Send(Request<MatchingRoomStatusDefine.MessageId> request, bool isReliable = false)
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

    B2:
        if (x21 == 0) goto B69;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #3
        if (ArmCondition.NE) goto B70;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B32;
        if (x8 == 0) goto B43;
        if ((w8 & (1UL << 0)) == 0) goto B44;

    B8:
        if (w8 == 0) goto B45;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.LogUtility.LogError);

    B14:
        // cmp x9, x8
        if (ArmCondition.EQ) goto B25;
        if (x8 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B17:
        if (w8 == 0) goto B41;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();

    B24:
        goto B59;

    B25:
        if (x8 == 0) goto B56;
        CallIndirect(x9);
        if (x22 == 0) goto B56;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B67;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B74;

    B32:
        if (x8 == 0) goto B47;
        CallIndirect(x9);
        if (x19 == 0) goto B47;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B65;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B68;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B44:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B56:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();
        UnresolvedCall();

    B58:

    B59:
        CallConstructor<RankLive.Realtime.Response<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B55;
        CallIndirect(x9);

    B55:
        return;

    B47:
        if (x8 == 0) goto B61;
        if ((w8 & (1UL << 0)) == 0) goto B62;

    B49:
        if (w8 == 0) goto B63;

    B50:
        if ((w8 & (1UL << 0)) != 0) goto B52;

    B51:
        UnresolvedCall();

    B52:
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        CP.LogUtility.LogError(/* … */);
        return;

    B61:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B49;

    B62:
        UnresolvedCall();
        if (w8 != 0) goto B50;

    B63:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B51;
        goto B52;

    B67:

    B74:
        CallIndirect(x8);
        return;

    B65:

    B68:
        CallIndirect(x8);
        return;

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public Action<ResponseStatus, Response<MatchingRoomStatusDefine.MessageId>> get_Response()
    {
        return Result();
    }

    public void set_Response(Action<ResponseStatus, Response<MatchingRoomStatusDefine.MessageId>> value)
    {
        TailCall(Unresolved);
    }

}
