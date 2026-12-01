// Sekai.Mysekai.NPCAvatarWalkState
namespace Sekai.Mysekai;

class NPCAvatarWalkState
{
    public NPCAvatarWalkState(NPCAvatarPresenter presenter, NPCAvatarModel model, CancellationToken ct)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    protected override void OnEnd()
    {
        return;
    }

    protected override void OnEnter()
    {
        return;
    }

    protected override void OnUpdateState()
    {
        // fcmp s0, s1
        if (ArmCondition.LT) goto B6;
        if (x0 == 0) goto B7;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B7;
        _ = UnityEngine.AI.NavMeshAgent.isStopped;
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.SetupMoveNavMesh);

    B6:
        return;

    B7:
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

}
