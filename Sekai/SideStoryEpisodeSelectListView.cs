// Sekai.SideStoryEpisodeSelectListView
namespace Sekai;

class SideStoryEpisodeSelectListView
{
    public SideStoryEpisodeSelectListView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CreateListView()
    {
        TailCall(Sekai.SideStoryEpisodeSelectListView.CreateListView);
    }

    private void CreateListView(SideStoryEpisodeSelectListView.TabType tabType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B27;
        if (x21 == 0) goto B7;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B8;
        if (w20 != 0) goto B10;
        UnresolvedCall();
        goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();

    B9:
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B27;
        StoryViewUtility.GetViewDataListByFilteredSortData(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B17;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B15:
        if (x8 == 0) goto B27;

    B17:
        if (x21 == 0) goto B27;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B25;
        goto B27;

    B24:
        CallIndirect(x8);
        if (x20 == 0) goto B27;

    B25:
        FixedSizeReuseScroller.Refresh(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B27;
        TailCall(UnityEngine.GameObject.SetActive);

    B27:
        UnresolvedCall();
    }

    private void OnChangeSortOrder(SortOrderBy sortOrder)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        TailCall(Sekai.SideStoryEpisodeSelectListView.CreateListView);

    B3:
        UnresolvedCall();
    }

    private void OnSetupCell(int dataIndex, int itemIndex, GameObject cellObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B17;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B7:
        if (x22 == 0) goto B17;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B15;
        goto B17;

    B14:
        CallIndirect(x8);
        if (x8 == 0) goto B17;

    B15:
        if (x21 == 0) goto B17;
        SideStoryCell.Setup(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    private void OnSorted(SortType sortType)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        TailCall(Sekai.SideStoryEpisodeSelectListView.CreateListView);

    B3:
        UnresolvedCall();
    }

    public void Refresh(SideStoryEpisodeSelectListView.ViewData viewData)
    {
        UnresolvedCall();
        if (x21 == 0) goto B4;
        if (x0 == 0) goto B4;
        _ = Story.SideStory.SideStoryFilteredData.IsAnyFiltered;
        if (x20 == 0) goto B4;
        UIPartsFilterButton.set_Filter(/* … */);
        TailCall(Sekai.SideStoryEpisodeSelectListView.CreateListView);

    B4:
        UnresolvedCall();
    }

    public void Setup(SideStoryEpisodeSelectListView.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        SideStoryEpisodeSelectListView.SetupTab(/* … */);
        SideStoryEpisodeSelectListView.SetupScroll(/* … */);
        SideStoryEpisodeSelectListView.CreateListView(/* … */);
        if (x20 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = Story.SideStory.SideStoryFilteredData.IsAnyFiltered;
        if (x21 == 0) goto B10;
        UIPartsFilterButton.Setup(/* … */);
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B10;
        Story.SideStory.SideStorySortDropdown.Setup(/* … */);
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Sekai.UIPartsSortOrder.Setup);

    B10:
        UnresolvedCall();
    }

    private void SetupScroll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener);

    B7:
        UnresolvedCall();
    }

    private void SetupTab()
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        UI.UIPartsTabGroup.Setup(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = MasterGameCharacter.FullName;
        if (x21 == 0) goto B12;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B9:
        if (w8 == 0) goto B13;
        UnresolvedCall();
        if (x20 == 0) goto B12;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
