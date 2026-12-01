// Sekai.SuperVirtualLive.LobbyBallView
namespace Sekai.SuperVirtualLive;

class LobbyBallView
{
    public LobbyBallView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if (w8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B6:
        if (w8 == 0) goto B10;

    B7:
        TailCall(Unresolved);

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B10:
        UnresolvedCall();
        goto B7;
    }

    protected virtual void LateUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        UnityEngine.Animator.GetBool(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.Animator.SetBool);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnCollisionBall(string userId, Vector3 position, Vector3 velocity)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.set_position(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        SuperVirtualLive.LobbyRoomBase.UpdateRoomBall(/* … */);

    B8:
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B12;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        System.String.op_Equality(/* … */);
        TailCall(Sekai.SuperVirtualLive.LobbyBallView.PlayKick);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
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
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        _ = UnityEngine.Component.transform;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B23;
        UnityEngine.Transform.set_position(/* … */);

    B16:
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        return;

    B23:
        UnresolvedCall();
    }

    private void PlayKick(bool isMine)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        UnityEngine.Animator.SetBool(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.ParticleSystem.Play(/* … */);
        if (w20 == 0) goto B6;
        CP.NativePlugin.Haptic.Light(/* … */);

    B6:
        if (x9 == 0) goto B11;
        if (x9 == 0) goto B11;
        if (x9 == 0) goto B11;
        if (x9 == 0) goto B11;
        goto B12;

    B11:

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B15;
        TailCall(Sekai.SoundManager.PlayVirtualLive3DSE);

    B15:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B33;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B78;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B78;

    B7:
        if (x20 == 0) goto B33;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = UnityEngine.Time.deltaTime;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B13:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Transform.position;
        // fcmp s0, s1
        if (ArmCondition.HI) goto B72;
        if ((w8 & (1UL << 0)) != 0) goto B72;
        if ((w8 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B72;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B72;
        if (x8 == 0) goto B33;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Transform.position;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();

    B64:
        if (w8 != 0) goto B79;
        UnresolvedCall();

    B79:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B67;
        goto B70;

    B67:
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:

    B70:
        if (x20 == 0) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();

    B82:
        if (x2 == 0) goto B33;
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);

    B72:
        if ((w8 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();

    B74:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B76;
        goto B23;

    B76:
        if ((w8 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();

    B77:

    B23:
        _ = UnityEngine.Time.deltaTime;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Time.deltaTime;
        if (x0 == 0) goto B33;
        UnityEngine.AI.NavMeshAgent.Move(/* … */);
        // fcmp d0, d1
        if (ArmCondition.LE) goto B78;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Transform.position;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B78;

    B78:
        return;

    B33:
        UnresolvedCall();
    }

}
