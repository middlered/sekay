// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.FilteredMusicElementListView
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail;

class FilteredMusicElementListView
{
    public FilteredMusicElementListView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AdjustHeight()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.FilteredMusicElementListView.CalculateTotalHeight(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x9, x8
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.FilteredMusicElementListView.ApplyHeightIfChanged);

    B6:
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;
    }

    private void ApplyHeightIfChanged(RectTransform rectTransform, float totalHeight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        _ = UnityEngine.RectTransform.sizeDelta;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        // fcmp s1, s2
        // fcmp s1, s2
        // fcmp s2, s1
        if (ArmCondition.PL) goto B7;
        return;

    B7:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate);

    B10:
        UnresolvedCall();
    }

    private float CalculateTotalHeight()
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        _ = UnityEngine.RectOffset.vertical;
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B5;
        // cmp w10, #3
        // cmp w10, #4
        // cmp w10, #1
        return Result();

    B5:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void Hide()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.ListView.Hide);

    B2:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem cell, int index)
    {
        // Generated implementations: 1, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        if (x19 == 0) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.FilteredMusicElementListCell.SetupAsNoResult);

    B9:
        if ((w21 & (1UL << 31)) != 0) goto B5;
        if (x8 == 0) goto B15;
        // cmp w9, w21
        if (ArmCondition.LE) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x22 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.FilteredMusicElementListCell.Setup(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B15:
        UnresolvedCall();
    }

    public void Refresh(FilteredMusicElementData[] filteredMusicElementDataArray, string word)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        goto B6;

    B4:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B6:
        if (x20 == 0) goto B13;

    B8:
        if (x0 == 0) goto B13;
        UI.ListView.CreateViewItem(/* … */);
        if (x0 == 0) goto B13;
        UI.ListView.SetContentFirstIndex(/* … */);
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.FilteredMusicElementListView.AdjustHeight(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        // cmp w20, #3
        TailCall(UnityEngine.Behaviour.set_enabled);

    B13:
        UnresolvedCall();
    }

    public void Setup(Action<int> onApply)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void Show()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.ListView.Show);

    B2:
        UnresolvedCall();
    }

}
