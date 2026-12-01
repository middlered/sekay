// Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewBase<object>
namespace Sekai.MusicScoreMaker.OutGame.Common.Content;

class ContentViewBase<object>
{
    protected ContentViewBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ApplyViewData(T viewData)
    {
        UnresolvedCall();
        TailJumpIndirect(x2);
    }

    public virtual void Dispose()
    {
        return;
    }

    protected UniTask FadeInAsync(CancellationToken ct)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected UniTask FadeOutAsync(CancellationToken ct)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void FinishLoading()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreMakerLoading.Finish);

    B2:
        UnresolvedCall();
    }

    public void InitializeLoading()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreMakerLoading.Initialize);

    B2:
        UnresolvedCall();
    }

    protected virtual void OnAppliedViewData()
    {
        return;
    }

    public virtual UniTask PlayInAnimationAsync(CancellationToken ct)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayLoadingInAsync(CancellationToken ct)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayLoadingLoopAsync(CancellationToken ct)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public virtual UniTask PlayOutAnimationAsync(CancellationToken ct)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public virtual UniTask PlayPostResumeAnimationAsync(CancellationToken ct)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public virtual UniTask PlayPrePauseAnimationAsync(CancellationToken ct)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public virtual UniTask RefreshAsync()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public void SetActive(bool value)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

}
