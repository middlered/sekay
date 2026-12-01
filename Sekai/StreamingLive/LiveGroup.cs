// Sekai.StreamingLive.LiveGroup
namespace Sekai.StreamingLive;

class LiveGroup
{
    public LiveGroup()
    {
        TailCall(Sekai.SuperVirtualLive.LiveGroupBase..ctor);
    }

    protected override void CreateMatchingCondition()
    {
        return;
    }

    protected override void CreateReentryMatchingCondition(int scheduleId)
    {
        return;
    }

    protected override int GetChannelApiPlayerCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        // cmp w9, #1
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B7;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Count);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private int GetPaidCondition()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B8;
        if (x19 == 0) goto B8;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        SuperVirtualLive.LiveGroupBase.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    protected override void JoinCore(string groupId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        StreamingLive.LiveGroup.GetPaidCondition(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B8;
        _ = ClientConfig.StreamingLive.LiveGroupNamePaid;
        goto B9;

    B7:
        TailCall(CP.Realtime.Group.StaticJoinSerial);

    B8:
        _ = ClientConfig.StreamingLive.LiveGroupNameFree;

    B9:
        UnresolvedCall();
        System.String.Format(/* … */);
        CP.Realtime.Group.StaticJoinSerial(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    protected override void OnJoinGroup(string groupId)
    {
        SuperVirtualLive.LiveGroupBase.OnJoinGroup(/* … */);
        if (x19 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        return;

    B5:
        UnresolvedCall();
    }

    private void OnReceivePenlightTalkAggregationRequest(string channelName, ref GroupMessagePacketData packetData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Realtime.GroupMessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SendPenlightTalkAggregationRequest(PenlightTalkAggregationRequest request)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Group.IsJoined;
        if (w0 == 0) goto B11;
        CP.MessagePackSerializerEx.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B12;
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

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public override void Setup(LiveRoomBase roomBase)
    {
        SuperVirtualLive.LiveGroupBase.Setup(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.StreamingLive.GroupShareUserCounter.Setup);

    B2:
        UnresolvedCall();
    }

    public override void Update()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.StreamingLive.GroupShareUserCounter.Update);

    B5:
        UnresolvedCall();
    }

    public int get_ShareUserCount()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.StreamingLive.GroupShareUserCounter.get_Count);

    B5:
        UnresolvedCall();
    }

    public bool get_ShareUserCountIsValid()
    {
        if (x8 == 0) goto B5;
        // cmp w8, #1
        return Result();

    B5:
        UnresolvedCall();
    }

}
