// Sekai.Mysekai.MoveToPositionUpperState
namespace Sekai.Mysekai;

class MoveToPositionUpperState
{
    public MoveToPositionUpperState(NPCAvatarPresenter presenter, NPCAvatarModel model, Vector3 targetPosition, bool toleratesNoneRoute = false)
    {
        CallConstructor<Mysekai.NPCUpperStateBase>(/* … */);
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

    private bool IsHandoffToLower()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        // cmp w8, #1
        return Result();

    B2:
        return Result();
    }

    private UniTaskVoid MoveToPositionAsync()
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

    private UniTask MoveToPositionCoreAsync()
    {
        // Async MoveNext: 2176 bytes, 180 blocks, 63 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x3
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.StartNavMeshWalk x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_Position x5
        // Async call: UnityEngine.AI.NavMeshAgent.get_hasPath x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_isOnNavMesh x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_pathPending x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_pathStatus x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_remainingDistance x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_stoppingDistance x2
        // Async call: UnityEngine.Behaviour.get_isActiveAndEnabled x3
        // Async call: UnityEngine.Object.op_Equality x2
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Time.get_time x2
        // Generated implementations: 2, 2188 bytes total.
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

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;
    }

    protected override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B21;

    B19:
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        Mysekai.NPCActionModel.DissolvePendingRecruitedSubCharacters(/* … */);

    B21:
        if (x21 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if (w8 == 0) goto B27;

    B24:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B28;

    B25:
        if (w8 == 0) goto B11;

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B31;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B28:
        if (x8 == 0) goto B17;
        if (w8 != 0) goto B9;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B31;

    B12:
        if (x19 == 0) goto B17;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B31;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B31;
        TailCall(UnityEngine.AI.NavMeshAgent.ResetPath);

    B31:
        return;

    B17:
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
