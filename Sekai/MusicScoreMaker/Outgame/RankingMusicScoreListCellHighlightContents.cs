// Sekai.MusicScoreMaker.Outgame.RankingMusicScoreListCellHighlightContents
namespace Sekai.MusicScoreMaker.Outgame;

class RankingMusicScoreListCellHighlightContents
{
    public RankingMusicScoreListCellHighlightContents()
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

    public void UpdateView(RankingMusicScoreListCellData data)
    {
        if (x1 == 0) goto B57;
        if (x0 == 0) goto B57;
        MusicScoreMaker.Outgame.MusicScoreInfoCellCommonView.Setup(/* … */);
        if (x8 == 0) goto B57;
        if (x0 == 0) goto B57;
        UIPartsMusicDifficulty.Setup(/* … */);
        if (x22 == 0) goto B57;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B9;
        Utility.UserDataUtility.GetDisplayUserName(/* … */);
        if (x0 != 0) goto B10;

    B9:

    B10:
        if (x21 == 0) goto B57;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B57;
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B57;
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B57;
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B57;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B57;
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B21:

    B22:
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B57;
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B26:

    B27:
        MusicScoreMaker.Outgame.RankingMusicScoreListCellHighlightContents.UpdatePosition(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B57;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w9, #3
        if (ArmCondition.HS) goto B30;
        goto B33;

    B30:
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B57;
        // cmp w8, #3
        if (ArmCondition.HI) goto B33;

    B33:
        if (x21 == 0) goto B57;
        UI.CustomTextMesh.set_FontSize(/* … */);
        // cmp w8, #2
        if (ArmCondition.HI) goto B46;
        if (x21 == 0) goto B57;
        // cmp w9, #1
        if (ArmCondition.LT) goto B42;

    B38:
        // cmp w8, w9
        if (ArmCondition.HS) goto B58;
        if (x0 == 0) goto B57;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, w9
        if (ArmCondition.LT) goto B38;

    B42:
        MusicScoreMaker.Outgame.RankingMusicScoreListCellData.GetRankColor(/* … */);
        if (x21 == 0) goto B57;
        CallIndirect(x9);
        if (x0 == 0) goto B57;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B57;
        goto B56;

    B46:
        if (x21 == 0) goto B57;
        // cmp w9, #1
        if (ArmCondition.LT) goto B53;

    B49:
        // cmp w8, w9
        if (ArmCondition.HS) goto B58;
        if (x0 == 0) goto B57;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, w9
        if (ArmCondition.LT) goto B49;

    B53:
        if (x0 == 0) goto B57;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B57;

    B56:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        return;

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
    }

}
