// Sekai.MusicScoreMaker.OutGame.Created.Content.PublishedMusicScoreListSelectView
namespace Sekai.MusicScoreMaker.OutGame.Created.Content;

class PublishedMusicScoreListSelectView
{
    public PublishedMusicScoreListSelectView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewBase<object>..ctor);
    }

    public void ApplySelectedMusicScore(MusicScoreData musicScoreData)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.ApplySelectedMusicScore);

    B2:
        UnresolvedCall();
    }

    public void CancelPrepareSyncPlayback()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.CancelPrepareSyncPlayback);

    B2:
        UnresolvedCall();
    }

    public UniTask CloseMusicScoreInfo()
    {
        // Async MoveNext: 956 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.CloseMusicScoreInfo x1
        // Generated implementations: 2, 968 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.Dispose);

    B2:
        UnresolvedCall();
    }

    public void OnPause()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.OnPause);

    B2:
        UnresolvedCall();
    }

    public void OnResume()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.OnResume);

    B2:
        UnresolvedCall();
    }

    public override UniTask RefreshAsync()
    {
        // Async MoveNext: 2028 bytes, 134 blocks, 56 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.RefreshAsync x1
        // Async call: Sekai.UI.CustomTextMesh.SetWordingText x1
        // Generated implementations: 2, 2040 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(Action<int> onSelectMusicScore, Action<SortOrderBy> onChangeSortOrder, Func<CancellationToken, UniTask> onPreEnterDetailAsync, Func<CancellationToken, UniTask> onPostExitDetailAsync, Action onDelete, Action onDecideButtonClicked, Action onClickFilterButton)
    {
        if (x9 == 0) goto B3;
        if (x0 == 0) goto B3;
        MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.Setup(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    public MusicScoreData get_AppliedMusicScoreData()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.get_AppliedMusicScoreData);

    B2:
        return Result();
    }

    // Generated implementations without a unique parent method: 1.
}
