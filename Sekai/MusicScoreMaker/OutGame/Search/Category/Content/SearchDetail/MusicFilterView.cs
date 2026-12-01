// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicFilterView
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail;

class MusicFilterView
{
    public MusicFilterView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ApplyFilterState()
    {
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B15;
        if (x0 != 0) goto B5;
        goto B8;

    B15:
        System.String.IsNullOrEmpty(/* … */);
        if (x0 == 0) goto B8;

    B5:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    public void ApplyFilteredMusicElement()
    {
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicElementFreeWordFilterView.ApplyFilteredMusicElement(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Canvas.set_overrideSorting(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        UI.ListView.Hide(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicFilterView.ApplyFilterState);

    B6:
        UnresolvedCall();
    }

    public void ApplyFilteredMusicElements()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B10;
        System.String.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (x0 == 0) goto B10;
        UnityEngine.Canvas.set_overrideSorting(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(Sekai.UI.ListView.Hide);

    B9:
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicFilterView.OpenListView);

    B10:
        UnresolvedCall();
    }

    public void Clear()
    {
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicElementFreeWordFilterView.Clear(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.Canvas.set_overrideSorting(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        UI.ListView.Hide(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicFilterView.ApplyFilterState);

    B5:
        UnresolvedCall();
    }

    private void CloseListView()
    {
        if (x0 == 0) goto B4;
        UnityEngine.Canvas.set_overrideSorting(/* … */);
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.ListView.Hide);

    B4:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x20 == 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    private void OnFocusFilter()
    {
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicFilterView.ApplyFilteredMusicElements(/* … */);
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicElementFreeWordFilterView.Clear);

    B5:
        UnresolvedCall();
    }

    private void OnSubmitEdit(string freeWord)
    {
        if (x9 == 0) goto B2;
        CallIndirect(x10);

    B2:
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicFilterView.ApplyFilterState);
    }

    private void OpenListView()
    {
        if (x0 == 0) goto B6;
        UnityEngine.Canvas.set_overrideSorting(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        UI.ListView.Show(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.FilteredMusicElementListView.Refresh);

    B6:
        UnresolvedCall();
    }

    public void Setup(MusicFilterViewData viewData, Action onFocusMusicFilter, Action<string> onValueChangedEdit, Action<string> onSubmitEdit, Action<int> onFilteredMusic, Action onClearFilter)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B10;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicElementFreeWordFilterView.Setup(/* … */);
        if (x0 == 0) goto B10;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.FilteredMusicElementListView.Setup(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UI.ListView.Hide(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B10;
        TouchController.SetHitTarget(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B10;
        UnresolvedCall();
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicFilterView.ApplyFilterState);

    B10:
        UnresolvedCall();
    }

}
