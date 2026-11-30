// Sekai.RankLive.Realtime.LiveRoomHandler
namespace Sekai.RankLive.Realtime;

class LiveRoomHandler
{
    public LiveRoomHandler()
    {
        TailCall(System.Object..ctor);
    }

    public void ClearAllCallbacks()
    {
        TailCall(Unresolved);
    }

    public void Send(Request<LiveRoomStatusDefine.MessageId> request, bool isReliable = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B5:
        if (w8 == 0) goto B13;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.LogError(/* … */);
        return;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        goto B6;

    B14:
        UnresolvedCall();
    }

    public Action<ResponseStatus, Response<LiveRoomStatusDefine.MessageId>> get_Response()
    {
        return Result();
    }

    public void set_Response(Action<ResponseStatus, Response<LiveRoomStatusDefine.MessageId>> value)
    {
        TailCall(Unresolved);
    }

}
