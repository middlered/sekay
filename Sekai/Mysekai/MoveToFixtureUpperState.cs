// Sekai.Mysekai.MoveToFixtureUpperState
namespace Sekai.Mysekai;

class MoveToFixtureUpperState
{
    public MoveToFixtureUpperState(NPCAvatarPresenter presenter, NPCAvatarModel model, FixtureController targetFixture, Nullable<Vector3> actionPointPosition)
    {
        CallConstructor<Mysekai.NPCUpperStateBase>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public override NPCUpperStateResult GetResult()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCUpperStateResult>(/* … */);
        return Result();
    }

    private UniTaskVoid MoveToTargetAsync()
    {
        // Async MoveNext: 1392 bytes, 78 blocks, 30 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: System.String.Format x1
        // Generated implementations: 2, 1404 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private UniTask MoveToTargetCoreAsync()
    {
        // Async MoveNext: 3564 bytes, 300 blocks, 104 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x3
        // Async call: Sekai.Mysekai.FixtureController.get_GlobalPosition x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.StartNavMeshWalk x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_NavMeshAgent x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_Position x8
        // Async call: UnityEngine.AI.NavMeshAgent.ResetPath x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_hasPath x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_isOnNavMesh x2
        // Async call: UnityEngine.AI.NavMeshAgent.get_pathPending x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_pathStatus x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_remainingDistance x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_stoppingDistance x2
        // Async call: UnityEngine.AI.NavMeshAgent.set_stoppingDistance x1
        // Async call: UnityEngine.Behaviour.get_isActiveAndEnabled x4
        // Async call: UnityEngine.Object.op_Equality x2
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Async call: UnityEngine.Time.get_time x2
        // Generated implementations: 2, 3576 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 != 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B12:
        if (x0 == 0) goto B22;
        _ = Mysekai.FixtureController.GlobalPosition;
        goto B17;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B22;
        Mysekai.NPCAvatarPresenter.set_TargetFixture(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (w8 == 0) goto B7;

    B4:
        if (x0 == 0) goto B20;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B7;
        Mysekai.NPCActionModel.DissolvePendingRecruitedSubCharacters(/* … */);

    B7:
        if (x0 == 0) goto B20;
        Mysekai.NPCAvatarPresenter.set_TargetFixture(/* … */);
        if (x0 == 0) goto B10;
        Mysekai.FixtureController.Unreserve(/* … */);

    B10:
        if (x0 == 0) goto B20;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B19;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B15:
        if (x19 == 0) goto B20;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B19;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B19;
        TailCall(UnityEngine.AI.NavMeshAgent.ResetPath);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    protected override void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B2:
        return;
    }

    public override bool get_CanInterrupt()
    {
        return Result();
    }

}
