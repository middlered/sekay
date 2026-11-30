// Sekai.Mysekai.NPCAvatarEntrySiteObjective
namespace Sekai.Mysekai;

class NPCAvatarEntrySiteObjective
{
    public NPCAvatarEntrySiteObjective(NPCBehaviourReferences reference)
    {
        TailCall(Sekai.Mysekai.NPCObjectiveBase..ctor);
    }

    public override UniTask ExecuteAsync()
    {
        // Async MoveNext: 1244 bytes, 80 blocks, 33 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.GameStateManager.get_CurrentType x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.Hide x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1264 bytes total.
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
