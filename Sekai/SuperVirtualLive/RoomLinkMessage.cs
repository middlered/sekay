// Sekai.SuperVirtualLive.RoomLinkMessage
namespace Sekai.SuperVirtualLive;

class RoomLinkMessage
{
    public RoomLinkMessage(LiveMultiplayControllerBase controller, LiveRoomBase room, LiveGroupBase group)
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
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        CP.Realtime.GroupMessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        SuperVirtualLive.RoomLinkItemMediator<__Il2CppFullySharedGenericStructType>.ValidateBroadcastToRoom(/* … */);
        if (w0 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B9;
        // cmp w8, #0x3e7
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B9;
        _ = ApplicationLocalSettings.VirtualLiveOtherRoomMessage;
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B8;
        CallIndirect(x9);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected override void OnReceiveFromOtherRoom(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B10;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B10;
        _ = ApplicationLocalSettings.VirtualLiveOtherRoomMessage;
        if (w0 == 0) goto B9;
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        CallIndirect(x9);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Push(string userId, string userName, VirtualLiveCurrencyType currencyType, int quantity, string message, bool isAnonymous)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        SuperVirtualLive.LiveRoomBase.IsRoomLinkUser(/* … */);
        if (w0 == 0) goto B5;
        CallConstructor<SuperVirtualLive.LiveRoomBase.ChatMessageStack>(/* … */);
        SuperVirtualLive.RoomLinkItemMediator<__Il2CppFullySharedGenericStructType>.PushStack(/* … */);

    B5:
        return;

    B6:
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (x20 == 0) goto B24;
        // cmp w0, w8
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x1 != 0) goto B29;
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w25, #1
        if (ArmCondition.LT) goto B25;
        goto B16;

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);

    B15:
        if (ArmCondition.EQ) goto B25;

    B16:
        CP.ArrayUtility.WeightedPick(/* … */);
        SuperVirtualLive.RoomLinkItemMediator<__Il2CppFullySharedGenericStructType>.IsSendable(/* … */);
        if (w0 == 0) goto B15;
        if (x0 == 0) goto B24;
        _ = SuperVirtualLive.LiveGroupBase.IsValidLiveGroup;
        if (w0 == 0) goto B15;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B24;
        // cmp w27, #0x3e7
        CP.Realtime.Group.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (x22 != 0) goto B14;

    B24:
        UnresolvedCall();

    B25:
        SuperVirtualLive.RoomLinkItemMediator<__Il2CppFullySharedGenericStructType>.ClearStack(/* … */);

    B26:
        return;
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.SuperVirtualLive.RoomLinkItemMediator<__Il2CppFullySharedGenericStructType>.RegisterReceiver);
    }

    public Action<string, string, VirtualLiveCurrencyType, int, string, bool> get_OnReceiveOtherMessageItem()
    {
        return Result();
    }

    public void set_OnReceiveOtherMessageItem(Action<string, string, VirtualLiveCurrencyType, int, string, bool> value)
    {
        TailCall(Unresolved);
    }

}
