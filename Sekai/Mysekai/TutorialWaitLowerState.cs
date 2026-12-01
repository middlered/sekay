// Sekai.Mysekai.TutorialWaitLowerState
namespace Sekai.Mysekai;

class TutorialWaitLowerState
{
    public TutorialWaitLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, int tutorialTalkId, Action onOverwriteTalk, bool restoreRotate = true)
    {
        CallConstructor<Mysekai.NPCLowerStateBase>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void NotifyTutorialComplete()
    {
        return;
    }

    protected override void OnEnter()
    {
        if (w20 == 0) goto B5;
        if (x21 == 0) goto B6;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        Mysekai.NPCAvatarAITalkDataFactory.CreateTutorialWaitingTalkData(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ForceSetAITalkData);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        return;
    }

    protected override void OnUpdate()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B2:
        return;
    }

    public override bool get_CanInterrupt()
    {
        return Result();
    }

}
