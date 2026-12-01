// Sekai.Mysekai.EntryStandbyLowerState
namespace Sekai.Mysekai;

class EntryStandbyLowerState
{
    public EntryStandbyLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    protected override void OnEnter()
    {
        return;
    }

    protected override void OnExit()
    {
        return;
    }

    protected override void OnUpdate()
    {
        // fcmp s0, s1
        if (ArmCondition.MI) goto B3;
        if (x0 == 0) goto B4;
        Mysekai.NPCAvatarPresenter.Show(/* … */);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public override bool get_CanInterrupt()
    {
        return Result();
    }

}
