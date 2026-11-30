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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if (w8 == 0) goto B8;
        if (w8 == 0) goto B9;

    B6:
        if (w8 == 0) goto B10;

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B6;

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
        if (w8 == 0) goto B8;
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
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        if (w8 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B23;
        UnityEngine.Transform.set_position(/* … */);

    B16:
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        if (w8 == 0) goto B3;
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
        if (x8 == 0) goto B51;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B29;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;

    B7:
        if (x20 == 0) goto B51;
        if (x0 == 0) goto B51;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        if (w8 == 0) goto B13;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = UnityEngine.Time.deltaTime;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B13:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B51;
        _ = UnityEngine.Transform.position;
        // fcmp s0, s1
        if (ArmCondition.HI) goto B16;
        if (w8 == 0) goto B32;

    B16:
        if (w8 == 0) goto B30;
        if (w8 == 0) goto B31;

    B18:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B20;
        goto B23;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:

    B23:
        _ = UnityEngine.Time.deltaTime;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B51;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Time.deltaTime;
        if (x0 == 0) goto B51;
        UnityEngine.AI.NavMeshAgent.Move(/* … */);
        // fcmp d0, d1
        if (ArmCondition.LE) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B51;
        _ = UnityEngine.Transform.position;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B29;

    B29:
        return;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B31:
        UnresolvedCall();
        goto B18;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        if (w8 == 0) goto B16;
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B51;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B16;
        if (x8 == 0) goto B51;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B51;
        _ = UnityEngine.Transform.position;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        // fcmp s2, s0
        if (ArmCondition.LE) goto B46;
        goto B49;

    B46:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:

    B49:
        if (x20 == 0) goto B51;
        SuperVirtualLive.LobbyRoomBase.SendBallCollision(/* … */);
        goto B16;

    B51:
        UnresolvedCall();
    }

}
