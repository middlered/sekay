// Sekai.Mysekai.RestLowerState
namespace Sekai.Mysekai;

class RestLowerState
{
    public RestLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, float restDuration = 5)
    {
        CallConstructor<Mysekai.NPCLowerStateBase>(/* … */);
        return Result();
    }

    protected override void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        Mysekai.NPCAvatarPresenter.Stop(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly(/* … */);
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAloneAction.NPCAloneActionController>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        Mysekai.NPCAloneAction.NPCAloneActionController.Execute(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        if (x0 == 0) goto B3;
        if (x8 == 0) goto B4;
        Mysekai.NPCAloneAction.NPCAloneActionController.Dispose(/* … */);

    B3:
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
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
