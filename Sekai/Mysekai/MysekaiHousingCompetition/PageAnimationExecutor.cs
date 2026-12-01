// Sekai.Mysekai.MysekaiHousingCompetition.PageAnimationExecutor
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class PageAnimationExecutor
{
    public PageAnimationExecutor()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B2:
        return;
    }

    public void InitializeAnimation()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        TailCall(DG.Tweening.ShortcutExtensions.DOScaleX);
    }

    public UniTask PlayInAnimationAsync()
    {
        // Async MoveNext: 812 bytes, 40 blocks, 13 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: DG.Tweening.ShortcutExtensions.DOScaleX x1
        // Async call: DG.Tweening.TweenExtensions.Kill x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetDelay<object> x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.SoundManager.PlaySE x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Generated implementations: 2, 824 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayOutAnimationAsync()
    {
        // Async MoveNext: 812 bytes, 40 blocks, 13 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: DG.Tweening.ShortcutExtensions.DOScaleX x1
        // Async call: DG.Tweening.TweenExtensions.Kill x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetDelay<object> x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.SoundManager.PlaySE x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Generated implementations: 2, 824 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void PlaySkipInAnimation()
    {
        TailCall(DG.Tweening.ShortcutExtensions.DOScaleX);
    }

    public void PlaySkipOutAnimation()
    {
        TailCall(DG.Tweening.ShortcutExtensions.DOScaleX);
    }

}
