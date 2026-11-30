// Sekai.Mysekai.NPCAvatarSubSomeCharacterFixtureActionCommunicationWhileDoingWait
namespace Sekai.Mysekai;

class NPCAvatarSubSomeCharacterFixtureActionCommunicationWhileDoingWait
{
    public NPCAvatarSubSomeCharacterFixtureActionCommunicationWhileDoingWait(NPCBehaviourReferences reference)
    {
        TailCall(Sekai.Mysekai.NPCObjectiveBase..ctor);
    }

    public override UniTask ExecuteAsync()
    {
        // Async MoveNext: 2136 bytes, 140 blocks, 49 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x2
        // Async call: ImprovedLinq.All<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.NPCAvatarMoveExecutor.MoveAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarStateMachine.ChangeStatus x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.OperationCanceledException..ctor x3
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x2
        // Generated implementations: 3, 2228 bytes total.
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
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarStateMachine.ChangeStatus(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarModel.ForceUpdateObjective);

    B5:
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
