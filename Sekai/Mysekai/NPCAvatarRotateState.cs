// Sekai.Mysekai.NPCAvatarRotateState
namespace Sekai.Mysekai;

class NPCAvatarRotateState
{
    public NPCAvatarRotateState(NPCAvatarPresenter presenter, NPCAvatarModel model, CancellationToken ct)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private UniTask LookAt()
    {
        // Async MoveNext: 1048 bytes, 66 blocks, 29 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.DoLookAtAsync x1
        // Generated implementations: 2, 1060 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnEnd()
    {
        return;
    }

    protected override void OnEnter()
    {
        // fcmp s0, s1
        if (ArmCondition.MI) goto B7;
        if (x0 == 0) goto B8;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B8;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    protected override void OnUpdateState()
    {
        return;
    }

    public void UpdateRotate()
    {
        if (x0 == 0) goto B2;
        Mysekai.NPCAvatarPresenter.DoLookAtAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B2:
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

    public bool get_IsRotating()
    {
        return Result();
    }

    public Vector3 get_NextRotateTargetValue()
    {
        return Result();
    }

    private void set_IsRotating(bool value)
    {
        return;
    }

    public void set_NextRotateTargetValue(Vector3 value)
    {
        return;
    }

}
