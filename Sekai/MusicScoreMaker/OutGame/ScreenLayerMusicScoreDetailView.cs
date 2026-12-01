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
        if (x0 == 0) goto B3;
        MusicScoreMaker.OutGame.MusicScoreDetailInfoView.Dispose(/* … */);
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
        if (x0 == 0) goto B10;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreDetailInfoView.InitializeInAnimation);

    B10:
        UnresolvedCall();
    }

    public UniTask PlayInAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 960 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDetailInfoView.PlayInAnimationAsync x1
        // Generated implementations: 2, 972 bytes total.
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
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.MusicScoreDetailInfoView.Setup(/* … */);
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
