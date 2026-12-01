// Sekai.MusicScoreMaker.OutGame.Create.Content.MyMusicScoreSelectForCreateView
namespace Sekai.MusicScoreMaker.OutGame.Create.Content;

class MyMusicScoreSelectForCreateView
{
    public MyMusicScoreSelectForCreateView()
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

    public UniTask PlayCellStaggerFadeInAsync(CancellationToken ct)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.PlayCellStaggerFadeInAsync);

    B2:
        UnresolvedCall();
    }

    public override UniTask RefreshAsync()
    {
        // Async MoveNext: 1600 bytes, 105 blocks, 44 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.RefreshAsync x1
        // Generated implementations: 2, 1612 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(Action<int> onSelectMusicScore, Action<SortOrderBy> onChangeSortOrder, Func<CancellationToken, UniTask> onPreEnterDetailAsync, Func<CancellationToken, UniTask> onPostExitDetailAsync, Action onDecide, Action onClickFilterButton)
    {
        if (x9 == 0) goto B3;
        if (x0 == 0) goto B3;
        MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.Setup(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    public IngameBGMPlayer TakeIngameBGMPlayer()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView.TakeIngameBGMPlayer);

    B2:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
