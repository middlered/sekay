// Sekai.DOTweenAnimation.DOTweenAnimationUtility
namespace Sekai.DOTweenAnimation;

class DOTweenAnimationUtility
{
    public static UniTask FadeInAsync(CanvasGroup targetCanvasGroup, float delaySecond, float duration, FadeInitializeType initializeType, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1500 bytes, 90 blocks, 35 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x3
        // Generated implementations: 2, 1512 bytes total.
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

    public static UniTask FadeOutAsync(CanvasGroup targetCanvasGroup, float delaySecond, float duration, FadeInitializeType initializeType, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1500 bytes, 90 blocks, 35 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x3
        // Generated implementations: 2, 1512 bytes total.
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
