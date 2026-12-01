// Sekai.Mysekai.RestUpperState
namespace Sekai.Mysekai;

class RestUpperState
{
    public RestUpperState(NPCAvatarPresenter presenter, NPCAvatarModel model)
    {
        TailCall(Sekai.Mysekai.NPCUpperStateBase..ctor);
    }

    public override NPCUpperStateResult GetResult()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = Mysekai.NPCAvatarPresenter.Position;
        UnresolvedCall();
        CallConstructor<Mysekai.NPCUpperStateResult>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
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
        return;
    }

    public override bool get_CanInterrupt()
    {
        return Result();
    }

}
