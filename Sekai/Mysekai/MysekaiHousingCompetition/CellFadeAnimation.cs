// Sekai.Mysekai.MysekaiHousingCompetition.CellFadeAnimation
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class CellFadeAnimation
{
    public CellFadeAnimation()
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

    public void Initialize()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);
    }

    public UniTask PlayInAsync(float delay)
    {
        // Async MoveNext: 732 bytes, 36 blocks, 12 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenExtensions.Kill x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetDelay<object> x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Generated implementations: 2, 744 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayOutAsync(float delay)
    {
        // Async MoveNext: 732 bytes, 36 blocks, 12 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenExtensions.Kill x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetDelay<object> x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Generated implementations: 2, 744 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
