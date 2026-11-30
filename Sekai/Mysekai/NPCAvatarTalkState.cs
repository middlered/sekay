// Sekai.Mysekai.NPCAvatarTalkState
namespace Sekai.Mysekai;

class NPCAvatarTalkState
{
    public NPCAvatarTalkState(NPCAvatarPresenter presenter, NPCAvatarModel model, CancellationToken ct)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    protected override void OnEnd()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetIsTalking);

    B3:
        UnresolvedCall();
    }

    protected override void OnEnter()
    {
        if (x0 == 0) goto B4;
        Mysekai.NPCAvatarPresenter.Stop(/* … */);
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetIsTalking);

    B4:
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
