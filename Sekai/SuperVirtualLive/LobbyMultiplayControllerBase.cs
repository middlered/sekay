// Sekai.SuperVirtualLive.LobbyMultiplayControllerBase
namespace Sekai.SuperVirtualLive;

class LobbyMultiplayControllerBase
{
    public LobbyMultiplayControllerBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override void Awake()
    {
        TailCall(Sekai.SuperVirtualLive.MultiplayControllerBase.Awake);
    }

    public override void Destroy(bool deleteStorageCache = true)
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(Sekai.SuperVirtualLive.MultiplayControllerBase.Destroy);
    }

    protected override void OnConnected()
    {
        // cmp w8, #2
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B4;
        TailJumpIndirect(x2);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    protected override void OnDisconnected()
    {
        TailCall(Sekai.SuperVirtualLive.MultiplayControllerBase.OnDisconnected);
    }

    protected override void OnErrorDisconnected()
    {
        TailCall(Sekai.SuperVirtualLive.MultiplayControllerBase.OnErrorDisconnected);
    }

    protected override void OnOffline()
    {
        // cmp w8, #4
        if (ArmCondition.EQ) goto B2;

    B2:
        return;
    }

    public virtual UniTask<bool> StartVirtualLiveLobby()
    {
        // Async MoveNext: 732 bytes, 35 blocks, 11 conditional branches.
        // Async call: Sekai.SuperVirtualLive.LobbyRoomBase.StartVirtualLiveLobby x1
        // Async call: UnityEngine.Application.get_internetReachability x1
        // Generated implementations: 2, 824 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B6;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B6;
        SuperVirtualLive.MultiplayControllerBase.SaveConnectData(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public static LobbyMultiplayControllerBase get_InstanceBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public LobbyRoomBase get_LobbyRoomBase()
    {
        return Result();
    }

    protected static void set_InstanceBase(LobbyMultiplayControllerBase value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

}
