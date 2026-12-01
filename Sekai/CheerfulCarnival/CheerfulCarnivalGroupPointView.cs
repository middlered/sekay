// Sekai.CheerfulCarnival.CheerfulCarnivalGroupPointView
namespace Sekai.CheerfulCarnival;

class CheerfulCarnivalGroupPointView
{
    public CheerfulCarnivalGroupPointView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask PlayAsync(int sourceScore, bool isSameTeamMatch, CancellationToken ctx)
    {
        // Async MoveNext: 1332 bytes, 74 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Animator.GetCurrentAnimatorStateInfo x1
        // Async call: UnityEngine.Animator.Play x1
        // Async call: UnityEngine.AnimatorStateInfo.get_fullPathHash x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x4
        // Generated implementations: 3, 1440 bytes total.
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
