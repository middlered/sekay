// Sekai.MultiLive.MultiLiveRoomBase
namespace Sekai.MultiLive;

class MultiLiveRoomBase
{
    public MultiLiveRoomBase()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(CP.Realtime.Room..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(CP.Realtime.Room..ctor);
    }

    public override void AddMatchmakeCondition(EntryMatchmakeConditionPayload data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        return;

    B10:
        UnresolvedCall();
    }

    protected void AllocatePartyMemberEntities(int maxPlayer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w19, #1
        if (ArmCondition.LT) goto B6;

    B4:
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (ArmCondition.NE) goto B4;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    protected void ApplyReceivedCountDown(int sec)
    {
        if (x19 == 0) goto B10;
        // cmp w1, #0
        if (ArmCondition.LE) goto B4;
        if (x8 != 0) goto B6;
        goto B7;

    B4:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B7;

    B6:
        CallIndirect(x9);

    B7:
        return;

    B8:
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x8 != 0) goto B6;
        goto B7;

    B10:
        UnresolvedCall();
    }

    protected bool CheckAllPlayerPropertyValue(string Key, int targetValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B17;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, w19
        if (ArmCondition.EQ) goto B5;

    B14:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();
        goto B18;

    B17:
        UnresolvedCall();

    B18:

    B19:
        UnresolvedCall();
        goto B23;
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B26;
        goto B15;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected bool CheckRoomStep(int roomStep)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, w19
        return Result();

    B4:
        UnresolvedCall();
    }

    public virtual void ClearEvents()
    {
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
        TailCall(Unresolved);
    }

    public void ClearMissedCountDownEnd()
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    protected void Close()
    {
        TailJumpIndirect(x2);
    }

    public override void CloseMatchmake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if (w8 == 0) goto B26;

    B23:
        CP.Realtime.Room.RoomIdIsValid(/* … */);
        if (w0 != 0) goto B27;
        goto B29;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B26:
        UnresolvedCall();
        CP.Realtime.Room.RoomIdIsValid(/* … */);
        if (w0 == 0) goto B29;

    B27:
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B28:
        if (x20 == 0) goto B20;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B17;

    B29:
        if (x20 == 0) goto B20;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B19;

    B16:

    B17:
        TailJumpIndirect(x5);

    B18:

    B19:
        TailJumpIndirect(x5);

