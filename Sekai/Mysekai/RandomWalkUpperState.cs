// Sekai.Mysekai.RandomWalkUpperState
namespace Sekai.Mysekai;

class RandomWalkUpperState
{
    public RandomWalkUpperState(NPCAvatarPresenter presenter, NPCAvatarModel model)
    {
        TailCall(Sekai.Mysekai.NPCUpperStateBase..ctor);
    }

    private Vector3 GetAvoidDirection(Vector3 currentPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x0, x8
        if (ArmCondition.EQ) goto B7;
        if (x0 == 0) goto B28;
        _ = Mysekai.NPCAvatarPresenter.Position;
        // fcmp s8, s13
        if (ArmCondition.LE) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        // fcmp s1, s0
        if (ArmCondition.LE) goto B22;
        goto B25;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:

    B25:
        goto B7;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        return Result();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B27;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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

    private UniTaskVoid MoveToRandomPositionAsync()
    {
        // Async MoveNext: 1360 bytes, 75 blocks, 29 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: System.String.Format x1
        // Generated implementations: 2, 1372 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private UniTask MoveToRandomPositionCoreAsync()
    {
        // Async MoveNext: 1860 bytes, 155 blocks, 55 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x3
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.StartNavMeshWalk x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_Position x2
        // Async call: UnityEngine.AI.NavMeshAgent.get_hasPath x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_isOnNavMesh x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_pathPending x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_pathStatus x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_remainingDistance x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_stoppingDistance x1
        // Async call: UnityEngine.Behaviour.get_isActiveAndEnabled x3
        // Async call: UnityEngine.Object.op_Equality x2
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Time.get_time x2
        // Generated implementations: 2, 1872 bytes total.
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
        Mysekai.RandomWalkUpperState.PickRandomPosition(/* … */);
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

    private Vector3 PickRandomPosition()
    {
        if (x0 == 0) goto B29;
        _ = Mysekai.NPCAvatarPresenter.Position;
        Mysekai.RandomWalkUpperState.GetAvoidDirection(/* … */);
        goto B5;

    B2:
        if (w8 == 0) goto B26;

    B3:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B27;

    B4:
        // cmp w21, #0xa
        if (ArmCondition.EQ) goto B28;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        // cmp w21, #4
        if (ArmCondition.HI) goto B15;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B15;
        _ = UnityEngine.Random.insideUnitSphere;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        // fcmp s2, s3
        if (ArmCondition.LE) goto B16;
        goto B19;

    B15:
        _ = UnityEngine.Random.insideUnitCircle;
        goto B20;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:

    B19:
        UnityEngine.Random.Range(/* … */);

    B20:
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (w0 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B27;
        _ = UnityEngine.AI.NavMeshHit.position;
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        goto B2;

    B26:
        UnresolvedCall();
        goto B3;

    B27:
        _ = UnityEngine.AI.NavMeshHit.position;

    B28:
        return Result();

    B29:
        UnresolvedCall();
    }

    public override bool get_CanInterrupt()
    {
        return Result();
    }

}
