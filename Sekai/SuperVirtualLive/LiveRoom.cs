// Sekai.SuperVirtualLive.LiveRoom
namespace Sekai.SuperVirtualLive;

class LiveRoom
{
    public LiveRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 == 0) goto B4;
        TailCall(CP.Realtime.Room..ctor);

    B4:
        UnresolvedCall();
        TailCall(CP.Realtime.Room..ctor);
    }

    public override void Initialize()
    {
        TailCall(Sekai.SuperVirtualLive.LiveRoomBase.Initialize);
    }

    public override void TakeOver(Room source, MonoBehaviour executor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        CP.Realtime.Room.TakeOver(/* … */);
        TailCall(Sekai.SuperVirtualLive.RoomBase.SetupMasterData);

    B6:
        UnresolvedCall();
    }

}
