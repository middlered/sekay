// Sekai.Mysekai.SubFixtureActionLowerState
namespace Sekai.Mysekai;

class SubFixtureActionLowerState
{
    public SubFixtureActionLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, FixtureController targetFixture, NPCAvatarAITalkData talkData)
    {
        CallConstructor<Mysekai.NPCLowerStateBase>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private static bool CanWalk(NavMeshAgent agent)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x19 == 0) goto B10;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B9;
        TailCall(UnityEngine.AI.NavMeshAgent.get_isOnNavMesh);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private void FailToJoin(string reason, float sqrDistance)
    {
        return;
    }

    private void FinishArrival()
    {
        if (x0 == 0) goto B2;
        Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    private FixtureAttachPoint GetActionPoint()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B38;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B25;
        if (x0 == 0) goto B38;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B38;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x9);
        if (w0 == 0) goto B27;

    B11:
        if (x8 == 0) goto B29;
        if (x20 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if ((x20 & (1UL << 63)) != 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B38;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B38;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        CallIndirect(x9);
        // cmp w0, w20
        if (ArmCondition.LE) goto B29;

    B22:
        if (x0 == 0) goto B38;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B38;
        UnresolvedCall();

    B25:
        return Result();

    B26:
        CallIndirect(x9);
        if (w0 != 0) goto B11;

    B27:
        return Result();

    B28:
        CallIndirect(x9);
        // cmp w0, w20
        if (ArmCondition.GT) goto B22;

    B29:
        if (x0 == 0) goto B38;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B38;
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x9);
        return Result();

    B38:
        UnresolvedCall();
    }

    private Vector3 GetActionPointPosition()
    {
        Mysekai.SubFixtureActionLowerState.GetActionPoint(/* … */);
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.position;
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (w0 == 0) goto B7;
        _ = UnityEngine.AI.NavMeshHit.position;
        return Result();

    B5:
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.FixtureController.get_GlobalPosition);

    B7:
        if (x0 == 0) goto B9;
        _ = Mysekai.FixtureController.GlobalPosition;
        return Result();

    B9:
        UnresolvedCall();
    }

    private static string GetWalkDisabledReason(NavMeshAgent agent)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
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
        if (x19 == 0) goto B8;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        // cmp w0, #0
        return Result();

    B8:
        UnresolvedCall();
    }

    private bool IsFarFromActionPoint(out float sqrDistance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = Mysekai.NPCAvatarPresenter.Position;
        Mysekai.SubFixtureActionLowerState.GetActionPointPosition(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        // fcmp s0, s1
        return Result();

    B6:
        UnresolvedCall();
    }

    private bool IsMainOnSharedPlan(NPCAvatarPresenter main)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        goto B13;

    B6:
        // cmp x9, x8
        if (ArmCondition.EQ) goto B13;

    B7:
        if (x9 == 0) goto B12;
        if (x9 == 0) goto B12;
        // cmp w13, w12
        if (ArmCondition.LO) goto B12;
        // cmp x11, x10
        if (ArmCondition.NE) goto B12;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B13;

    B12:
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    protected override void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B40;
        Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly(/* … */);
        if (x0 == 0) goto B39;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B39;
        if (x0 == 0) goto B40;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B40;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.GE) goto B18;
        goto B39;

    B14:

    B15:

    B16:
        return;

    B17:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.LT) goto B39;

    B18:
        Mysekai.SubFixtureActionLowerState.GetActionPointPosition(/* … */);
        if (x0 == 0) goto B40;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B39;
        if (x0 == 0) goto B40;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if ((w8 & (1UL << 0)) == 0) goto B29;
        if (w8 == 0) goto B30;

    B27:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        goto B37;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;

    B31:
        if (x20 == 0) goto B40;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B37;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B37;
        if (x0 == 0) goto B40;
        Mysekai.NPCAvatarPresenter.SetupMoveNavMesh(/* … */);
        if (x0 == 0) goto B40;
        Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly(/* … */);
        UnityEngine.AI.NavMeshAgent.SetDestination(/* … */);
        goto B16;

    B37:
        Mysekai.SubFixtureActionLowerState.IsFarFromActionPoint(/* … */);
        if (w0 == 0) goto B39;
        Mysekai.SubFixtureActionLowerState.GetWalkDisabledReason(/* … */);
        goto B15;

    B39:
        TailCall(Sekai.Mysekai.SubFixtureActionLowerState.StartRotating);

    B40:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        TailCall(Sekai.Mysekai.NPCTweetUtility.HideTweet);
    }

    protected override void OnUpdate()
    {
        Mysekai.SubFixtureActionLowerState.UpdateMainPlanWatchdog(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;
        if (w8 != 0) goto B9;
        TailCall(Sekai.Mysekai.SubFixtureActionLowerState.UpdateMovingToActionPoint);

    B4:
        if (x0 == 0) goto B10;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B10;
        _ = Mysekai.NPCActionModel.IsRotating;
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B10;
        Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void StartRotating()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        Mysekai.NPCAvatarPresenter.Stop(/* … */);
        Mysekai.SubFixtureActionLowerState.GetActionPoint(/* … */);
        if (x0 == 0) goto B11;
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Transform.forward;
        if (x0 == 0) goto B13;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.MysekaiUtility.GetRotateTime(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.NPCAvatarPresenter.DoLookAtAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B11:
        if (x0 == 0) goto B13;
        Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void UpdateMainPlanWatchdog()
    {
        if (x8 == 0) goto B18;
        if (x20 == 0) goto B17;
        // cmp x20, x8
        if (ArmCondition.EQ) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B8;
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        goto B16;

    B8:
        // cmp x9, x8
        if (ArmCondition.EQ) goto B16;

    B9:
        if (x9 == 0) goto B14;
        if (x9 == 0) goto B14;
        // cmp w13, w12
        if (ArmCondition.LO) goto B14;
        // cmp x11, x10
        if (ArmCondition.NE) goto B14;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B16;

    B14:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B17;
        goto B17;

    B16:

    B17:

    B18:
        return;
    }

    private void UpdateMovingToActionPoint()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B27;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        goto B19;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B9:
        if (x20 == 0) goto B27;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B19;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if ((w0 & (1UL << 0)) == 0) goto B19;
        _ = UnityEngine.AI.NavMeshAgent.pathPending;
        if ((w0 & (1UL << 0)) != 0) goto B22;
        _ = UnityEngine.AI.NavMeshAgent.hasPath;
        if (w0 == 0) goto B15;
        _ = UnityEngine.AI.NavMeshAgent.pathStatus;
        // cmp w0, #2
        if (ArmCondition.NE) goto B23;

    B15:
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B17;
        UnityEngine.AI.NavMeshAgent.ResetPath(/* … */);

    B17:
        Mysekai.SubFixtureActionLowerState.IsFarFromActionPoint(/* … */);
        if (w0 != 0) goto B21;
        goto B26;

    B19:
        Mysekai.SubFixtureActionLowerState.IsFarFromActionPoint(/* … */);
        if (w0 == 0) goto B26;
        Mysekai.SubFixtureActionLowerState.GetWalkDisabledReason(/* … */);

    B21:

    B22:
        return;

    B23:
        _ = UnityEngine.AI.NavMeshAgent.remainingDistance;
        _ = UnityEngine.AI.NavMeshAgent.stoppingDistance;
        // fcmp s8, s0
        if (ArmCondition.GT) goto B22;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B26;
        UnityEngine.AI.NavMeshAgent.ResetPath(/* … */);

    B26:
        TailCall(Sekai.Mysekai.SubFixtureActionLowerState.StartRotating);

    B27:
        UnresolvedCall();
    }

    private void UpdateRotating()
    {
        if (x0 == 0) goto B6;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B6;
        _ = Mysekai.NPCActionModel.IsRotating;
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B6;
        Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public override bool get_BlocksPhotoShotCapture()
    {
        return Result();
    }

    public override bool get_CanBeRecruited()
    {
        return Result();
    }

    public override bool get_CanInterrupt()
    {
        return Result();
    }

    public bool get_IsArrived()
    {
        return Result();
    }

    public override bool get_IsMultiCharacterAction()
    {
        return Result();
    }

    public NPCAvatarAITalkData get_SharedTalkData()
    {
        return Result();
    }

    private void set_IsArrived(bool value)
    {
        return;
    }

}
