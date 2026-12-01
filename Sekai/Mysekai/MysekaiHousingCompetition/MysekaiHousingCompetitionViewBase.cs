// Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionViewBase
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class MysekaiHousingCompetitionViewBase
{
    protected MysekaiHousingCompetitionViewBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void Dispose()
    {
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B7;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Hide()
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B4:
        UnresolvedCall();
    }

    public virtual void InitializeAnimation()
    {
        if (x19 == 0) goto B4;
        if (x0 == 0) goto B3;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B3:
        TailCall(DG.Tweening.ShortcutExtensions.DOScaleX);

    B4:
        UnresolvedCall();
    }

    public virtual UniTask PlayInAnimationAsync()
    {
        // Async MoveNext: 1504 bytes, 95 blocks, 40 conditional branches.
        // Generated implementations: 2, 1516 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public virtual UniTask PlayOutAnimationAsync()
    {
        // Async MoveNext: 984 bytes, 59 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Generated implementations: 2, 996 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public virtual UniTask PlayPageInAnimationAsync()
    {
        // Async MoveNext: 1068 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1080 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public virtual UniTask PlayPageOutAnimationAsync()
    {
        // Async MoveNext: 1068 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1080 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void PlaySkipPageInAnimation()
    {
        if (x8 == 0) goto B5;
        TailCall(DG.Tweening.ShortcutExtensions.DOScaleX);

    B5:
        UnresolvedCall();
    }

    public void PlaySkipPageOutAnimation()
    {
        if (x8 == 0) goto B5;
        TailCall(DG.Tweening.ShortcutExtensions.DOScaleX);

    B5:
        UnresolvedCall();
    }

    public void Show()
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B4:
        UnresolvedCall();
    }

}
