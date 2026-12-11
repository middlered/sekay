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
        // Async MoveNext: 3612 bytes, 309 blocks, 108 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x3
        // Async call: Sekai.Mysekai.FixtureController.get_GlobalPosition x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.StartNavMeshWalk x1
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
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Async call: UnityEngine.Time.get_time x2
        // Generated implementations: 2, 3624 bytes total.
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
        goto B23;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();

    B23:
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        Mysekai.NPCActionModel.SetTargetFixture(/* … */);

    B27:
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
        if (ArmCondition.NE) goto B22;
        if (w8 == 0) goto B24;

    B22:
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        Mysekai.NPCActionModel.DissolvePendingRecruitedSubCharacters(/* … */);

    B24:
        if (x20 == 0) goto B20;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        Mysekai.NPCActionModel.SetTargetFixture(/* … */);

    B27:
        if (x0 == 0) goto B29;
        Mysekai.FixtureController.Unreserve(/* … */);

    B29:
        if (x20 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B34;
        if (w9 == 0) goto B35;

    B32:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B36;

    B33:
        if (w8 == 0) goto B14;

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B39;

    B34:
        UnresolvedCall();
        if (w9 != 0) goto B32;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B33;

    B36:
        if (x8 == 0) goto B20;
        if (w8 != 0) goto B12;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B39;

    B15:
        if (x19 == 0) goto B20;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B39;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B39;
        TailCall(UnityEngine.AI.NavMeshAgent.ResetPath);

    B39:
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
