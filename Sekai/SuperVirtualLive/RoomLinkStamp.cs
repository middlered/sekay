// Sekai.SuperVirtualLive.RoomLinkStamp
namespace Sekai.SuperVirtualLive;

class RoomLinkStamp
{
    public RoomLinkStamp(LiveMultiplayControllerBase controller, LiveRoomBase room, LiveGroupBase group)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        CallConstructor<SuperVirtualLive.RoomLinkItemMediator<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.SuperVirtualLive.RoomLinkItemMediator<__Il2CppFullySharedGenericStructType>.RegisterReceiver);
    }

    protected override void OnReceiveFromGroup(string channelName, ref GroupMessagePacketData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        CP.Realtime.GroupMessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        SuperVirtualLive.RoomLinkItemMediator<__Il2CppFullySharedGenericStructType>.ValidateBroadcastToRoom(/* … */);
        if (w0 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B6;
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnReceiveFromOtherRoom(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B4;
        CallConstructor<Multiplay.ActionParam>(/* … */);
        CallIndirect(x8);

    B4:
        return;
    }

    public void Push(Player sender, int stampId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        SuperVirtualLive.LiveRoomBase.IsRoomLinkUser(/* … */);
        if (x20 == 0) goto B13;
        if (w0 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        CallConstructor<Multiplay.ActionParam>(/* … */);
        CallConstructor<SuperVirtualLive.LiveRoomBase.ActionStack>(/* … */);
        SuperVirtualLive.RoomLinkItemMediator<__Il2CppFullySharedGenericStructType>.PushStack(/* … */);

    B13:
        return;

    B9:
        UnresolvedCall();
    }

    public override void SendToOtherRoom()
    {
        // Generated implementations: 1, 8 bytes total.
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
        if (x20 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        CP.ArrayUtility.WeightedPick(/* … */);
        SuperVirtualLive.RoomLinkItemMediator<__Il2CppFullySharedGenericStructType>.IsSendable(/* … */);
        if (w0 == 0) goto B17;
        if (x0 == 0) goto B19;
        _ = SuperVirtualLive.LiveGroupBase.IsValidLiveGroup;
        if (w0 == 0) goto B17;
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B19;
        CP.Realtime.Group.SendMessage<__Il2CppFullySharedGenericType>(/* … */);

    B17:
        SuperVirtualLive.RoomLinkItemMediator<__Il2CppFullySharedGenericStructType>.ClearStack(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.SuperVirtualLive.RoomLinkItemMediator<__Il2CppFullySharedGenericStructType>.RegisterReceiver);
    }

    public Action<string, string, ActionParam> get_OnRecvOtherRoomStamp()
    {
        return Result();
    }

    public void set_OnRecvOtherRoomStamp(Action<string, string, ActionParam> value)
    {
        TailCall(Unresolved);
    }

}
