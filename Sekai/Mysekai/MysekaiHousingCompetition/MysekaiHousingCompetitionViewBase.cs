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
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B3;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B3:
        return;

    B4:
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
        // Async MoveNext: 1584 bytes, 101 blocks, 46 conditional branches.
        // Generated implementations: 2, 1596 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public virtual UniTask PlayOutAnimationAsync()
    {
        // Async MoveNext: 1028 bytes, 62 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Generated implementations: 2, 1040 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public virtual UniTask PlayPageInAnimationAsync()
    {
        // Async MoveNext: 1116 bytes, 65 blocks, 29 conditional branches.
        // Generated implementations: 2, 1128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public virtual UniTask PlayPageOutAnimationAsync()
    {
        // Async MoveNext: 1116 bytes, 65 blocks, 29 conditional branches.
        // Generated implementations: 2, 1128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void PlaySkipPageInAnimation()
    {
        if (x8 == 0) goto B2;
        TailCall(DG.Tweening.ShortcutExtensions.DOScaleX);

    B2:
        UnresolvedCall();
    }

    public void PlaySkipPageOutAnimation()
    {
        if (x8 == 0) goto B2;
        TailCall(DG.Tweening.ShortcutExtensions.DOScaleX);

    B2:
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
