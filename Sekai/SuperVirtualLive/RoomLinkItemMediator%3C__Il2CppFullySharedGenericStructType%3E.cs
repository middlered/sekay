// Sekai.SuperVirtualLive.RoomLinkItemMediator<__Il2CppFullySharedGenericStructType>
namespace Sekai.SuperVirtualLive;

class RoomLinkItemMediator<__Il2CppFullySharedGenericStructType>
{
    public RoomLinkItemMediator(LiveMultiplayControllerBase controller, LiveRoomBase room, LiveGroupBase group)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Sekai.SuperVirtualLive.RoomLinkItemMediator<__Il2CppFullySharedGenericStructType>.Initialize);
    }

    public void ClearStack()
    {
        if (x19 == 0) goto B6;
        UnresolvedCall();
        if (w0 == 0) goto B4;
        // cmp w2, #1
        if (ArmCondition.LT) goto B5;
        TailCall(System.Array.Clear);

    B4:

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void Initialize(LiveMultiplayControllerBase controller, LiveRoomBase room, LiveGroupBase group)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    protected bool IsSendable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B9;
        SuperVirtualLive.LiveRoomBase.IsRoomLinkUser(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    protected virtual void OnReceiveFromGroup(string channelName, ref GroupMessagePacketData data)
    {
        return;
    }

    protected virtual void OnReceiveFromOtherRoom(ref MessagePacketData receiveData)
    {
        return;
    }

    public void PushStack(T data)
    {
        UnresolvedCall();
        if (x20 == 0) goto B3;
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B4;
        return;

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    protected void RegisterReceiver(int roomMessageId, int groupMessageId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CP.Realtime.Room.MessageReceiverHandler>(/* … */);
        if (x22 == 0) goto B5;
        CP.Realtime.Room.RegisterMessageReceiver(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.Group.GroupMessageReceiverHandler>(/* … */);
        if (x21 == 0) goto B5;
        TailCall(CP.Realtime.Group.RegisterMessageReceiver);

    B5:
        UnresolvedCall();
    }

    public virtual void SendToOtherRoom()
    {
        return;
    }

    protected bool ValidateBroadcastToRoom(string senderRoomId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B12;
        SuperVirtualLive.LiveRoomBase.IsRoomLinkUser(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (x8 == 0) goto B12;
        System.String.op_Equality(/* … */);

    B9:
        return Result();

    B10:
        if (x0 == 0) goto B12;
        SuperVirtualLive.LiveMultiplayControllerBase.DisconnectGroup(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

}
