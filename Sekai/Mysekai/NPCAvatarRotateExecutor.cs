// Sekai.Mysekai.NPCAvatarRotateExecutor
namespace Sekai.Mysekai;

class NPCAvatarRotateExecutor
{
    public static UniTask RotateAsync(NPCBehaviourReferences reference, Vector3 target, CancellationToken ct)
    {
        // Async MoveNext: 1604 bytes, 106 blocks, 45 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.Mysekai.NPCAvatarRotateState.UpdateRotate x1
        // Async call: Sekai.Mysekai.NPCAvatarStateMachine.ChangeStatus x1
        // Async call: Sekai.Mysekai.NPCAvatarStateMachine.get_CurrentState x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1648 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
