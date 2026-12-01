// Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailView
namespace Sekai.MusicScoreMaker.OutGame;

class ScreenLayerMusicScoreDetailView
{
    public ScreenLayerMusicScoreDetailView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x20 == 0) goto B3;
        if (x0 == 0) goto B3;
        MusicScoreMaker.OutGame.MusicScoreTagsView.Dispose(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B3;
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x0 == 0) goto B3;
        UI.UITextureLoader.Unload(/* … */);
        if (x0 == 0) goto B3;
        MusicScoreMaker.OutGame.MusicScoreTagsView.Dispose(/* … */);
        TailCall(Unresolved);

    B3:
        UnresolvedCall();
    }

    public void InitializeInAnimation()
    {
        if (x19 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(Sekai.Extensions.AnimatorExtensions.InitializeState);

    B15:
        UnresolvedCall();
    }

    public UniTask PlayInAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 1096 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1108 bytes total.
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

    public void Refresh()
    {
        if (x0 == 0) goto B3;
        MusicScoreMaker.OutGame.MusicScoreDetailInfoView.Refresh(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView.Refresh);

    B3:
        UnresolvedCall();
    }

    public void Setup(MusicScoreDetailViewData viewData, Action onFinishRefreshAnimation)
    {
        UnresolvedCall();
        if (x8 == 0) goto B5;
        if (x22 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B5;
        if (x9 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView.Setup);

    B5:
        UnresolvedCall();
    }

    public void SyncWithMusicPlayback()
    {
        if (x8 == 0) goto B12;
        if (x9 == 0) goto B12;
        if (x0 == 0) goto B12;
        TailCall(Sekai.MusicScoreMaker.Ingame.Controllers.StandaloneMusicScorePreviewController.SyncWithMusicPlayback);

    B12:
        UnresolvedCall();
    }

}
