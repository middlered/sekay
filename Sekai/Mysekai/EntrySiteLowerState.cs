// Sekai.Mysekai.EntrySiteLowerState
namespace Sekai.Mysekai;

class EntrySiteLowerState
{
    public EntrySiteLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    protected override void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #5
        if (ArmCondition.NE) goto B5;
        return;

    B5:
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.Hide);

    B7:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        return;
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
