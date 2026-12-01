// Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkView
namespace Sekai.MusicScoreMaker.OutGame.BookMark;

class ScreenLayerMusicScoreMakerBookMarkView
{
    public ScreenLayerMusicScoreMakerBookMarkView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.Common.ScreenBackground.Dispose(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.GenericTabList<object, object>.Dispose);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public UniTask HideHeaderAsync(CancellationToken ct)
    {
        // Async MoveNext: 672 bytes, 38 blocks, 13 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 684 bytes total.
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

    public void Pause()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.ScreenBackground.Dispose);

    B2:
        UnresolvedCall();
    }

    public UniTask PlayInAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 904 bytes, 51 blocks, 23 conditional branches.
        // Generated implementations: 2, 916 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Resume()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.ScreenBackground.Initialize);

    B2:
        UnresolvedCall();
    }

    public void Setup()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.ScreenBackground.Initialize);

    B2:
        UnresolvedCall();
    }

    public void SetupCategoryTab()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Common.CategoryTabData>(/* … */);
        if (x20 == 0) goto B12;
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B7:
        if (w8 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        UI.GenericTabList<object, object>.Show(/* … */);
        if (x0 == 0) goto B12;
        UI.GenericTabList<object, object>.Setup(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.UI.GenericTabList<object, object>.Refresh);

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask ShowHeaderAsync(CancellationToken ct)
    {
        // Async MoveNext: 672 bytes, 38 blocks, 13 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 684 bytes total.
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

    public void ShowHeaderImmediate()
    {
        TailCall(Sekai.Extensions.CanvasGroupExtensions.ShowImmediate);
    }

    public MusicScoreBookMarkCategory get_Category()
    {
        return Result();
    }

}
