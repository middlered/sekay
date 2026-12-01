// Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailPresenter
namespace Sekai.MusicScoreMaker.OutGame;

class ScreenLayerMusicScoreDetailPresenter
{
    public ScreenLayerMusicScoreDetailPresenter(ScreenLayerMusicScoreDetailView view, MusicScoreData musicScoreData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.MusicScoreDetailViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;
        MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailModel.ApplyViewData(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B8;
        TailCall(Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailView.Setup);

    B8:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x19 == 0) goto B10;
        if (x0 == 0) goto B10;
        MusicScoreMaker.OutGame.MusicScoreDetailInfoView.Dispose(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView.Dispose);

    B10:
        UnresolvedCall();
    }

    public void InitializeInAnimation()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreDetailInfoView.InitializeInAnimation);

    B3:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if (x19 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        _ = UnityEngine.Time.deltaTime;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.AddCurrentMusicTime(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView.SyncWithMusicPlayback);

    B10:
        return;

    B11:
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

    public void RefreshView()
    {
        if (x19 == 0) goto B4;
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.MusicScoreDetailInfoView.Refresh(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView.Refresh);

    B4:
        UnresolvedCall();
    }

}
