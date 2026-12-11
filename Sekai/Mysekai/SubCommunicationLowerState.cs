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
        if (x8 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        Mysekai.NPCAvatarPresenter.UpdateCurrentStateType(/* … */);
        Mysekai.NPCAvatarPresenter.UpdateIKState(/* … */);
        if (x0 == 0) goto B5;

    B9:
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        Mysekai.NPCAvatarPresenter.Stop(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.PlaySomeCharacterCommunication);

    B5:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        if (x19 == 0) goto B3;
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B9;
        Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.Dispose(/* … */);

    B9:
        TailCall(Unresolved);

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
