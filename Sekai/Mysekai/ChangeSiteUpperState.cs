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
        if (x8 == 0) goto B3;
        // cmp w9, w8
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
        // Async MoveNext: 2404 bytes, 199 blocks, 73 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x3
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetupMoveNavMesh x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_Position x3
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
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Time.get_time x2
        // Generated implementations: 2, 2416 bytes total.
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
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x21 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w8 == 0) goto B20;

    B17:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B18:
        if (w8 == 0) goto B6;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B24;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B21:
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B4;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B7:
        if (x19 == 0) goto B12;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B24;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B24;
        TailCall(UnityEngine.AI.NavMeshAgent.ResetPath);

    B24:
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
