// Sekai.SubWindowFadeAnimation
namespace Sekai;

class SubWindowFadeAnimation
{
    public SubWindowFadeAnimation()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override UniTask CloseAnimation(CancellationToken ct)
    {
        // Async MoveNext: 992 bytes, 67 blocks, 24 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.Component.get_gameObject x5
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.GameObject.get_activeSelf x2
        // Async call: UnityEngine.Object.op_Equality x2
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

    public override UniTask CloseAnimation(float duration, CancellationToken ct)
    {
        // Async MoveNext: 992 bytes, 67 blocks, 24 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.Component.get_gameObject x5
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.GameObject.get_activeSelf x2
        // Async call: UnityEngine.Object.op_Equality x2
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

    public override void CloseImmediately()
    {
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B3;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B3:
        UnresolvedCall();
    }

    public override void InitializeAnimation()
    {
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B3;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B3:
        UnresolvedCall();
    }

    public override UniTask OpenAnimation(CancellationToken ct)
    {
        // Async MoveNext: 816 bytes, 54 blocks, 18 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions.DOKill x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x2
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.GameObject.get_activeSelf x1
        // Generated implementations: 2, 828 bytes total.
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

    public override void OpenImmediately()
    {
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B3;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B3:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 4.
}
