// Sekai.Core.VirtualLive.Tutorial.VirtualLiveTutorialPageView
namespace Sekai.Core.VirtualLive.Tutorial;

class VirtualLiveTutorialPageView
{
    public VirtualLiveTutorialPageView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask PlayPage(CancellationToken token)
    {
        // Async MoveNext: 1900 bytes, 115 blocks, 46 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.Events.UnityAction..ctor x1
        // Async call: UnityEngine.Events.UnityEvent.AddListener x1
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 4, 1932 bytes total.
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

    public void Setup()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
