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
        if (w1 == 0) goto B15;
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B12;
        if (x9 == 0) goto B12;
        goto B13;

    B12:

    B13:
        Mysekai.NPCAvatarAITalkDataFactory.CreateTutorialWaitingTalkData(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ForceSetAITalkData);

    B15:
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
