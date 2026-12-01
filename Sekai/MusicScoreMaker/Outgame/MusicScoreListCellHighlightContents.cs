// Sekai.MusicScoreMaker.Outgame.MusicScoreListCellHighlightContents
namespace Sekai.MusicScoreMaker.Outgame;

class MusicScoreListCellHighlightContents
{
    public MusicScoreListCellHighlightContents()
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

    private void UpdatePosition(bool hasMarker)
    {
        if (x0 == 0) goto B5;
        // cmp w1, #0
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B5;
        // cmp w20, #0
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B5;
        // cmp w20, #0
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B5:
        UnresolvedCall();
    }

    public void UpdateView(MusicScoreInfoCellCommonData cellCommonData)
    {
        if (x0 == 0) goto B20;
        MusicScoreMaker.Outgame.MusicScoreInfoCellCommonView.Setup(/* … */);
        if (x20 == 0) goto B20;
        if (x0 == 0) goto B20;
        UIPartsMusicDifficulty.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B7;
        Utility.UserDataUtility.GetDisplayUserName(/* … */);
        if (x0 != 0) goto B8;

    B7:

    B8:
        if (x21 == 0) goto B20;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B15:

    B16:
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B19;
        TailCall(Sekai.MusicScoreMaker.Outgame.MusicScoreListCellHighlightContents.UpdatePosition);

    B19:
        TailCall(Sekai.MusicScoreMaker.Outgame.MusicScoreListCellHighlightContents.UpdatePosition);

    B20:
        UnresolvedCall();
    }

}
