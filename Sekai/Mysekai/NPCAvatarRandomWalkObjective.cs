// Sekai.Mysekai.NPCAvatarRandomWalkObjective
namespace Sekai.Mysekai;

class NPCAvatarRandomWalkObjective
{
    public NPCAvatarRandomWalkObjective(NPCBehaviourReferences reference)
    {
        TailCall(Sekai.Mysekai.NPCObjectiveBase..ctor);
    }

    public override UniTask ExecuteAsync()
    {
        // Async MoveNext: 800 bytes, 38 blocks, 14 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarMoveExecutor.MoveAsync x1
        // Generated implementations: 2, 812 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnCancel()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarStateMachine.ChangeStatus);

    B3:
        UnresolvedCall();
    }

    protected override void OnDispose()
    {
        return;
    }

    protected override bool get_CanCancel()
    {
        return Result();
    }

    public override string get_ObjectiveName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

}
