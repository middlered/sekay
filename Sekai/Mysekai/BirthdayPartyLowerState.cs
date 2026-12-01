// Sekai.Mysekai.BirthdayPartyLowerState
namespace Sekai.Mysekai;

class BirthdayPartyLowerState
{
    public BirthdayPartyLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, NPCAvatarPresenter targetCharacter)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    protected override void OnEnter()
    {
        if (x8 == 0) goto B4;
        Mysekai.NPCAvatarAITalkData.CreateBirthdayTalkData(/* … */);
        if (x20 == 0) goto B4;
        Mysekai.NPCAvatarAIModel.SetAITalkDataDirectly(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ChangeState);

    B4:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ClearAITalkData);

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

}
