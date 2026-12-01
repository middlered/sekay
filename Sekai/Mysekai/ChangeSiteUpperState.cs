// Sekai.Mysekai.ChangeSiteUpperState
namespace Sekai.Mysekai;

class ChangeSiteUpperState
{
    static ChangeSiteUpperState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public ChangeSiteUpperState(NPCAvatarPresenter presenter, NPCAvatarModel model, Vector3 doorPosition)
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

    private bool IsPlayerSiteMismatch()
    {
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B3;
        if (x8 == 0) goto B3;
        _ = Mysekai.NPCAvatarPresenter.TargetMoveSiteType;
        // cmp w19, w0
        return Result();

    B3:
        UnresolvedCall();
    }

    private UniTaskVoid MoveToDoorAsync()
    {
        // Async MoveNext: 1388 bytes, 78 blocks, 30 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: System.String.Format x1
        // Generated implementations: 2, 1400 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private UniTask MoveToDoorCoreAsync()
    {
        // Async MoveNext: 2356 bytes, 191 blocks, 68 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x3
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetupMoveNavMesh x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_NavMeshAgent x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_Position x3
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_TargetMoveSiteType x2
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x2
        // Async call: UnityEngine.AI.NavMesh.CalculatePath x1
        // Async call: UnityEngine.AI.NavMesh.SamplePosition x2
        // Async call: UnityEngine.AI.NavMeshAgent.SetDestination x1
        // Async call: UnityEngine.AI.NavMeshAgent.SetPath x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_hasPath x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_isOnNavMesh x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_pathPending x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_pathStatus x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_remainingDistance x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_stoppingDistance x1
        // Async call: UnityEngine.AI.NavMeshHit.get_position x1
        // Async call: UnityEngine.AI.NavMeshPath..ctor x1
        // Async call: UnityEngine.AI.NavMeshPath.get_corners x1
        // Async call: UnityEngine.Behaviour.get_isActiveAndEnabled x3
        // Async call: UnityEngine.Object.op_Equality x2
        // Async call: UnityEngine.Time.get_time x2
        // Generated implementations: 2, 2368 bytes total.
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

    B2:
        if (x0 == 0) goto B12;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B7:
        if (x19 == 0) goto B12;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B11;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B11;
        TailCall(UnityEngine.AI.NavMeshAgent.ResetPath);

    B11:
        return;

    B12:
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
