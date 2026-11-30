// Sekai.Mysekai.ScreenLayerMysekaiInfoPage
namespace Sekai.Mysekai;

class ScreenLayerMysekaiInfoPage
{
    public ScreenLayerMysekaiInfoPage()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private UniTask FadeAsync(bool isFadeIn, bool isNext, float fadeTime, float interval, CancellationToken ct)
    {
        // Async MoveNext: 2844 bytes, 186 blocks, 79 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x2
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiInfoPage.SetupCanvasGroupAll x2
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x2
        // Async call: Sekai.TweenAwaiterExtention.ToUniTask x2
        // Async call: System.TimeSpan.FromSeconds x1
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

    private UniTask FadeAsync(bool isFadeIn, float fadeTime, CancellationToken ct)
    {
        // Async MoveNext: 1120 bytes, 56 blocks, 18 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x2
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiInfoPage.SetupCanvasGroupAll x2
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x2
        // Async call: Sekai.TweenAwaiterExtention.ToUniTask x2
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

    public UniTask FadeInAsync(float fadeTime, CancellationToken ct)
    {
        // Async MoveNext: 992 bytes, 60 blocks, 27 conditional branches.
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiInfoPage.FadeAsync x1
        // Generated implementations: 2, 1004 bytes total.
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

    public UniTask FadeInOnNextAsync(float fadeTime, float interval, CancellationToken ct)
    {
        // Async MoveNext: 996 bytes, 60 blocks, 27 conditional branches.
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiInfoPage.FadeAsync x1
        // Generated implementations: 2, 1008 bytes total.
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

    public UniTask FadeInOnPrevAsync(float fadeTime, float interval, CancellationToken ct)
    {
        // Async MoveNext: 996 bytes, 60 blocks, 27 conditional branches.
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiInfoPage.FadeAsync x1
        // Generated implementations: 2, 1008 bytes total.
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

    public UniTask FadeOutAsync(float fadeTime, CancellationToken ct)
    {
        // Async MoveNext: 992 bytes, 60 blocks, 27 conditional branches.
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiInfoPage.FadeAsync x1
        // Generated implementations: 2, 1004 bytes total.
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

    public UniTask FadeOutOnNextAsync(float fadeTime, float interval, CancellationToken ct)
    {
        // Async MoveNext: 996 bytes, 60 blocks, 27 conditional branches.
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiInfoPage.FadeAsync x1
        // Generated implementations: 2, 1008 bytes total.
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

    public UniTask FadeOutOnPrevAsync(float fadeTime, float interval, CancellationToken ct)
    {
        // Async MoveNext: 996 bytes, 60 blocks, 27 conditional branches.
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiInfoPage.FadeAsync x1
        // Generated implementations: 2, 1008 bytes total.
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

    public void Hide()
    {
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiInfoPage.SetupCanvasGroupAll);
    }

    private void SetupCanvasGroupAll(bool shows)
    {
        // cmp w1, #0
        if (x0 == 0) goto B7;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B7:
        UnresolvedCall();
    }

    public void Show()
    {
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiInfoPage.SetupCanvasGroupAll);
    }

    // Generated implementations without a unique parent method: 4.
}
