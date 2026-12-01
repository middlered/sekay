// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.FilteredMusicElementCell
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail;

class FilteredMusicElementCell
{
    public FilteredMusicElementCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B5;
        TailCall(TMPro.TextMeshProUGUI.CalculateLayoutInputHorizontal);

    B5:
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

    private void SetTitle(string title)
    {
        if (x0 == 0) goto B3;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B3;
        TailCall(TMPro.TextMeshProUGUI.CalculateLayoutInputHorizontal);

    B3:
        UnresolvedCall();
    }

    public void Setup(string title)
    {
        if (x0 == 0) goto B3;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B3;
        TailCall(TMPro.TextMeshProUGUI.CalculateLayoutInputHorizontal);

    B3:
        UnresolvedCall();
    }

    public void Setup(string title, Action onApply)
    {
        if (x0 == 0) goto B3;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B3;
        TMPro.TextMeshProUGUI.CalculateLayoutInputHorizontal(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B3:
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
