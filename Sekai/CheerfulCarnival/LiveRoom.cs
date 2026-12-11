// Sekai.CheerfulCarnival.LiveRoom
namespace Sekai.CheerfulCarnival;

class LiveRoom
{
    public LiveRoom()
    {
        TailCall(Sekai.MultiLive.MultiLiveRoomBase..ctor);
    }

    private void CheckAllLiveReday()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B16;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #4
        if (ArmCondition.NE) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        MultiLive.MultiLiveRoomBase.CheckAllPlayerPropertyValue(/* … */);
        if (w0 == 0) goto B15;
        if (x0 == 0) goto B16;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B16;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B16;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        CallIndirect(x9);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public override void ClearEvents()
    {
        MultiLive.MultiLiveRoomBase.ClearEvents(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public override void Initialize()
    {
        CheerfulCarnival.CarnivalRoomBase.Initialize(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void InvokeMasterStartLive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        MultiLive.MultiLiveRoomBase.GetTimestamp(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Math.Max(/* … */);
        _ = ClientConfig.Live.InvalidateOnlineLiveDelayTimeMs;
        // cmp x20, w0, sxtw
        if (ArmCondition.LT) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Int64.ToString(/* … */);
        if (x20 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Int64.ToString(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Int64.ToString(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B8:
        if (x8 == 0) goto B14;
        CallIndirect(x9);

    B14:
        MultiLive.MultiLiveRoomBase.SendPlayerProperty(/* … */);

    B15:
        return;

    B11:
        UnresolvedCall();
    }

    protected override void OnEnterPlayer(string userId)
    {
        return;
    }

    protected override void OnLeavePlayer(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B20;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B8:
        if (w8 == 0) goto B19;
        UnresolvedCall();
        if (x19 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B11:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B15:
        // cmp w8, #2
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.WriteLog(/* … */);
        CheerfulCarnival.LiveRoom.CheckAllLiveReday(/* … */);
        CheerfulCarnival.LiveRoom.UpdateMyTeamOwner(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnPlayerPropertyChanged(Player target, HashSet<string> changeProps)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B9;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        MultiLive.MultiLiveRoomBase.GetPlayerProperty<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #0xc
        if (ArmCondition.NE) goto B8;
        CheerfulCarnival.LiveRoom.CheckAllLiveReday(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected override void OnRoomPropertyChanged(HashSet<string> changeProps)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B6:
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (x20 == 0) goto B16;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B14;
        if (x0 == 0) goto B16;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #4
        if (ArmCondition.EQ) goto B15;
        // cmp w8, #3
        if (ArmCondition.NE) goto B14;
        if (x8 == 0) goto B14;
        CallIndirect(x9);

    B14:
        return;

    B15:
        CheerfulCarnival.LiveRoom.InvokeMasterStartLive(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    protected override void OnSwitchMasterClient(Player masterClient)
    {
        CheerfulCarnival.LiveRoom.CheckAllLiveReday(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #5
        if (ArmCondition.NE) goto B13;
        CheerfulCarnival.LiveRoom.StartLive(/* … */);

    B13:
        CheerfulCarnival.LiveRoom.UpdateMyTeamOwner(/* … */);
        return;

    B14:
        UnresolvedCall();
        goto B18;
        goto B1;

    B1:
        // cmp w1, #1
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogException(/* … */);
        return;

    B17:
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask Ready()
    {
        // Async MoveNext: 916 bytes, 62 blocks, 21 conditional branches.
        // Async call: CP.Realtime.Room.IsValid x1
        // Async call: CP.Realtime.Room.RequestTimestamp x2
        // Async call: CP.Realtime.ServerTimestamp.get_IsValid x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.MultiLive.MultiLiveRoomBase.SendPlayerProperty x1
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x3
        // Generated implementations: 2, 928 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void StartLive()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 == 0) goto B13;

    B6:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B13:
        return;

    B17:
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        MultiLive.MultiLiveRoomBase.GetTimestamp(/* … */);
        if (x20 == 0) goto B14;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        TailJumpIndirect(x4);

    B14:
        UnresolvedCall();
    }

    public void UpdateMyTeamOwner()
    {
        // Generated implementations: 1, 140 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 != 0) goto B6;
        goto B65;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 == 0) goto B65;

    B6:
        if (x0 == 0) goto B101;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w9 == 0) goto B97;
        if (x1 == 0) goto B98;

    B94:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B101;

    B95:
        if (x9 == 0) goto B96;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B96:
        UnresolvedCall();
        goto B102;

    B97:
        UnresolvedCall();
        if (x1 != 0) goto B94;

    B98:
        if (w10 != 0) goto B100;
        UnresolvedCall();

    B100:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B95;

    B101:
        UnresolvedCall();

    B20:

    B102:
        CallIndirect(x9);

    B22:
        if (x22 == 0) goto B71;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if (x22 == 0) goto B73;
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);
        if (x0 == 0) goto B74;
        if (x0 == 0) goto B72;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();

    B41:
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B70;
        if (x0 == 0) goto B70;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B45:
        if (x21 == 0) goto B53;

    B46:
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B51:

    B52:
        CallIndirect(x8);

    B53:
        if (x20 != 0) goto B77;
        // cmp w22, #6
        if (ArmCondition.EQ) goto B56;
        if (w22 != 0) goto B65;

    B56:
        if (x8 != 0) goto B65;
        if (x8 == 0) goto B66;
        if ((w8 & (1UL << 0)) == 0) goto B67;

    B59:
        if (w8 == 0) goto B105;

    B103:
        if ((w8 & (1UL << 0)) != 0) goto B62;

    B61:
        UnresolvedCall();

    B62:
        if (w8 != 0) goto B104;
        UnresolvedCall();

    B104:
        CP.LogUtility.LogError(/* … */);
        _ = CP.Realtime.Room.MyPlayer;
        UnresolvedCall();

    B65:
        return;

    B66:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B59;

    B67:
        UnresolvedCall();
        if (w8 != 0) goto B103;

    B105:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B61;
        goto B62;

    B70:
        UnresolvedCall();
        goto B75;

    B71:
        UnresolvedCall();
        goto B75;

    B72:
        UnresolvedCall();
        goto B75;

    B73:
        UnresolvedCall();
        goto B75;

    B74:
        UnresolvedCall();

    B75:

    B77:
        UnresolvedCall();
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;

    B87:
        // cmp w1, #1
        if (ArmCondition.NE) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B46;
        goto B53;

    B91:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public Player get_MyTeamOwner()
    {
        return Result();
    }

    public Action<string> get_OnLeaveOtherPlayer()
    {
        return Result();
    }

    public Action<int> get_OnMasterStartLive()
    {
        return Result();
    }

    public Action get_OnReadyAll()
    {
        return Result();
    }

    protected void set_MyTeamOwner(Player value)
    {
        TailCall(Unresolved);
    }

    public void set_OnLeaveOtherPlayer(Action<string> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnMasterStartLive(Action<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReadyAll(Action value)
    {
        TailCall(Unresolved);
    }

}
