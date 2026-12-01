// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.FilteredMusicElementListCell
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail;

class FilteredMusicElementListCell
{
    public FilteredMusicElementListCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B7;
        TMPro.TextMeshProUGUI.CalculateLayoutInputHorizontal(/* … */);
        if (x0 == 0) goto B7;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B7;
        TailCall(TMPro.TextMeshProUGUI.CalculateLayoutInputHorizontal);

    B7:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void SetArtistName(string artistName)
    {
        if (x0 == 0) goto B3;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B3;
        TailCall(TMPro.TextMeshProUGUI.CalculateLayoutInputHorizontal);

    B3:
        UnresolvedCall();
    }

    private void SetTitle(string title)
    {
        if (x0 == 0) goto B3;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B3;
        TailCall(TMPro.TextMeshProUGUI.CalculateLayoutInputHorizontal);

    B3:
        UnresolvedCall();
    }

    public void Setup(string title, string artistName)
    {
        if (x0 == 0) goto B7;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B7;
        TMPro.TextMeshProUGUI.CalculateLayoutInputHorizontal(/* … */);
        if (x0 == 0) goto B7;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B7;
        TMPro.TextMeshProUGUI.CalculateLayoutInputHorizontal(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B7:
        UnresolvedCall();
    }

    public void Setup(string title, string artistName, Action onApply)
    {
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.FilteredMusicElementListCell.Setup(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    public void SetupAsNoResult()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B11;
        TMPro.TextMeshProUGUI.CalculateLayoutInputHorizontal(/* … */);
        if (x0 == 0) goto B11;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B11;
        TMPro.TextMeshProUGUI.CalculateLayoutInputHorizontal(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B11:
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
