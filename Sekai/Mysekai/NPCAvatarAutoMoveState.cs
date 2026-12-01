// Sekai.Mysekai.NPCAvatarAutoMoveState
namespace Sekai.Mysekai;

class NPCAvatarAutoMoveState
{
    public NPCAvatarAutoMoveState(NPCAvatarPresenter presenter, NPCAvatarModel Model, CancellationToken ct)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void LookAt()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.LookAtNavMeshCorner);

    B5:
        UnresolvedCall();
    }

    protected override void OnEnd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B20;
        if (x9 == 0) goto B22;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B22:
        UnresolvedCall();
        goto B23;

    B15:

    B23:
        CallIndirect(x9);
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B19;
        if (x19 == 0) goto B20;
        Mysekai.NPCAvatarPresenter.GetIdleMotionName(/* … */);
        Mysekai.NPCAvatarPresenter.ChangeAnimation(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    protected override void OnEnter()
    {
        // Async MoveNext: 1272 bytes, 83 blocks, 27 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeAnimation x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.GetCurrentMoveTypeMotionName x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.MoveToTargetAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ResetFacial x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_UserId x1
        // Async call: System.String.op_Equality x1
        // Generated implementations: 2, 1284 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected override void OnUpdateState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B37;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B37;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B34;
        if (x0 == 0) goto B37;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B37;
        _ = UnityEngine.AI.NavMeshAgent.velocity;
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B13;
        if (x0 == 0) goto B37;
        Mysekai.NPCAvatarPresenter.GetCurrentAnimationName(/* … */);
        if (x0 == 0) goto B37;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;

    B13:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B29;
        if (x0 == 0) goto B37;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B37;
        _ = UnityEngine.AI.NavMeshAgent.velocity;
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B29;
        if (x0 == 0) goto B37;
        Mysekai.NPCAvatarPresenter.GetCurrentAnimationName(/* … */);
        if (x0 == 0) goto B37;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        if (x20 == 0) goto B37;
        Mysekai.NPCAvatarPresenter.GetIdleMotionName(/* … */);
        goto B28;

    B26:
        if (x20 == 0) goto B37;
        Mysekai.NPCAvatarPresenter.GetCurrentMoveTypeMotionName(/* … */);

    B28:
        Mysekai.NPCAvatarPresenter.ChangeAnimation(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B29:
        if (x0 == 0) goto B37;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B37;
        _ = UnityEngine.AI.NavMeshAgent.obstacleAvoidanceType;
        if (w0 == 0) goto B34;
        if (x0 == 0) goto B37;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.LookAtNavMeshCorner);

    B34:
        return;

    B37:
        UnresolvedCall();
    }

    public void UpdatePosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B8;
        Mysekai.NPCAvatarPresenter.MoveToTargetAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public override bool get_CanIntercept()
    {
        return Result();
    }

    public override NPCActionStateType get_CurrentActionStateType()
    {
        return Result();
    }

    public NPCAvatarMoveResult get_MoveResult()
    {
        return Result();
    }

    private void set_MoveResult(NPCAvatarMoveResult value)
    {
        return;
    }

}
