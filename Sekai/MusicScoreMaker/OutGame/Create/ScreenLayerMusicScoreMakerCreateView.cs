// Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerCreateView
namespace Sekai.MusicScoreMaker.OutGame.Create;

class ScreenLayerMusicScoreMakerCreateView
{
    public ScreenLayerMusicScoreMakerCreateView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.ScreenBackground.Dispose);

    B2:
        UnresolvedCall();
    }

    public UniTask PlayInAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 608 bytes, 32 blocks, 11 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Generated implementations: 2, 620 bytes total.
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

    public void Setup()
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.ScreenBackground.Initialize);

    B4:
        UnresolvedCall();
    }

    public MusicScoreCreateCategory get_Category()
    {
        return Result();
    }

}
