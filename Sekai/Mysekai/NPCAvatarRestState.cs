// Sekai.Mysekai.NPCAvatarRestState
namespace Sekai.Mysekai;

class NPCAvatarRestState
{
    public NPCAvatarRestState(NPCAvatarPresenter presenter, NPCAvatarModel model, CancellationToken ct)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    protected override void OnEnd()
    {
        if (x0 == 0) goto B3;
        if (x8 == 0) goto B4;
        TailCall(Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.Dispose);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    protected override void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        Mysekai.NPCAvatarPresenter.Stop(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B18;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        System.Int64.ToString(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAloneAction.NPCAloneActionController>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        Mysekai.NPCAloneAction.NPCAloneActionController.Execute(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    protected override void OnUpdateState()
    {
        return;
    }

    public override bool get_CanIntercept()
    {
        return Result();
    }

    public override NPCActionStateType get_CurrentActionStateType()
    {
        return Result();
    }

}
