// Sekai.Mysekai.NPCAvatarIdleState
namespace Sekai.Mysekai;

class NPCAvatarIdleState
{
    public NPCAvatarIdleState(NPCAvatarPresenter presenter, NPCAvatarModel model, CancellationToken ct)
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
        if (x8 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B10;
        Mysekai.NPCAvatarPresenter.Stop(/* … */);
        if (x0 == 0) goto B10;
        Mysekai.NPCAvatarPresenter.IsOnNavMesh(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B10;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B10;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if (x20 == 0) goto B10;
        TailCall(UnityEngine.AI.NavMeshAgent.set_destination);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    protected override void OnUpdateState()
    {
        return;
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
