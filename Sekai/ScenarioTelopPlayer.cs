// Sekai.ScenarioTelopPlayer
namespace Sekai;

class ScenarioTelopPlayer
{
    public ScenarioTelopPlayer()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CancelCtsIfNeeded()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        TailCall(System.Threading.CancellationTokenSource.Dispose);

    B3:
        return;
    }

    public void Hide()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B3:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void Initialize()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    public void OnClickTapArea()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void Play(string text, Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B6;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B6:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if (x21 == 0) goto B14;
        if (w8 == 0) goto B15;
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        System.Threading.CancellationTokenSource.CreateLinkedTokenSource(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private UniTask PlayCore(CancellationToken cancellationToken)
    {
        // Async MoveNext: 2320 bytes, 155 blocks, 66 conditional branches.
        // Async call: CP.SystemUtility.SafeCallback x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x2
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 2, 2332 bytes total.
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

    public bool get_IsAuto()
    {
        return Result();
    }

    public bool get_IsSkip()
    {
        return Result();
    }

    public void set_IsAuto(bool value)
    {
        return;
    }

    public void set_IsSkip(bool value)
    {
        if (x0 == 0) goto B5;
        // cmp w1, #0
        TailCall(UnityEngine.Animator.set_speed);

    B5:
        UnresolvedCall();
    }

}
