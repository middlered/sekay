// Sekai.Mysekai.IdleLowerState
namespace Sekai.Mysekai;

class IdleLowerState
{
    public IdleLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)
    {
        UnityEngine.Random.Range(/* … */);
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public IdleLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, float idleDuration)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnEnter()
    {
        if (x0 == 0) goto B3;
        Mysekai.NPCAvatarPresenter.Stop(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly);

    B3:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        return;
    }

    protected override void OnUpdate()
    {
        // fcmp s0, s1
        if (ArmCondition.LT) goto B2;

    B2:
        return;
    }

    public override bool get_CanInterrupt()
    {
        return Result();
    }

}
