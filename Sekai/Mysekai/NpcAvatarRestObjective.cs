// Sekai.Mysekai.NpcAvatarRestObjective
namespace Sekai.Mysekai;

class NpcAvatarRestObjective
{
    public NpcAvatarRestObjective(NPCBehaviourReferences reference)
    {
        TailCall(Sekai.Mysekai.NPCObjectiveBase..ctor);
    }

    public override UniTask ExecuteAsync()
    {
        // Async MoveNext: 1904 bytes, 132 blocks, 56 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.Mysekai.NPCAvatarModel.CompleteRest x1
        // Async call: Sekai.Mysekai.NPCAvatarStateMachine.ChangeStatus x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1964 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
