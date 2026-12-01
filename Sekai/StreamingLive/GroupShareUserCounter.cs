// Sekai.StreamingLive.GroupShareUserCounter
namespace Sekai.StreamingLive;

class GroupShareUserCounter
{
    public GroupShareUserCounter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    private void OnReceiveShareUsersCount(string channelName, ref GroupMessagePacketData packetData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Realtime.GroupMessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B6:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x8 == 0) goto B11;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B10;
        // cmp w9, w10

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void Reset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        return;

    B4:
        UnresolvedCall();
    }

    private void SendShareUsersCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (x8 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        CP.Realtime.Group.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void Setup(LiveRoomBase room, LiveGroupBase group)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.Realtime.Group.GroupMessageReceiverHandler>(/* … */);
        if (x20 == 0) goto B7;
        CP.Realtime.Group.RegisterMessageReceiver(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        return;

    B7:
        UnresolvedCall();
    }

    public void Stop()
    {
        return;
    }

    public void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();

    B16:
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s2
        if (ArmCondition.LT) goto B14;
        StreamingLive.GroupShareUserCounter.SendShareUsersCount(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        // cmp w8, #2
        if (ArmCondition.LT) goto B14;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = StreamingLive.GroupShareUserCounter.Count;
        // cmp w22, w0
        if (ArmCondition.EQ) goto B14;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B15;
        CallIndirect(x9);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public int get_Count()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        goto B5;

    B12:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return Result();

    B14:
        UnresolvedCall();
        goto B15;

    B15:
        // cmp w1, #1
        if (ArmCondition.NE) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public LiveGroupBase get_Group()
    {
        return Result();
    }

    public bool get_IsActive()
    {
        return Result();
    }

    public bool get_IsValid()
    {
        // cmp w8, #1
        return Result();
    }

    public LiveRoomBase get_Room()
    {
        return Result();
    }

    private void set_Group(LiveGroupBase value)
    {
        TailCall(Unresolved);
    }

    private void set_IsActive(bool value)
    {
        return;
    }

    private void set_Room(LiveRoomBase value)
    {
        TailCall(Unresolved);
    }

}
