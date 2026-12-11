// Sekai.CheerfulCarnival.LiveMultiplayController
namespace Sekai.CheerfulCarnival;

class LiveMultiplayController
{
    public LiveMultiplayController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.CheerfulCarnival.MultiplayControllerBase<object>..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.CheerfulCarnival.MultiplayControllerBase<object>.Awake);
    }

    public static void DestroyInstance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B0;
        UnresolvedCall();

    B0:
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if (w8 == 0) goto B14;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B16;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        TailCall(Unresolved);

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void Exit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Screen.set_sleepTimeout(/* … */);
        TailCall(Sekai.CheerfulCarnival.MultiplayControllerBase<object>.Destroy);
    }

    public static LiveMultiplayController GetOrCreateInstance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 == 0) goto B8;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B3:
        UnresolvedCall();

    B7:
        return Result();

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B9:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x19 == 0) goto B18;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.Object.set_name(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        if (w8 == 0) goto B27;
        UnityEngine.Object.DontDestroyOnLoad(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B7;

    B27:
        UnresolvedCall();
        UnityEngine.Object.DontDestroyOnLoad(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B7;

    B18:
        UnresolvedCall();
    }

    protected override MultiplayControllerBase<LiveRoom> GetStaticInstance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    protected override void SetStaticInstance(MultiplayControllerBase<LiveRoom> newInstance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        goto B22;

    B8:
        if (x20 == 0) goto B18;
        // cmp w11, w10
        if (ArmCondition.HS) goto B20;

    B18:
        if ((w9 & (1UL << 0)) == 0) goto B21;

    B19:
        TailCall(Unresolved);

    B20:
        // cmp x9, x8
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B21:
        UnresolvedCall();

    B22:
        TailCall(Unresolved);
    }

    public void Setup()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        CP.Realtime.MultiplayCore<object>.ClearListener(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MultiLive.MultiLiveRoomBase>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        CP.Realtime.MultiplayCore<object>.TakeOverRoomModule(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.CheerfulCarnival.LiveRoom.UpdateMyTeamOwner);

    B12:
        UnresolvedCall();
    }

    public override bool get_ExistInstance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public static bool get_Exsits()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public static LiveMultiplayController get_Instance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    protected static void set_Instance(LiveMultiplayController value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

}
