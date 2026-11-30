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
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B2:
        if (w8 == 0) goto B18;

    B3:
        if (x8 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.HS) goto B19;

    B5:
        if (w8 == 0) goto B20;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B7:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x19 == 0) goto B29;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B29;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.Object.set_name(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        if (w8 == 0) goto B27;
        UnityEngine.Object.DontDestroyOnLoad(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B14:
        UnresolvedCall();
        if (x8 != 0) goto B24;
        goto B25;

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B18:
        UnresolvedCall();
        goto B3;

    B19:
        // cmp x10, x9
        if (w8 != 0) goto B6;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B21:
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B22:
        if (w8 == 0) goto B14;

    B23:
        if (x8 == 0) goto B25;

    B24:
        // cmp w12, w11
        if (ArmCondition.HS) goto B26;

    B25:
        return Result();

    B26:
        // cmp x10, x9
        return Result();

    B27:
        UnresolvedCall();
        UnityEngine.Object.DontDestroyOnLoad(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        goto B13;

    B29:
        UnresolvedCall();
    }

    public UniTask Setup()
    {
        // Async MoveNext: 1576 bytes, 86 blocks, 34 conditional branches.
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
        // Generated implementations: 4, 1608 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static bool get_Exsits()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        if (x9 == 0) goto B5;
        // cmp w13, w12
        if (ArmCondition.HS) goto B10;

    B5:
        if (w8 == 0) goto B11;

    B6:
        TailCall(UnityEngine.Object.op_Inequality);

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        goto B3;

    B10:
        // cmp x11, x10
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public static LobbyMultiplayController get_Instance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x8 == 0) goto B7;

    B3:
        // cmp w12, w11
        if (ArmCondition.HS) goto B8;
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B7:
        return Result();

    B8:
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
