// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicScoreTagFilterCell
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail;

class MusicScoreTagFilterCell
{
    public MusicScoreTagFilterCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AdjustCellWidth()
    {
        if (x0 == 0) goto B4;
        _ = MusicScoreMaker.OutGame.MusicScoreTagCell.OffsetX;
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.MusicScoreTagCell.GetTextWidth(/* … */);
        if (x19 == 0) goto B4;
        _ = UnityEngine.RectTransform.sizeDelta;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B4:
        UnresolvedCall();
    }

    public void Dispose()
    {
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllListeners);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(MusicScoreTagFilterCellData data, Action<int> onClicked)
    {
        // Generated implementations: 1, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B9;
        MusicScoreMaker.OutGame.MusicScoreTagCell.Show(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        MusicScoreMaker.OutGame.MusicScoreTagCell.Setup(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicScoreTagFilterCell.AdjustCellWidth);

    B9:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
