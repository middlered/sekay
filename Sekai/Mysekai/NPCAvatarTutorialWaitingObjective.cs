// Sekai.Mysekai.NPCAvatarTutorialWaitingObjective
namespace Sekai.Mysekai;

class NPCAvatarTutorialWaitingObjective
{
    public NPCAvatarTutorialWaitingObjective(NPCBehaviourReferences reference)
    {
        TailCall(Sekai.Mysekai.NPCObjectiveBase..ctor);
    }

    public override UniTask ExecuteAsync()
    {
        // Async MoveNext: 1060 bytes, 61 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1080 bytes total.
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
        return;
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
