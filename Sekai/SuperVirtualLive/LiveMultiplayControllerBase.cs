// Sekai.SuperVirtualLive.LiveMultiplayControllerBase
namespace Sekai.SuperVirtualLive;

class LiveMultiplayControllerBase
{
    public LiveMultiplayControllerBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = Core.VirtualLive.VirtualLiveConfig.ItemCommitIntervalSec;
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override void AfterRejoin()
    {
        TailCall(Sekai.SuperVirtualLive.LiveMultiplayControllerBase.ConnectGroup);
    }

    protected void AttachRoomLinkItem(IRoomLinkItemMediator target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        SuperVirtualLive.MultiplayControllerBase.Awake(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    protected void ConnectGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x19 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;

    B7:
        UnresolvedCall();
    }

    public override void Disconnect()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B3:
        UnresolvedCall();
        if (x0 == 0) goto B6;
        SuperVirtualLive.LiveGroupBase.Leave(/* … */);
        if (x0 == 0) goto B6;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    public void DisconnectGroup()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B3:
        UnresolvedCall();
        if (x0 == 0) goto B5;
        TailCall(Sekai.SuperVirtualLive.LiveGroupBase.Leave);

    B5:
        UnresolvedCall();
    }

    public void ExecuteCheerMessageAPI(VirtualLiveCurrencyType currencyType, int messageId, int quantity, Action onSuccess, Action onFailed, string requestId)
    {
        if (x0 == 0) goto B12;
        _ = CP.Realtime.Room.MyPlayer;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();

    B35:
        if (x26 == 0) goto B9;
        if (x0 == 0) goto B12;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        Multiplay.MultiplayUtility.IsFlagValid(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        Core.VirtualLive.VirtualLiveAPIManager.ExecuteCheerMessageAPI(/* … */);
        goto B40;

    B9:
        if (x19 == 0) goto B40;
        CallIndirect(x8);

    B40:
        return;

    B12:
        UnresolvedCall();
    }

    public void ExecuteCheerPointAPI(bool isForce = false)
    {
        if (x0 == 0) goto B20;
        _ = CP.Realtime.Room.MyPlayer;
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        UnresolvedCall();

    B51:
        if (x20 == 0) goto B62;
        if (x0 == 0) goto B20;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        Multiplay.MultiplayUtility.IsFlagValid(/* … */);
        if (w0 == 0) goto B62;
        if (x20 == 0) goto B20;
        _ = CP.Realtime.Room.MyPlayer;
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        UnresolvedCall();

    B56:
        if (x21 == 0) goto B15;
        if (x0 == 0) goto B20;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if (x0 == 0) goto B20;
        SuperVirtualLive.RoomBase.GetPrivateMemberCountInLive(/* … */);
        goto B16;

    B15:

    B16:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B62;
        Core.VirtualLive.VirtualLiveAPIManager.ExecuteCheerPointAPI(/* … */);

    B62:
        return;

    B20:
        UnresolvedCall();
    }

    public virtual void FinishVirtualLive()
    {
        return;
    }

    protected override void OnConnected()
    {
        // cmp w8, #2
        if (ArmCondition.NE) goto B13;
        if (x0 == 0) goto B14;
        TailJumpIndirect(x2);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    protected void OnDisable()
    {
        if (x8 == 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B7;
        SuperVirtualLive.LiveGroupBase.Leave(/* … */);
        TailCall(CP.SystemUtility.StopCoroutine);

    B7:
        UnresolvedCall();
    }

    protected override void OnDisconnected()
    {
        TailCall(Sekai.SuperVirtualLive.MultiplayControllerBase.OnDisconnected);
    }

    protected void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    protected override void OnErrorDisconnected()
    {
        TailCall(Sekai.SuperVirtualLive.MultiplayControllerBase.OnErrorDisconnected);
    }

    protected override void OnOffline()
    {
        // cmp w8, #4
        if (ArmCondition.EQ) goto B6;

    B6:
        return;
    }

    protected void OnReceiveRequestGroupConnect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B18;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B18;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B10;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B10;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B10:
        UnresolvedCall();
        if (x0 == 0) goto B18;
        SuperVirtualLive.LiveGroupBase.Leave(/* … */);

    B12:
        if (x0 == 0) goto B18;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B18;
        if (x0 == 0) goto B18;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #3
        if (ArmCondition.NE) goto B17;
        SuperVirtualLive.LiveMultiplayControllerBase.ConnectGroup(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public void SendAction(ActionParam action)
    {
        return;
    }

    protected IEnumerator SendGroupActionScheduler()
    {
        // Generated implementations: 6, 1048 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void SendMessageItem(VirtualLiveCurrencyType currencyType, int quantity, string message, bool isAnonymous)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.SuperVirtualLive.LiveRoomBase.SendMessageItem);

    B5:
        UnresolvedCall();
    }

    public virtual void StartVirtualLive(Action onError)
    {
        return;
    }

    protected override void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B16;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B15;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B15;
        SuperVirtualLive.MultiplayControllerBase.SaveConnectData(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void UpdateAvatarMotionProperty(int motionId)
    {
        return;
    }

    public LiveGroupBase get_Group()
    {
        return Result();
    }

    public LiveRoomBase get_LiveRoomBase()
    {
        return Result();
    }

    public VirtualLiveLogPlatformType get_PlatformType()
    {
        return Result();
    }

    public string get_RoomId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
