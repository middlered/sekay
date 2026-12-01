// Sekai.Mysekai.PlayerAvatarMoveState
namespace Sekai.Mysekai;

class PlayerAvatarMoveState
{
    public PlayerAvatarMoveState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag);

    B2:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        Mysekai.PlayerAvatarView.SetNavMeshAgentActive(/* … */);
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.AI.NavMeshAgent.pathStatus;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B13;
        if (x8 == 0) goto B18;
        if (x9 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.AI.NavMeshAgent.SetDestination(/* … */);

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x19 == 0) goto B18;
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B18;
        Avatar.AvatarBase.set_AnimationSpeed(/* … */);
        if (x0 == 0) goto B18;
        TailCall(Sekai.Avatar.AvatarBase.ChangeMotion);

    B18:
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
        if (w0 == 0) goto B56;
        if (x8 == 0) goto B49;
        UnresolvedCall();
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.transform;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x20 == 0) goto B49;
        UnityEngine.Transform.set_rotation(/* … */);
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

    B56:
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
        if ((w8 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();

    B58:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B59;
        goto B45;

    B59:
        if ((w8 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();

    B60:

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
