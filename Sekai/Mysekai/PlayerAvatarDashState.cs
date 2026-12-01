// Sekai.Mysekai.PlayerAvatarDashState
namespace Sekai.Mysekai;

class PlayerAvatarDashState
{
    public PlayerAvatarDashState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag);

    B2:
        UnresolvedCall();
    }

    public override void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.EffectManager.Stop);

    B4:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        Mysekai.PlayerAvatarView.SetNavMeshAgentActive(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B24;
        if (x21 == 0) goto B24;
        if (x0 == 0) goto B24;
        Avatar.AvatarBase.set_AnimationSpeed(/* … */);
        if (x0 == 0) goto B24;
        Avatar.AvatarBase.ChangeMotion(/* … */);
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (w9 == 0) goto B32;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B18;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B14:
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        _ = UnityEngine.AI.NavMeshAgent.pathStatus;
        // cmp w0, #2
        if (ArmCondition.NE) goto B19;

    B18:
        return;

    B19:
        if (x8 == 0) goto B24;
        if (x9 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        TailCall(UnityEngine.AI.NavMeshAgent.SetDestination);

    B24:
        UnresolvedCall();
    }

    public override void UpdateState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B55;
        if (x8 == 0) goto B49;
        UnresolvedCall();
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.transform;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x20 == 0) goto B49;
        UnityEngine.Transform.set_rotation(/* … */);
        _ = ClientConfig.Mysekai.MysekaiDashSpeedRate;
        _ = ClientConfig.Mysekai.MysekaiNormalMoveScale;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B49;
        // cmp w8, #4
        if (ArmCondition.NE) goto B13;
        _ = ClientConfig.Mysekai.MysekaiHarvestMoveScale;
        goto B14;

    B13:

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        if (x0 == 0) goto B49;
        _ = Mysekai.FieldCamera.CurrentState;
        // cmp w0, #0x10
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B49;
        _ = UnityEngine.Time.deltaTime;
        if (x20 == 0) goto B49;
        UnityEngine.AI.NavMeshAgent.Move(/* … */);
        // fcmp s0, s1
        // fcmp s0, s2
        if (x8 == 0) goto B49;
        if (x9 == 0) goto B49;
        // cmp w10, #1
        if (ArmCondition.NE) goto B22;
        if (x0 == 0) goto B49;
        Avatar.AvatarBase.set_AnimationSpeed(/* … */);
        if (x8 == 0) goto B49;

    B22:
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B49;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B49;
        Mysekai.PlayerStateActionData.SetTargetPos(/* … */);
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        _ = UnityEngine.AI.NavMeshAgent.pathStatus;
        // cmp w0, #2
        if (ArmCondition.NE) goto B30;

    B55:
        return;

    B30:
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        UnityEngine.AI.NavMeshAgent.SetDestination(/* … */);
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B49;
        if (x20 == 0) goto B49;
        _ = UnityEngine.AI.NavMeshAgent.steeringTarget;
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();

    B57:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B58;
        goto B45;

    B58:
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();

    B59:

    B45:
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        _ = UnityEngine.AI.NavMeshAgent.speed;
        TailCall(UnityEngine.AI.NavMeshAgent.set_velocity);

    B49:
        UnresolvedCall();
    }

    public override PlayerActionState get_CurrentActionState()
    {
        return Result();
    }

}
