// Sekai.SuperVirtualLive.LobbyRoom
namespace Sekai.SuperVirtualLive;

class LobbyRoom
{
    public LobbyRoom()
    {
        TailCall(Sekai.SuperVirtualLive.LobbyRoomBase..ctor);
    }

    public override void Initialize()
    {
        TailCall(Sekai.SuperVirtualLive.LobbyRoomBase.Initialize);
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
