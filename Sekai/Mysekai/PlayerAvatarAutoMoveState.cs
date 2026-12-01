// Sekai.Mysekai.PlayerAvatarAutoMoveState
namespace Sekai.Mysekai;

class PlayerAvatarAutoMoveState
{
    public PlayerAvatarAutoMoveState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag);

    B2:
        UnresolvedCall();
    }

    private bool HasNoPositionChangeOverPeriod()
    {
        // fcmp s0, s1
        return Result();
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B6:
        if (w8 == 0) goto B17;

    B7:
        if (x19 != 0) goto B22;
        goto B20;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B10:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        Mysekai.PlayerAvatarView.SetNavMeshAgentActive(/* … */);
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnityEngine.AI.NavMeshAgent.SetDestination(/* … */);
        if (w8 != 0) goto B7;

    B17:
        UnresolvedCall();
        if (x19 == 0) goto B20;

    B22:
        if (x20 == 0) goto B20;
        if (x0 == 0) goto B20;
        Avatar.AvatarBase.set_AnimationSpeed(/* … */);
        if (x0 == 0) goto B20;
        TailCall(Sekai.Avatar.AvatarBase.ChangeMotion);

    B20:
        UnresolvedCall();
    }

    private void LookAt()
    {
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B16;
        if (w8 == 0) goto B4;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;

    B4:
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = UnityEngine.AI.NavMeshAgent.velocity;
        UnityEngine.Quaternion.LookRotation(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x8 != 0) goto B13;
        goto B16;

    B9:
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = UnityEngine.AI.NavMeshAgent.velocity;
        UnityEngine.Quaternion.LookRotation(/* … */);
        if (x8 == 0) goto B16;

    B13:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.Transform.set_rotation);

    B16:
        UnresolvedCall();
    }

    private void ResetTimePositionUnchanged()
    {
        return;
    }

    public override void UpdateState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B60;
        if (x8 == 0) goto B60;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B68;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B68;

    B8:
        if (x8 == 0) goto B60;
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B68;
        if (x8 == 0) goto B60;
        if (x8 == 0) goto B60;
        if (x20 == 0) goto B60;
        _ = UnityEngine.AI.NavMeshAgent.steeringTarget;
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B60;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();

    B63:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B64;
        goto B27;

    B64:
        if ((w8 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();

    B65:

    B27:
        if (x8 == 0) goto B60;
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        _ = UnityEngine.AI.NavMeshAgent.speed;
        UnityEngine.AI.NavMeshAgent.set_velocity(/* … */);
        if (x8 == 0) goto B60;
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        _ = UnityEngine.AI.NavMeshAgent.velocity;
        if (x20 == 0) goto B60;
        // cmp w8, #1
        if (ArmCondition.NE) goto B46;
        Mysekai.PlayerAvatarAutoMoveState.UpdateTimePositionUnchanged(/* … */);
        // fcmp s0, s1
        if (ArmCondition.LT) goto B45;
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B60;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B60;
        Mysekai.PlayerStateActionData.SetTargetPos(/* … */);
        if (x8 == 0) goto B60;
        if (x9 == 0) goto B60;
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        UnityEngine.AI.NavMeshAgent.SetDestination(/* … */);

    B45:
        if (x20 == 0) goto B60;

    B46:
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B60;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) == 0) goto B53;
        if (w8 == 0) goto B54;

    B51:
        // fcmp s11, s0
        if (ArmCondition.LS) goto B55;
        goto B69;

    B53:
        UnresolvedCall();
        if (w8 != 0) goto B51;

    B54:
        UnresolvedCall();
        // fcmp s11, s0
        if (ArmCondition.HI) goto B69;

    B55:
        if (x0 == 0) goto B60;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B69;
        Mysekai.PlayerStateActionData.SetInterceptFlag(/* … */);

    B68:
        return;

    B69:
        TailCall(Sekai.Mysekai.PlayerAvatarAutoMoveState.LookAt);

    B60:
        UnresolvedCall();
    }

    private void UpdateTimePositionUnchanged()
    {
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        // fcmp s1, s2
        if (ArmCondition.PL) goto B16;
        _ = UnityEngine.Time.deltaTime;

    B16:
        return;

    B10:
        UnresolvedCall();
    }

    public override PlayerActionState get_CurrentActionState()
    {
        return Result();
    }

}