    B20:
        UnresolvedCall();
    }

    public bool ConsumeMissedCountDownEnd()
    {
        if (x8 == 0) goto B6;
        // cmp w9, #1
        if (ArmCondition.NE) goto B4;
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x8 == 0) goto B6;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B5;

    B4:
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    protected void CreateCommonPlayerProperty(int joinRoute)
    {
        if ((w8 & (1UL << 0)) != 0) goto B31;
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

    B31:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B26;
        if (x0 == 0) goto B26;
        CP.Realtime.SyncProperty.ClearAll(/* … */);
        if (x0 == 0) goto B26;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B26;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B26;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B16;
        Multiplay.MultiLiveUtility.CreateMyBasicInfo(/* … */);
        if (x0 == 0) goto B26;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x19 == 0) goto B26;
        goto B36;

    B16:
        if (x20 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B27;
        if (w8 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B27;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B26;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B26;

    B36:
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    protected void CreateCommonRoomProperty()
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
        if (x0 == 0) goto B29;
        CP.Realtime.SyncProperty.ClearAll(/* … */);
        if (x0 == 0) goto B29;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B29;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B29;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B29;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B29;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B29;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (w8 != 0) goto B12;

    B12:
        if (x0 == 0) goto B29;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B29;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B29;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B29;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = MultiLive.MultiLiveRoomBase.TotalPowerLowerLimit;
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B29;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = MultiLive.MultiLiveRoomBase.TotalPowerUpperLimit;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B29;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        return;

    B29:
        UnresolvedCall();
    }

    public string CreateRandomSeed()
    {
        if (x0 == 0) goto B2;
        _ = CP.Realtime.ServerTimestamp.CurrentTime;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    private IEnumerator ExecuteCountDown(float initializeSec)
    {
        // Generated implementations: 6, 508 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<MultiLive.MultiLiveRoomBase.<ExecuteCountDown>d__200>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    private IEnumerator ExecuteDisconnectCountDown(float initializeSec, Action onFinish)
    {
        // Generated implementations: 6, 540 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<MultiLive.MultiLiveRoomBase.<ExecuteDisconnectCountDown>d__163>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public CustomRoomSettingData GetCustomRoomSettingData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public Player GetMasterClient()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B20:
        goto B24;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();

    B24:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        return Result();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B25;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public MasterMultiLiveLobby GetMasterMultiLiveLobby()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterMultiLiveLobby(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public int GetPartyMemberCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Count);

    B4:
        UnresolvedCall();
    }

    public List<PlayerInfo> GetPartyMembers()
    {
        // Generated implementations: 1, 216 bytes total.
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
        if (x20 == 0) goto B20;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B20;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 == 0) goto B116;
        if (x1 == 0) goto B117;

    B112:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;

    B113:
        if (x9 == 0) goto B114;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B119;
        if (ArmCondition.NE) goto B13;

    B114:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B120;
        goto B51;

    B116:
        UnresolvedCall();
        if (x1 != 0) goto B112;

    B117:
        if (w9 != 0) goto B118;
        UnresolvedCall();

    B118:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B113;

    B20:
        UnresolvedCall();

    B119:
        CallIndirect(x9);
        if (x0 == 0) goto B51;

    B120:

    B24:
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B60;
        if (x21 == 0) goto B130;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);
        if (x8 == 0) goto B73;
        // cmp w20, w8
        if (ArmCondition.GE) goto B52;
        if (x0 == 0) goto B74;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if (x0 == 0) goto B77;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if ((w22 & (1UL << 0)) == 0) goto B46;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        WordingManager.Get(/* … */);
        goto B47;

    B46:

    B47:
        UnresolvedCall();
        if (x0 == 0) goto B76;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B75;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B78;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B79;
        UnresolvedCall();
        if (x21 != 0) goto B24;

    B51:
        UnresolvedCall();
        goto B85;

    B52:
        UnresolvedCall();
        if (x0 == 0) goto B81;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        UnresolvedCall();
        if (x20 == 0) goto B82;
        if (x0 == 0) goto B56;
        UnresolvedCall();
        if (x0 == 0) goto B84;

    B56:
        if (w8 == 0) goto B83;
        UnresolvedCall();
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        CP.LogUtility.LogError(/* … */);

    B60:
        if (x21 == 0) goto B68;

    B61:
        if (x9 == 0) goto B65;

    B63:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B66;
        if (ArmCondition.NE) goto B63;

    B65:
        UnresolvedCall();
        goto B67;

    B66:

    B67:
        CallIndirect(x8);

    B68:
        if (x20 != 0) goto B80;
        // cmp w22, #6
        if (ArmCondition.EQ) goto B71;
        if (w22 != 0) goto B72;

    B71:

    B72:
        return Result();

    B130:
        UnresolvedCall();
        goto B85;

    B73:
        UnresolvedCall();
        goto B85;

    B74:
        UnresolvedCall();
        goto B85;

    B75:
        UnresolvedCall();
        goto B85;

    B76:
        UnresolvedCall();
        goto B85;

    B77:
        UnresolvedCall();
        goto B85;

    B78:
        UnresolvedCall();
        goto B85;

    B79:
        UnresolvedCall();
        goto B85;

    B80:
        UnresolvedCall();

    B81:
        UnresolvedCall();
        goto B85;

    B82:
        UnresolvedCall();
        goto B85;

    B83:
        UnresolvedCall();
        goto B85;

    B84:
        UnresolvedCall();
        UnresolvedCall();

    B85:
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;

    B125:
        // cmp w1, #1
        if (ArmCondition.NE) goto B127;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B61;
        goto B68;

    B127:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public PlayerInfo GetPlayerInfo(string userId)
    {
        // Generated implementations: 1, 20 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<MultiLive.MultiLiveRoomBase.<>c__DisplayClass149_0>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (x22 == 0) goto B7;
        if (w8 != 0) goto B10;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>);

    B7:
        UnresolvedCall();
    }

    Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o Sekai_MultiLive_MultiLiveRoomBase__GetPlayerProperty___Il2CppFullySharedGenericType_ (Sekai_MultiLive_MultiLiveRoomBase_o* __this, CP_Realtime_Player_o* player, System_String_o* key, const MethodInfo_47D4AE0* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 == 0) goto B6;
        CP.Realtime.Room.IsValid(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        goto B13;

    B6:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B7:
        if (x23 == 0) goto B13;
        UnresolvedCall();
        if (x23 == 0) goto B16;
        if ((w9 & (1UL << 31)) != 0) goto B11;

    B11:
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B15;
        return Result();

    B13:
        // cmp x9, x8
        if (ArmCondition.NE) goto B15;
        TailCall(Unresolved);

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o Sekai_MultiLive_MultiLiveRoomBase__GetPlayerProperty___Il2CppFullySharedGenericType_ (Sekai_MultiLive_MultiLiveRoomBase_o* __this, System_String_o* userId, System_String_o* key, const MethodInfo_47D4C78* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 == 0) goto B6;
        CP.Realtime.Room.IsValid(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        goto B14;

    B6:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B7:
        if (x26 == 0) goto B17;
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x25 == 0) goto B17;
        if ((w9 & (1UL << 31)) != 0) goto B12;

    B12:
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
        return Result();

    B14:
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
        TailCall(Unresolved);

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    public int GetPrivateRoomNumber()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CP.Realtime.Room.RoomIdIsValid(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.Realtime.Room.RoomIdIsValid(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public virtual string GetRandomSeed()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    protected int GetRoomStepAsPrimitiveInt()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public string GetSelectedCustomScoreId(Player player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B6;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public string GetSelectedDifficulty(Player player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B5;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        return Result();

    B5:
        UnresolvedCall();
    }

    public string GetSelectedDifficulty(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B8;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool GetShowsRoomId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    protected long GetTimestamp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        // cmp x8, #1
        if (ArmCondition.LT) goto B5;
        TailCall(CP.Realtime.ServerTimestamp.get_CurrentTime);

    B5:
        if (w8 == 0) goto B7;
        TailCall(Sekai.TimeUtility.GetCurrentTimestamp);

    B7:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.GetCurrentTimestamp);

    B8:
        UnresolvedCall();
    }

    public string GetUserName(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x0 == 0) goto B19;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w0 == 0) goto B19;
        if (x0 == 0) goto B21;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B20;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        return Result();

    B17:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        return Result();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MultiLive.MultiLiveRoomBase.CountDownInfo>(/* … */);
        UnresolvedCall();
        CP.Realtime.Room.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.Room.MessageReceiverHandler>(/* … */);
        CP.Realtime.Room.RegisterMessageReceiver(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.Room.MessageReceiverHandler>(/* … */);
        CP.Realtime.Room.RegisterMessageReceiver(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.Room.MessageReceiverHandler>(/* … */);
        CP.Realtime.Room.RegisterMessageReceiver(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.Room.MessageReceiverHandler>(/* … */);
        CP.Realtime.Room.RegisterMessageReceiver(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.Room.MessageReceiverHandler>(/* … */);
        CP.Realtime.Room.RegisterMessageReceiver(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.Room.MessageReceiverHandler>(/* … */);
        CP.Realtime.Room.RegisterMessageReceiver(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.Room.MessageReceiverHandler>(/* … */);
        CP.Realtime.Room.RegisterMessageReceiver(/* … */);
        return;
    }

    protected void InvokeJoinWithErrorCode(byte[] payload, uint status)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Text.RegularExpressions.Regex.Match(/* … */);
        if (x0 == 0) goto B27;
        _ = System.Text.RegularExpressions.Group.Success;
        if ((w0 & (1UL << 0)) == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B28;
        System.Text.RegularExpressions.GroupCollection.get_Item(/* … */);
        if (x0 == 0) goto B29;
        _ = System.Text.RegularExpressions.Capture.Value;
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if (x8 == 0) goto B12;
        CallIndirect(x9);

    B12:
        return;

    B13:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B16:
        CP.Realtime.Room.InvokeJoinError(/* … */);
        goto B12;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogError(/* … */);
        CP.Realtime.Room.InvokeJoinError(/* … */);
        goto B12;

    B26:
        UnresolvedCall();
        goto B52;

    B27:
        UnresolvedCall();
        goto B52;

    B28:
        UnresolvedCall();
        goto B52;

    B29:
        UnresolvedCall();
        goto B52;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B51;
        UnresolvedCall();
        if (x21 == 0) goto B53;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        CP.LogUtility.LogError(/* … */);
        CP.Realtime.Room.InvokeJoinError(/* … */);
        return;

    B51:
        UnresolvedCall();
        UnresolvedCall();

    B52:

    B53:
        UnresolvedCall();
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected void InvokeMessageProperty(int messageId, bool isImmediate = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B5;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        TailJumpIndirect(x4);

    B5:
        UnresolvedCall();
    }

    public bool IsPurePrivateRoomMember(Player player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        goto B12;

    B10:
        return Result();

    B11:

    B12:
        // cmp w8, #1
        // ccmp w20, #1, #0, eq
        return Result();

    B13:
        UnresolvedCall();
    }

    protected virtual void MonitoringPlayerJoinedCount()
    {
        return;
    }

    protected virtual void OnMessageReceiveCountDown(ref MessagePacketData receiveData)
    {
        _ = CP.Realtime.Room.MasterClient;
        if (x0 == 0) goto B6;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        CP.Realtime.MessagePacketData.GetInt(/* … */);
        if (x20 == 0) goto B6;
        // cmp w0, #0
        if (ArmCondition.LE) goto B11;
        if (x8 != 0) goto B4;
        goto B5;

    B11:
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B5;

    B4:
        CallIndirect(x9);

    B5:
        return;

    B13:
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x8 != 0) goto B4;
        goto B5;

    B6:
        UnresolvedCall();
    }

    private void OnMessageReceiveCustomMusicScoreNotFound(ref MessagePacketData receiveData)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    private void OnMessageReceiveLoadingProgress(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        return;
    }

    private void OnMessageReceivePlayerLiveInfo(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x21 == 0) goto B6;
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        CallIndirect(x8);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnMessageReceivePlayerPraiseInfo(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x20 == 0) goto B6;
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        CallIndirect(x8);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnMessageReceivePlayerSkillInfo(ref MessagePacketData receiveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x20 == 0) goto B6;
        CP.Realtime.MessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        CallIndirect(x8);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnMessageReceiveStamp(ref MessagePacketData receiveData)
    {
        CP.Realtime.MessagePacketData.GetInt(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B6;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnPlayerPropertyChanged(Player target, HashSet<string> changeProps)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Realtime.Room.OnPlayerPropertyChanged(/* … */);
        if (x21 == 0) goto B13;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B8;
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B8;
        CallIndirect(x9);

    B8:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B12;
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        CallIndirect(x9);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    protected virtual void OnPlayerStatusChanged(string userId, int newStatus)
    {
        return;
    }

    protected override void OnPush(uint ver, uint cmd, byte[] payload, bool reliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B75:
        CP.Realtime.Room.OnPush(/* … */);
        // cmp w21, w8
        if (ArmCondition.EQ) goto B10;
        // cmp w21, #0xbb9
        if (ArmCondition.NE) goto B36;
        CP.Realtime.Room.ExtractReceivedBuffers(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B36;

    B6:
        if (x0 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B38;
        CallIndirect(x9);
        // cmp w21, w22
        if (ArmCondition.NE) goto B6;
        goto B36;

    B10:
        CP.Realtime.Room.ExtractReceivedBuffers(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B36;

    B12:
        if (x0 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B40;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B77;

    B16:
        if (x23 != 0) goto B78;
        goto B92;

    B77:
        // cmp x8, x9
        if (ArmCondition.NE) goto B82;
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x23 == 0) goto B92;

    B78:
        // cmp x9, x1
        if (ArmCondition.EQ) goto B79;

    B92:
        if (x0 != 0) goto B23;
        goto B41;

    B79:
        // cmp x8, x9
        if (ArmCondition.NE) goto B83;
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x0 == 0) goto B41;

    B23:
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B80:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B42;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B81:
        if ((w9 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B43;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        CallIndirect(x9);
        MultiLive.MultiLiveRoomBase.UpdateMasterMultiLiveLobbyByTotalPower(/* … */);
        // cmp w21, w22
        if (ArmCondition.NE) goto B12;

    B36:
        return;

    B37:
        UnresolvedCall();
        goto B70;

    B38:
        UnresolvedCall();
        goto B70;

    B39:
        UnresolvedCall();
        goto B70;

    B40:
        UnresolvedCall();
        goto B70;

    B41:
        UnresolvedCall();
        goto B70;

    B42:
        UnresolvedCall();
        goto B70;

    B43:
        UnresolvedCall();
        goto B70;

    B82:
        UnresolvedCall();
        goto B70;

    B83:
        UnresolvedCall();
        goto B70;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;

    B86:
        // cmp w1, #1
        if (ArmCondition.NE) goto B88;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B69;
        UnresolvedCall();
        if (x20 == 0) goto B89;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        CP.LogUtility.LogError(/* … */);
        goto B36;

    B88:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        UnresolvedCall();

    B70:

    B89:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected virtual void OnReceiveInvokeMessageCommand(int invokeMessageType)
    {
        return;
    }

    protected override void OnResponse(uint ver, uint cmd, uint status, byte[] payload, bool reliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B69:
        CP.Realtime.Room.OnResponse(/* … */);
        // cmp w22, #0xbf4
        if (ArmCondition.HI) goto B10;
        // cmp w22, #0xbd6
        if (ArmCondition.HI) goto B15;
        // cmp w8, #0xbb8
        if (ArmCondition.NE) goto B29;
        // cmp w20, #1
        if (ArmCondition.NE) goto B49;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SetupBasicData(/* … */);
        // cmp w22, #0xbb8
        CallIndirect(x9);
        if (x20 == 0) goto B63;
        if (x0 == 0) goto B65;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B65;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        CallIndirect(x9);
        goto B63;

    B10:
        // cmp w22, #0xc1c
        if (ArmCondition.HI) goto B20;
        // cmp w22, #0xbfe
        if (ArmCondition.EQ) goto B30;
        // cmp w22, #0xc08
        if (ArmCondition.EQ) goto B70;
        // cmp w22, #0xc1c
        if (ArmCondition.EQ) goto B30;
        goto B63;

    B15:
        // cmp w22, #0xbe0
        if (ArmCondition.EQ) goto B30;
        // cmp w22, #0xbea
        if (ArmCondition.EQ) goto B30;
        // cmp w22, #0xbf4
        if (ArmCondition.NE) goto B63;
        // cmp w20, #1
        if (ArmCondition.NE) goto B50;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Room.SetupBasicData(/* … */);
        CP.Realtime.Room.ExecuteOnEmptyRoomCreatedHandler(/* … */);
        goto B63;

    B20:
        // cmp w22, #0xc26
        if (ArmCondition.EQ) goto B30;
        // cmp w22, #0xc30
        if (ArmCondition.EQ) goto B70;
        // cmp w22, w8
        if (ArmCondition.NE) goto B63;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B65;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        goto B61;

    B70:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B63;
        // cmp w20, #0x66
        if (ArmCondition.EQ) goto B48;
        // cmp w20, #5
        if (ArmCondition.NE) goto B49;

    B48:
        TailCall(Sekai.MultiLive.MultiLiveRoomBase.InvokeJoinWithErrorCode);

    B29:
        // cmp w22, #0xbd6
        if (ArmCondition.NE) goto B63;

    B30:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B65;
        if (x0 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B66;

    B34:
        if (w8 == 0) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B66;

    B37:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B64;
        UnresolvedCall();
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B65;
        CallIndirect(x9);
        if (x0 == 0) goto B41;
        UnresolvedCall();
        if (x0 == 0) goto B66;

    B41:
        // cmp w8, #2
        if (ArmCondition.LS) goto B64;
        UnresolvedCall();
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        goto B62;

    B49:
        TailCall(CP.Realtime.Room.InvokeJoinError);

    B50:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B65;
        if (x0 == 0) goto B53;
        UnresolvedCall();
        if (x0 == 0) goto B66;

    B53:
        if (w8 == 0) goto B64;
        UnresolvedCall();
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B65;
        CallIndirect(x9);
        if (x0 == 0) goto B57;
        UnresolvedCall();
        if (x0 == 0) goto B66;

    B57:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B64;
        UnresolvedCall();
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:

    B61:

    B62:
        CP.LogUtility.WriteLog(/* … */);
        CP.Realtime.Room.InvokeJoinError(/* … */);

    B63:
        return;

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();

    B66:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnRoomPropertyChanged(HashSet<string> changeProps)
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

    B2:
        CP.Realtime.Room.OnRoomPropertyChanged(/* … */);
        if (x20 == 0) goto B25;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B25;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        CallIndirect(x9);

    B6:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B27;
        if (x0 == 0) goto B25;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B27;
        CallIndirect(x9);

    B27:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B16;
        if (x0 == 0) goto B25;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B14;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B15;

    B14:

    B15:

    B16:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B22;
        if (x0 == 0) goto B25;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B20;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B21;

    B20:

    B21:

    B22:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B28;
        MultiLive.MultiLiveRoomBase.SetupMasterLobbyFromRoom(/* … */);

    B28:
        return;

    B25:
        UnresolvedCall();
    }

    protected override void OnSwitchMasterClient(Player masterClient)
    {
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B8;
        // cmp w9, #1
        if (ArmCondition.NE) goto B5;
        MultiLive.MultiLiveRoomBase.StartCountDownTimer(/* … */);

    B5:
        if (x8 == 0) goto B7;
        TailJumpIndirect(x3);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public override void ScaleUpMatchmakeCondition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        TailJumpIndirect(x5);

    B10:
        UnresolvedCall();
    }

    private void SendCountDown(int sec)
    {
        TailCall(CP.Realtime.Room.SendMessage);
    }

    public virtual void SendCustomMusicScoreNotFound()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 == 0) goto B6;

    B3:
        TailCall(CP.Realtime.Room.SendMessage);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 != 0) goto B3;

    B6:
        return;
    }

    public void SendCustomRoomRule(CustomRoomSettingData customRoomSettingData, Nullable<int> totalPowerUpperLimit, Nullable<int> totalPowerLowerLimit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B11;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        CallIndirect(x9);
        return;

    B11:
        UnresolvedCall();
    }

    public virtual void SendLoadingProgress(float progress)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 == 0) goto B3;

    B6:
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SendLobbyIdAndTotalPowerLimit(int multiLiveLobbyId, Nullable<int> totalPowerLowerLimit, Nullable<int> totalPowerUpperLimit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        if (w22 == 0) goto B26;
        if (x0 == 0) goto B17;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B17;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = MultiLive.MultiLiveRoomBase.TotalPowerLowerLimit;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B17;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = MultiLive.MultiLiveRoomBase.TotalPowerUpperLimit;
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B17;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        CallIndirect(x9);

    B26:
        return;

    B17:
        UnresolvedCall();
    }

    public virtual void SendPlayerLiveInfo(PlayerLiveInfoPayload payload)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 == 0) goto B3;

    B6:
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public virtual void SendPlayerPraiseInfo(PlayerPraiseInfoPayload payload)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 == 0) goto B3;

    B6:
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected void SendPlayerProperty(int status, bool isImmediate = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        TailCall(CP.Realtime.Room.SendPlayerProperty);

    B7:
        UnresolvedCall();
    }

    public virtual void SendPlayerSkillInfo(PlayerSkillInfoPayload payload)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 == 0) goto B3;

    B6:
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SendShowsRoomId(bool showsRoomId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B8;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B8;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        TailJumpIndirect(x4);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SendStamp(int sec)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 == 0) goto B6;

    B3:
        TailCall(CP.Realtime.Room.SendMessage);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 != 0) goto B3;

    B6:
        return;
    }

    public void SetTotalPowerLimit(Nullable<int> totalPowerUpperLimit, Nullable<int> totalPowerLowerLimit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        return;

    B10:
        UnresolvedCall();
    }

    protected void SetupMasterLobby()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetMasterMultiLiveLobby(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    protected void SetupMasterLobbyFromRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterMultiLiveLobby(/* … */);
        UnresolvedCall();
        return;

    B5:
        UnresolvedCall();
    }

    public void StartCountDownTimer(float initializeSec)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B25;
        CP.SystemUtility.StopCoroutine(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B28;
        _ = ClientConfig.MultiLive.EnabledAutoDisconnectCountDownTimer;
        if (w9 == 0) goto B29;

    B27:
        System.Convert.ToBoolean(/* … */);
        if (w0 != 0) goto B11;

    B6:
        if (w8 == 0) goto B12;

    B7:
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 != 0) goto B13;

    B44:
        return;

    B28:
        UnresolvedCall();
        _ = ClientConfig.MultiLive.EnabledAutoDisconnectCountDownTimer;
        if (w9 != 0) goto B27;

    B29:
        UnresolvedCall();
        System.Convert.ToBoolean(/* … */);
        if (w0 == 0) goto B6;

    B11:
        CP.SystemUtility.StopCoroutine(/* … */);
        if (w8 != 0) goto B7;

    B12:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 == 0) goto B44;

    B13:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.NE) goto B44;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B25;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B44;
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<MultiLive.MultiLiveRoomBase.<ExecuteCountDown>d__200>(/* … */);
        if (x20 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        return;

    B25:
        UnresolvedCall();
    }

    public void StartDisconnectCountDownTimer(float initializeSec, Action onFinish)
    {
        if ((w8 & (1UL << 0)) == 0) goto B23;
        _ = ClientConfig.MultiLive.EnabledAutoDisconnectCountDownTimer;
        if (w9 == 0) goto B24;

    B22:
        System.Convert.ToBoolean(/* … */);
        if (w0 != 0) goto B6;
        goto B19;

    B23:
        UnresolvedCall();
        UnresolvedCall();
        _ = ClientConfig.MultiLive.EnabledAutoDisconnectCountDownTimer;
        if (w9 != 0) goto B22;

    B24:
        UnresolvedCall();
        System.Convert.ToBoolean(/* … */);
        if (w0 == 0) goto B19;

    B6:
        if ((w8 & (1UL << 0)) == 0) goto B28;
        _ = ClientConfig.MultiLive.EnabledAutoDisconnectCountDownTimer;
        if (w9 == 0) goto B29;

    B26:
        System.Convert.ToBoolean(/* … */);
        if (w0 != 0) goto B30;

    B27:
        if (w8 == 0) goto B18;

    B10:
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 == 0) goto B19;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<MultiLive.MultiLiveRoomBase.<ExecuteDisconnectCountDown>d__163>(/* … */);
        if (x21 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B20;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B28:
        UnresolvedCall();
        _ = ClientConfig.MultiLive.EnabledAutoDisconnectCountDownTimer;
        if (w9 != 0) goto B26;

    B29:
        UnresolvedCall();
        System.Convert.ToBoolean(/* … */);
        if (w0 == 0) goto B27;

    B30:
        CP.SystemUtility.StopCoroutine(/* … */);
        if (w8 != 0) goto B10;

    B18:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 != 0) goto B11;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    protected void StartMatchingBackgroundProcess(int executeRoomStep, Action freematchRegisterMatchmake)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B32;
        if (w8 == 0) goto B33;

    B30:
        CP.Realtime.Room.RoomIdIsValid(/* … */);
        if (w0 != 0) goto B34;
        goto B40;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B33:
        UnresolvedCall();
        CP.Realtime.Room.RoomIdIsValid(/* … */);
        if (w0 == 0) goto B40;

    B34:
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B36:
        CP.SystemUtility.StopCoroutine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<MultiLive.MultiLiveRoomBase.<WaitMatchingBackgroundProcess>d__197>(/* … */);
        if (x22 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B43;
        goto B12;

    B40:
        CP.SystemUtility.StopCoroutine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<MultiLive.MultiLiveRoomBase.<WaitMatchingBackgroundProcessPrivateRoom>d__198>(/* … */);
        if (x22 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;

    B43:
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public virtual void StopBackgroundProcess()
    {
        if (x8 == 0) goto B9;
        CP.SystemUtility.StopCoroutine(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B12;
        _ = ClientConfig.MultiLive.EnabledAutoDisconnectCountDownTimer;
        if (w9 == 0) goto B13;

    B11:
        System.Convert.ToBoolean(/* … */);
        if (w0 == 0) goto B5;

    B4:
        CP.SystemUtility.StopCoroutine(/* … */);

    B5:
        TailCall(CP.SystemUtility.StopCoroutine);

    B12:
        UnresolvedCall();
        _ = ClientConfig.MultiLive.EnabledAutoDisconnectCountDownTimer;
        if (w9 != 0) goto B11;

    B13:
        UnresolvedCall();
        System.Convert.ToBoolean(/* … */);
        if (w0 != 0) goto B4;
        goto B5;

    B9:
        UnresolvedCall();
    }

    public void StopCountDownTimer()
    {
        if (x8 == 0) goto B5;
        TailCall(CP.SystemUtility.StopCoroutine);

    B5:
        UnresolvedCall();
    }

    public void StopDisconnectCountDownTimer()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        _ = ClientConfig.MultiLive.EnabledAutoDisconnectCountDownTimer;
        if (w9 == 0) goto B10;

    B8:
        System.Convert.ToBoolean(/* … */);
        if (w0 == 0) goto B6;

    B3:
        TailCall(CP.SystemUtility.StopCoroutine);

    B9:
        UnresolvedCall();
        _ = ClientConfig.MultiLive.EnabledAutoDisconnectCountDownTimer;
        if (w9 != 0) goto B8;

    B10:
        UnresolvedCall();
        System.Convert.ToBoolean(/* … */);
        if (w0 != 0) goto B3;

    B6:
        return;
    }

    public void UpdateMasterMultiLiveLobbyByTotalPower()
    {
        // Generated implementations: 3, 136 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMasterMultiLiveLobbyMap(/* … */);
        if (x0 == 0) goto B30;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        if (x21 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B14;
        if (x21 != 0) goto B18;
        goto B15;

    B14:
        UnresolvedCall();
        if (x21 != 0) goto B18;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = MultiLive.MultiLiveRoomBase.TotalPowerLowerLimit;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerLowerLimit;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B30;
        // cmp w8, w9
        if (ArmCondition.GE) goto B24;

    B23:

    B24:
        if (x19 == 0) goto B30;
        UnresolvedCall();
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.NE) goto B29;
        if (x8 == 0) goto B30;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerLowerLimit;
        _ = MultiLive.MultiLiveRoomBase.TotalPowerUpperLimit;
        MultiLive.MultiLiveRoomBase.SendLobbyIdAndTotalPowerLimit(/* … */);

    B29:
        return;

    B30:
        UnresolvedCall();
    }

    public void UpdateMyPlayerBasicInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Multiplay.MultiLiveUtility.CreateMyBasicInfo(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(CP.Realtime.Room.SendPlayerProperty);

    B7:
        UnresolvedCall();
    }

    protected long UserIdToLong(string userId)
    {
        System.Int64.TryParse(/* … */);
        return Result();
    }

    private IEnumerator WaitMatchingBackgroundProcess(int executeRoomStep, Action freematchRegisterMatchmake)
    {
        // Generated implementations: 6, 868 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<MultiLive.MultiLiveRoomBase.<WaitMatchingBackgroundProcess>d__197>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    private IEnumerator WaitMatchingBackgroundProcessPrivateRoom(int executeRoomStep)
    {
        // Generated implementations: 6, 288 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<MultiLive.MultiLiveRoomBase.<WaitMatchingBackgroundProcessPrivateRoom>d__198>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    protected IEnumerator WaitRoomStep(int roomStep, Action onFinished)
    {
        // Generated implementations: 6, 268 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<MultiLive.MultiLiveRoomBase.<WaitRoomStep>d__193>(/* … */);
        if (x22 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public MultiLivePlayableCustomMusicScoresModel get_AllPlayersPlayableCustomMusicScores()
    {
        return Result();
    }

    public RoomStepType get_CurrentRoomStep()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public CustomRoomSettingData get_CustomRoomSetting()
    {
        return Result();
    }

    public bool get_IsCustomRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool get_IsHiddenPlayerInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // tst w20, #1
        // ccmp w8, #1, #0, eq
        return Result();

    B7:
        UnresolvedCall();
    }

    public bool get_IsMasterClient()
    {
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool get_IsPrivateRoom()
    {
        // cmp w8, #1
        return Result();
    }

    public bool get_IsPrivateRoomPublished()
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B13;

    B10:
        CP.Realtime.Room.RoomIdIsValid(/* … */);
        if (w0 == 0) goto B14;

    B11:
        return Result();

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B13:
        UnresolvedCall();
        CP.Realtime.Room.RoomIdIsValid(/* … */);
        if (w0 != 0) goto B11;

    B14:
        return Result();
    }

    public bool get_IsTournamentScoreCalculate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B7;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        // ccmp w20, #1, #0, eq
        return Result();

    B7:
        UnresolvedCall();
    }

    public PlayerPropertyConstCommon.JoinRoute get_JoinRoute()
    {
        return Result();
    }

    public LiveRuleType get_LiveRuleType()
    {
        return Result();
    }

    public MasterMultiLiveLobby get_MasterMultiLiveLobby()
    {
        return Result();
    }

    public int get_MultiLiveLobbyId()
    {
        return Result();
    }

    public MusicDifficulty[] get_MusicDifficultyTypes()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public MusicSelectionType get_MusicSelectionType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool get_MyPlayerIsPurePrivateRoomMember()
    {
        _ = CP.Realtime.Room.MyPlayer;
        TailCall(Sekai.MultiLive.MultiLiveRoomBase.IsPurePrivateRoomMember);
    }

    public Action<string> get_OnCustomMusicScoreNotFound()
    {
        return Result();
    }

    public Action get_OnDissolution()
    {
        return Result();
    }

    public Action get_OnFixedParty()
    {
        return Result();
    }

    public Action get_OnForceDissolution()
    {
        return Result();
    }

    public Action get_OnJoinComplete()
    {
        return Result();
    }

    public Action get_OnJoinFailed()
    {
        return Result();
    }

    public Action<string, float> get_OnLoadingProgress()
    {
        return Result();
    }

    public Action<string, PlayerLiveInfoPayload> get_OnReceivePlayerLiveInfo()
    {
        return Result();
    }

    public Action<PlayerPraiseInfoPayload> get_OnReceivePraiseInfo()
    {
        return Result();
    }

    public Action<PlayerSkillInfoPayload> get_OnReceiveSkillInfo()
    {
        return Result();
    }

    public Action<string, int> get_OnReceiveStamp()
    {
        return Result();
    }

    public Action<string, LiveRuleType> get_OnReserveComplete()
    {
        return Result();
    }

    public Action<Player> get_OnSwitchMaster()
    {
        return Result();
    }

    public Action<int> get_OnUpdateCountDown()
    {
        return Result();
    }

    public Action<List<PlayerInfo>> get_OnUpdateParty()
    {
        return Result();
    }

    public MultiLiveRoomBase.PrivateRoomBehaviour get_PrivateRoomJoinBehaviour()
    {
        return Result();
    }

    public RoomPropertyConstCommon.RoomEnterType get_RoomEnterType()
    {
        return Result();
    }

    public ScoreSelectType get_ScoreSelectType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public Nullable<int> get_TotalPowerLowerLimit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        return Result();

    B6:
        if (x0 == 0) goto B10;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B9;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public Nullable<int> get_TotalPowerUpperLimit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        return Result();

    B6:
        if (x0 == 0) goto B10;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B9;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public void set_AllPlayersPlayableCustomMusicScores(MultiLivePlayableCustomMusicScoresModel value)
    {
        TailCall(Unresolved);
    }

    protected void set_CustomRoomSetting(CustomRoomSettingData value)
    {
        TailCall(Unresolved);
    }

    protected void set_JoinRoute(PlayerPropertyConstCommon.JoinRoute value)
    {
        return;
    }

    protected void set_LiveRuleType(LiveRuleType value)
    {
        return;
    }

    protected void set_MasterMultiLiveLobby(MasterMultiLiveLobby value)
    {
        TailCall(Unresolved);
    }

    protected void set_MultiLiveLobbyId(int value)
    {
        return;
    }

    public void set_OnCustomMusicScoreNotFound(Action<string> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnDissolution(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnFixedParty(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnForceDissolution(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnJoinComplete(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnJoinFailed(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnLoadingProgress(Action<string, float> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceivePlayerLiveInfo(Action<string, PlayerLiveInfoPayload> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceivePraiseInfo(Action<PlayerPraiseInfoPayload> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceiveSkillInfo(Action<PlayerSkillInfoPayload> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceiveStamp(Action<string, int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReserveComplete(Action<string, LiveRuleType> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnSwitchMaster(Action<Player> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnUpdateCountDown(Action<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnUpdateParty(Action<List<PlayerInfo>> value)
    {
        TailCall(Unresolved);
    }

    protected void set_PrivateRoomJoinBehaviour(MultiLiveRoomBase.PrivateRoomBehaviour value)
    {
        return;
    }

    protected void set_RoomEnterType(RoomPropertyConstCommon.RoomEnterType value)
    {
        return;
    }

    protected void set_TotalPowerLowerLimit(Nullable<int> value)
    {
        return;
    }

    protected void set_TotalPowerUpperLimit(Nullable<int> value)
    {
        return;
    }

}
