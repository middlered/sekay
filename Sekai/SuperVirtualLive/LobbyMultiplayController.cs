// Sekai.SuperVirtualLive.LobbyMultiplayController
namespace Sekai.SuperVirtualLive;

class LobbyMultiplayController
{
    public LobbyMultiplayController()
    {
        TailCall(Sekai.SuperVirtualLive.LobbyMultiplayControllerBase..ctor);
    }

    protected override void Awake()
    {
        TailCall(Sekai.SuperVirtualLive.LobbyMultiplayControllerBase.Awake);
    }

    public static LobbyMultiplayController CreateInstance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B34;
        _ = SuperVirtualLive.LobbyMultiplayController.Instance;
        if (w9 == 0) goto B35;

    B32:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B33:
        TailCall(Sekai.SuperVirtualLive.LobbyMultiplayController.get_Instance);

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = SuperVirtualLive.LobbyMultiplayController.Instance;
        if (w9 != 0) goto B32;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B33;

    B7:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x19 == 0) goto B38;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B38;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.Object.set_name(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.Object.DontDestroyOnLoad(/* … */);
        TailCall(Sekai.SuperVirtualLive.LobbyMultiplayController.get_Instance);

    B38:
        UnresolvedCall();
    }

    public UniTask Setup()
    {
        // Async MoveNext: 1540 bytes, 83 blocks, 31 conditional branches.
        // Async call: CP.Realtime.MultiplayCore<object>.DetachGroupModule x1
        // Async call: CP.Realtime.MultiplayCore<object>.TakeOverRoomModule x1
        // Async call: CP.Realtime.MultiplayCore<object>.get_InRoom x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.SuperVirtualLive.LobbyRoomBase..ctor x1
        // Async call: Sekai.SuperVirtualLive.MultiplayControllerBase.CheckConnectionStatus x1
        // Async call: Sekai.SuperVirtualLive.MultiplayControllerBase.StartRejoin x1
        // Async call: Sekai.SuperVirtualLive.MultiplayControllerBase.StopRejoin x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Application.get_internetReachability x1
        // Async call: UnityEngine.MonoBehaviour.StartCoroutine x1
        // Generated implementations: 4, 1572 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static bool get_Exsits()
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        _ = SuperVirtualLive.LobbyMultiplayController.Instance;
        if (w9 == 0) goto B16;

    B14:
        TailCall(UnityEngine.Object.op_Inequality);

    B15:
        UnresolvedCall();
        _ = SuperVirtualLive.LobbyMultiplayController.Instance;
        if (w9 != 0) goto B14;

    B16:
        UnresolvedCall();
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public static LobbyMultiplayController get_Instance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if ((w10 & (1UL << 0)) == 0) goto B14;

    B11:
        if (x8 != 0) goto B15;
        goto B17;

    B13:
        UnresolvedCall();
        if ((w10 & (1UL << 0)) != 0) goto B11;

    B14:
        UnresolvedCall();
        if (x8 == 0) goto B17;

    B15:
        // cmp w13, w12
        if (ArmCondition.LO) goto B17;
        // cmp x11, x9
        if (ArmCondition.EQ) goto B18;

    B17:
        return Result();

    B18:
        if ((w10 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if (x8 == 0) goto B17;

    B21:
        // cmp w12, w11
        if (ArmCondition.LO) goto B17;
        // cmp x10, x9
        return Result();
    }

    public LobbyRoom get_Room()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp w12, w11
        if (ArmCondition.HS) goto B5;

    B4:
        return Result();

    B5:
        // cmp x10, x9
        return Result();
    }

}
