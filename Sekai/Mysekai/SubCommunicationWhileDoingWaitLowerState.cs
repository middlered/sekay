// Sekai.Mysekai.SubCommunicationWhileDoingWaitLowerState
namespace Sekai.Mysekai;

class SubCommunicationWhileDoingWaitLowerState
{
    public SubCommunicationWhileDoingWaitLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, NPCLowerStateBase mainCharacterState)
    {
        CallConstructor<Mysekai.NPCLowerStateBase>(/* … */);
        TailCall(Unresolved);
    }

    protected override void OnEnter()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ChangeState);

    B2:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        Mysekai.NPCAvatarAIModel.ClearAITalkData(/* … */);
        if (x0 == 0) goto B6;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCActionModel.SetSkipNextRest);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnUpdate()
    {
        if (x8 == 0) goto B2;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;

    B2:

    B3:
        return;
    }

    public override bool get_CanBeRecruited()
    {
        return Result();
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
