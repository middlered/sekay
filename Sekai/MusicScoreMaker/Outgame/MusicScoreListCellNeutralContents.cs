// Sekai.MusicScoreMaker.Outgame.MusicScoreListCellNeutralContents
namespace Sekai.MusicScoreMaker.Outgame;

class MusicScoreListCellNeutralContents
{
    public MusicScoreListCellNeutralContents()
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

    public void UpdateView(MusicScoreInfoCellCommonData cellCommonData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        MusicScoreMaker.Outgame.MusicScoreInfoCellCommonView.Setup(/* … */);
        if (x20 == 0) goto B11;
        if (x19 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B7:
        Extensions.GraphicExtensions.ShowDisable<object>(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B7;
        goto B10;

    B9:
        // cmp w8, #0
        if (ArmCondition.GT) goto B11;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

}
