// Sekai.CheerfulCarnival.LiveMultiplayController
namespace Sekai.CheerfulCarnival;

class LiveMultiplayController
{
    public LiveMultiplayController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.CheerfulCarnival.MultiplayControllerBase<object>..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.CheerfulCarnival.MultiplayControllerBase<object>.Awake);
    }

    public static void DestroyInstance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B2:
        if (w8 == 0) goto B13;

    B3:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B16;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B13:
        UnresolvedCall();
        goto B3;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B6:
        if (w8 == 0) goto B15;

    B7:
        return Result();

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B9:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x19 == 0) goto B18;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.Object.set_name(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        if (w8 == 0) goto B16;
        UnityEngine.Object.DontDestroyOnLoad(/* … */);
        if (w8 != 0) goto B7;

    B15:
        UnresolvedCall();
        goto B7;

    B16:
        UnresolvedCall();
        UnityEngine.Object.DontDestroyOnLoad(/* … */);
        if (w8 != 0) goto B7;
        goto B15;

    B18:
        UnresolvedCall();
    }

    protected override MultiplayControllerBase<LiveRoom> GetStaticInstance()
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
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
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        goto B15;

    B8:
        if (x20 == 0) goto B11;
        // cmp w11, w10
        if (ArmCondition.HS) goto B13;

    B11:
        if (w9 != 0) goto B16;
        goto B14;

    B13:
        // cmp x9, x8
        if (w9 != 0) goto B16;

    B14:
        UnresolvedCall();

    B15:

    B16:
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
        if (x0 == 0) goto B12;
        CP.Realtime.MultiplayCore<object>.TakeOverRoomModule(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.CheerfulCarnival.LiveRoom.UpdateMyTeamOwner);

    B12:
        UnresolvedCall();
    }

    public override bool get_ExistInstance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 == 0) goto B6;
        TailCall(UnityEngine.Object.op_Inequality);

    B6:
        UnresolvedCall();
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public static bool get_Exsits()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 == 0) goto B6;
        TailCall(UnityEngine.Object.op_Inequality);

    B6:
        UnresolvedCall();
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

}
