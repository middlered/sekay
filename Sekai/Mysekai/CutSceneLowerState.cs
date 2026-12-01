// Sekai.Mysekai.CutSceneLowerState
namespace Sekai.Mysekai;

class CutSceneLowerState
{
    public CutSceneLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    protected override void OnEnter()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly);

    B2:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        return;
    }

    protected override void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #5
        if (ArmCondition.EQ) goto B5;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public override bool get_CanInterrupt()
    {
        return Result();
    }

}
