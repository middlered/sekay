// Sekai.Mysekai.SubCommunicationLowerState
namespace Sekai.Mysekai;

class SubCommunicationLowerState
{
    public SubCommunicationLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)
    {
        TailCall(Sekai.Mysekai.NPCLowerStateBase..ctor);
    }

    protected override void OnEnter()
    {
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarPresenter.ChangeNpcAvatarSomeCharacterCommunicationStateType(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarPresenter.Stop(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.PlaySomeCharacterCommunication);

    B5:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        if (x0 == 0) goto B3;
        Mysekai.NPCAvatarPresenter.ChangeNpcAvatarSomeCharacterCommunicationStateType(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.EndSomeCharacterCommunication);

    B3:
        UnresolvedCall();
    }

    protected override void OnUpdate()
    {
        return;
    }

    public override bool get_CanInterrupt()
    {
        return Result();
    }

    public override bool get_IsMultiCharacterAction()
    {
        return Result();
    }

}
