// Sekai.LiveResultChallengePointScreen
namespace Sekai;

class LiveResultChallengePointScreen
{
    public LiveResultChallengePointScreen()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask Play(CancellationToken token)
    {
        // Async MoveNext: 916 bytes, 45 blocks, 16 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Animator.StopPlayback x1
        // Generated implementations: 3, 1024 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
