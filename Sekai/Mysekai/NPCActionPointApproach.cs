// Sekai.Mysekai.NPCActionPointApproach
namespace Sekai.Mysekai;

class NPCActionPointApproach
{
    public NPCActionPointApproach(NPCAvatarPresenter presenter)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void Cancel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B7;
        Mysekai.NPCActionPointApproach.RestoreStoppingDistance(/* … */);
        if (w8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;

    B5:
        Mysekai.NPCActionPointApproach.FinishExactMove(/* … */);

    B6:

    B7:
        return;

    B8:
        if (x0 == 0) goto B21;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B19;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B13:
        if (x20 == 0) goto B21;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B19;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B19;
        UnityEngine.AI.NavMeshAgent.ResetPath(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.AI.NavMeshAgent.set_velocity(/* … */);

    B19:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;
        goto B6;

    B21:
        UnresolvedCall();
    }

    private void Finish()
    {
        if (x0 == 0) goto B2;
        Mysekai.NPCAvatarPresenter.Stop(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    private void FinishExactMove()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B13;
        Mysekai.NPCAvatarPresenter.GetViewTransform(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        if (x20 == 0) goto B13;
        _ = UnityEngine.Transform.position;
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (w0 == 0) goto B6;
        _ = UnityEngine.AI.NavMeshHit.position;
        _ = UnityEngine.Transform.position;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B6;
        if (x0 == 0) goto B13;
        Mysekai.NPCAvatarPresenter.SetNavMesh(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    public static Vector3 GetFixtureLookTarget(NPCAvatarPresenter presenter, FixtureController fixture, NPCAvatarAITalkData talkData, int characterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B7;
        _ = Mysekai.NPCAvatarAITalkData.HasFixutureTimeline;
        if (w0 == 0) goto B9;
        Mysekai.NPCActionPointApproach.GetTargetActionPoint(/* … */);
        if (x0 == 0) goto B10;
        if (w8 != 0) goto B11;
        goto B17;

    B7:
        if (w8 != 0) goto B11;
        goto B17;

    B9:

    B10:
        if (w8 == 0) goto B17;

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;

    B12:
        if (x20 == 0) goto B21;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if (w24 != 0) goto B21;
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Transform.forward;
        goto B20;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B18:
        if (x19 == 0) goto B21;
        _ = Mysekai.FixtureController.GlobalPosition;

    B20:
        return Result();

    B21:
        UnresolvedCall();
    }

    public static FixtureAttachPoint GetTargetActionPoint(FixtureController fixture, NPCAvatarAITalkData locateSource, int characterUnitId)
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B30;
        if (x19 == 0) goto B27;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B19;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B30;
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
        if (x20 == 0) goto B20;
        if (x20 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if ((x20 & (1UL << 63)) != 0) goto B20;
        if (x8 == 0) goto B20;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B30;
        UnresolvedCall();
        // cmp w0, w20
        if (ArmCondition.LE) goto B20;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B30;
        UnresolvedCall();

    B19:
        return Result();

    B20:
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B30;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B29;

    B26:
        CallIndirect(x9);
        if (w0 != 0) goto B11;

    B27:
        return Result();

    B28:

    B29:
        CallIndirect(x9);
        return Result();

    B30:
        UnresolvedCall();
    }

    private void RestoreStoppingDistance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B10;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (x20 == 0) goto B10;
        TailCall(UnityEngine.AI.NavMeshAgent.set_stoppingDistance);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Start(FixtureController fixture, NPCAvatarAITalkData locateSource, int characterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x22 == 0) goto B34;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B34;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B40;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x9);
        if (w0 != 0) goto B12;
        goto B34;

    B11:
        CallIndirect(x9);
        if (w0 == 0) goto B34;

    B12:
        Mysekai.NPCActionPointApproach.GetTargetActionPoint(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B40;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Transform.position;
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (w0 == 0) goto B17;
        _ = UnityEngine.AI.NavMeshHit.position;

    B17:
        if (x0 == 0) goto B40;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B39;
        if (x0 == 0) goto B40;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B39;
        if (x20 == 0) goto B40;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B39;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B39;
        if (x0 == 0) goto B40;
        Mysekai.NPCAvatarPresenter.SetupMoveNavMesh(/* … */);
        if (x0 == 0) goto B40;
        Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly(/* … */);
        _ = UnityEngine.AI.NavMeshAgent.stoppingDistance;
        UnityEngine.AI.NavMeshAgent.set_stoppingDistance(/* … */);
        UnityEngine.AI.NavMeshAgent.SetDestination(/* … */);
        if (x0 == 0) goto B40;
        _ = Mysekai.NPCAvatarPresenter.Position;
        goto B38;

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x0 == 0) goto B40;
        Mysekai.NPCAvatarPresenter.ChangeAnimation(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B38:
        return;

    B39:
        Mysekai.NPCActionPointApproach.StartMovingToExactPoint(/* … */);
        goto B38;

    B40:
        UnresolvedCall();
    }

    private void StartMovingToExactPoint()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B28;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;
        goto B28;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B28;

    B7:
        if (x0 == 0) goto B42;
        Mysekai.NPCAvatarPresenter.GetViewTransform(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;
        goto B28;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B28;

    B12:
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B42;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        // fcmp s8, s0
        if (ArmCondition.GT) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        MasterDataManager.GetMasterMysekaiCharacterTalkMotion(/* … */);
        if (x0 == 0) goto B28;
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B28;
        // fcmp s8, s0
        if (ArmCondition.GE) goto B31;
        if (x20 == 0) goto B42;
        Mysekai.NPCAvatarPresenter.GetIdleMotionName(/* … */);
        Mysekai.NPCAvatarPresenter.ChangeAnimation(/* … */);
        goto B34;

    B28:
        if (x0 == 0) goto B42;
        Mysekai.NPCAvatarPresenter.Stop(/* … */);

    B30:
        return;

    B31:
        if (x20 == 0) goto B42;
        Mysekai.NPCAvatarPresenter.SetupMoveNonNavMesh(/* … */);
        if (x20 == 0) goto B42;
        Mysekai.NPCAvatarPresenter.GetCurrentMoveTypeMotionName(/* … */);
        Mysekai.NPCAvatarPresenter.ChangeAnimationWithSuffixAsync(/* … */);

    B34:
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B42;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B40;
        if (x20 == 0) goto B42;
        _ = UnityEngine.Behaviour.enabled;

    B40:
        if (x0 == 0) goto B42;
        Mysekai.NPCAvatarPresenter.SetNavMesh(/* … */);
        goto B30;

    B42:
        UnresolvedCall();
    }

    private void StartSwitchingToIdleAnim()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        Mysekai.NPCAvatarPresenter.ChangeAnimation(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public bool Update()
    {
        // cmp w8, #2
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;
        if (w8 != 0) goto B4;
        Mysekai.NPCActionPointApproach.UpdateWalkingToActionPoint(/* … */);

    B4:
        // cmp w8, #3
        return Result();

    B5:
        Mysekai.NPCActionPointApproach.UpdateMovingToExactPoint(/* … */);
        // cmp w8, #3
        return Result();

    B6:
        if (x0 == 0) goto B10;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B10;
        // cmp w8, #0
        if (ArmCondition.GT) goto B4;
        // cmp w8, #3
        return Result();

    B10:
        UnresolvedCall();
    }

    private void UpdateMovingToExactPoint()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B26;
        Mysekai.NPCAvatarPresenter.GetViewTransform(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B5:
        Mysekai.NPCActionPointApproach.FinishExactMove(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B26;
        Mysekai.NPCAvatarPresenter.ChangeAnimation(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B24;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B10:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B22;
        if (x20 == 0) goto B26;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Time.deltaTime;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        // fcmp s13, #0.0
        if (ArmCondition.EQ) goto B20;
        // fcmp s14, #0.0
        if (ArmCondition.LT) goto B17;
        // fcmp s13, s0
        if (ArmCondition.LS) goto B20;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:

    B20:
        UnityEngine.Transform.set_position(/* … */);
        // fcmp s3, s4
        if (ArmCondition.GE) goto B25;
        UnityEngine.Transform.set_position(/* … */);

    B22:
        Mysekai.NPCActionPointApproach.FinishExactMove(/* … */);
        if (x0 == 0) goto B26;
        Mysekai.NPCAvatarPresenter.Stop(/* … */);

    B24:

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    private void UpdateSwitchingToIdleAnim()
    {
        if (x0 == 0) goto B5;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B5;
        // cmp w8, #0
        if (ArmCondition.LE) goto B4;
        return;

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void UpdateWalkStallDetection()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B9;
        goto B14;

    B9:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B14;
        if (x0 == 0) goto B20;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B19;

    B14:
        return;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B16:
        if (x20 == 0) goto B20;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B19;
        UnityEngine.AI.NavMeshAgent.ResetPath(/* … */);

    B19:
        Mysekai.NPCActionPointApproach.RestoreStoppingDistance(/* … */);
        TailCall(Sekai.Mysekai.NPCActionPointApproach.StartMovingToExactPoint);

    B20:
        UnresolvedCall();
    }

    private void UpdateWalkingToActionPoint()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B14;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B7:
        if (x20 == 0) goto B22;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if ((w0 & (1UL << 0)) == 0) goto B14;
        _ = UnityEngine.AI.NavMeshAgent.pathPending;
        if ((w0 & (1UL << 0)) != 0) goto B18;
        _ = UnityEngine.AI.NavMeshAgent.hasPath;
        if (w0 == 0) goto B19;
        _ = UnityEngine.AI.NavMeshAgent.pathStatus;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B19;
        _ = UnityEngine.AI.NavMeshAgent.remainingDistance;
        _ = UnityEngine.AI.NavMeshAgent.stoppingDistance;
        // fcmp s8, s0
        if (ArmCondition.LE) goto B19;
        TailCall(Sekai.Mysekai.NPCActionPointApproach.UpdateWalkStallDetection);

    B14:
        Mysekai.NPCActionPointApproach.RestoreStoppingDistance(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B22;
        Mysekai.NPCAvatarPresenter.ChangeAnimation(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B18:
        return;

    B19:
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B21;
        UnityEngine.AI.NavMeshAgent.ResetPath(/* … */);

    B21:
        Mysekai.NPCActionPointApproach.RestoreStoppingDistance(/* … */);
        TailCall(Sekai.Mysekai.NPCActionPointApproach.StartMovingToExactPoint);

    B22:
        UnresolvedCall();
    }

}
