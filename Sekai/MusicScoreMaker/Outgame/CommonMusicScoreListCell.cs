// Sekai.MusicScoreMaker.Outgame.CommonMusicScoreListCell
namespace Sekai.MusicScoreMaker.Outgame;

class CommonMusicScoreListCell
{
    public CommonMusicScoreListCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.Outgame.MusicScoreListCell<object, object, object>..ctor);
    }

    public override void UpdateBookmarkState(bool isBookmarked)
    {
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        MusicScoreMaker.Outgame.Common.BookmarkTag.UpdateBookmarkState(/* … */);
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.Outgame.Common.BookmarkTag.UpdateBookmarkState);

    B5:
        UnresolvedCall();
    }

    public override void UpdateView(MusicScoreListCellData data, bool isSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B6;
        if (x0 == 0) goto B6;
        MusicScoreMaker.Outgame.MusicScoreListCellNeutralContents.UpdateView(/* … */);
        if (x0 == 0) goto B6;
        MusicScoreMaker.Outgame.MusicScoreListCellHighlightContents.UpdateView(/* … */);
        TailCall(Sekai.MusicScoreMaker.Outgame.MusicScoreListCell<object, object, object>.ChangeHighlightDisplay);

    B6:
        UnresolvedCall();
    }

}
