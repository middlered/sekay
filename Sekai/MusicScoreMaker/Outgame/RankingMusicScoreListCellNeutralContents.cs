// Sekai.MusicScoreMaker.Outgame.RankingMusicScoreListCellNeutralContents
namespace Sekai.MusicScoreMaker.Outgame;

class RankingMusicScoreListCellNeutralContents
{
    public RankingMusicScoreListCellNeutralContents()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void UpdateBookmarkState(bool isBookmarked)
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.Outgame.Common.BookmarkTag.UpdateBookmarkState);

    B5:
        UnresolvedCall();
    }

    public void UpdateView(RankingMusicScoreListCellData data)
    {
        if (x1 == 0) goto B9;
        if (x0 == 0) goto B9;
        MusicScoreMaker.Outgame.MusicScoreInfoCellCommonView.Setup(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B9;
        // cmp w8, #3
        if (ArmCondition.HI) goto B6;

    B6:
        if (x21 == 0) goto B9;
        UI.CustomTextMesh.set_FontSize(/* … */);
        MusicScoreMaker.Outgame.RankingMusicScoreListCellData.GetRankColor(/* … */);
        if (x20 == 0) goto B9;
        CallIndirect(x9);
        return;

    B9:
        UnresolvedCall();
    }

}
