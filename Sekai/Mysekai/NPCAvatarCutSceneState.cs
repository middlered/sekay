// Sekai.Mysekai.NPCAvatarCutSceneState
namespace Sekai.Mysekai;

class NPCAvatarCutSceneState
{
    public NPCAvatarCutSceneState(NPCAvatarPresenter presenter, NPCAvatarModel model, CancellationToken ct)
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
