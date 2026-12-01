// Sekai.Mysekai.FixtureTagSearch
namespace Sekai.Mysekai;

class FixtureTagSearch
{
    public FixtureTagSearch()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Close()
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public bool GetIsNotCreatedFilter()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int[] GetTagIds()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private void OnChangeNotCreatedFilter(bool isOn)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        FreeWordFilterContent.SetText(/* … */);
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    private void OnChangeSeriesSortOrderBy(SortOrderBy sortOrder)
    {
        if (x8 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureTagSearch.Refresh);

    B5:
        UnresolvedCall();
    }

    private void OnFiltered(string freeWord)
    {
        if (x0 == 0) goto B2;
        UnresolvedCall();
        TailCall(Sekai.Mysekai.FixtureTagSearch.Refresh);

    B2:
        UnresolvedCall();
    }

    public void OnFinishOpenAnimation()
    {
        Mysekai.FixtureTagSearch.RefreshFilterView(/* … */);
        if (x0 == 0) goto B3;
        Mysekai.HashTagList.RefreshListView(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.HashTagList.RefreshListView);

    B3:
        UnresolvedCall();
    }

    private void OnSelectSeriesTag(UIPartsHashTagViewModel viewModel)
    {
        if (x1 == 0) goto B2;
        Mysekai.FixtureTagSearch.SwitchRegisterTag(/* … */);
        TailCall(Sekai.Mysekai.FixtureTagSearch.Refresh);

    B2:
        UnresolvedCall();
    }

    private void OnSelectTag(UIPartsHashTagViewModel viewModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        Mysekai.FixtureTagSearch.SwitchRegisterTag(/* … */);
        if (x0 == 0) goto B5;
        UnresolvedCall();
        TailCall(Sekai.Mysekai.FixtureTagSearch.Refresh);

    B5:
        UnresolvedCall();
    }

    private void OnSelectedTag(UIPartsHashTagViewModel model)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        Mysekai.MysekaiFixtureFilteredData.RemoveTag(/* … */);
        TailCall(Sekai.Mysekai.FixtureTagSearch.Refresh);

    B3:
        UnresolvedCall();
    }

    private void Refresh(bool resetScrollPosition = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.FixtureTagSearch.RefreshHashTagData(/* … */);
        Mysekai.FixtureTagSearch.RefreshSeriesHashTagData(/* … */);
        Mysekai.FixtureTagSearch.RefreshFilterView(/* … */);
        if (x0 == 0) goto B20;
        Mysekai.HashTagList.RefreshListView(/* … */);
        if (x0 == 0) goto B20;
        Mysekai.HashTagList.RefreshListView(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        FreeWordFilterContent.SetText(/* … */);
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B9;
        // cmp w8, #5
        if (ArmCondition.GE) goto B16;

    B9:
        if (x0 == 0) goto B20;
        FreeWordFilterContent.SetEnable(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        _ = TMPro.TMP_Text.transform;
        if (x0 == 0) goto B20;
        UnityEngine.Transform.SetAsLastSibling(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B20;
        TailCall(UnityEngine.Transform.SetAsLastSibling);

    B16:
        if (x0 == 0) goto B20;
        FreeWordFilterContent.SetText(/* … */);
        if (x0 == 0) goto B20;
        FreeWordFilterContent.SetEnable(/* … */);
        if (x0 == 0) goto B20;
        TailCall(UnityEngine.GameObject.SetActive);

    B20:
        UnresolvedCall();
    }

    private void RefreshFilterView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.MysekaiFixtureTagUtility.CreateHashTagViewModel(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiFixtureSearchSelectedTag.UpdateTags);

    B5:
        UnresolvedCall();
    }

    private void RefreshHashTagData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B21;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B10;
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B6:
        if (w8 == 0) goto B16;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B8:
        if (x8 != 0) goto B18;
        goto B21;

    B10:
        if (x8 == 0) goto B21;
        Mysekai.MysekaiFixtureTagUtility.GetMasterMysekaiFixtureTags(/* … */);
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B21;
        goto B20;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B17:
        UnresolvedCall();
        if (x8 == 0) goto B21;

    B18:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B21;

    B20:
        TailCall(Sekai.Mysekai.HashTagList.SetupData);

    B21:
        UnresolvedCall();
    }

    private void RefreshSeriesHashTagData()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        _ = MasterDataManager.GetMysekaiFixtureTags;
        if (w8 == 0) goto B7;
        if (x21 == 0) goto B8;

    B5:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B11;
        goto B16;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B16;

    B11:
        if (w8 == 0) goto B13;
        System.Linq.Enumerable.Reverse<__Il2CppFullySharedGenericType>(/* … */);

    B13:
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B16;
        TailCall(Sekai.Mysekai.HashTagList.SetupData);

    B16:
        UnresolvedCall();
    }

    private void RefreshTagListView(bool resetScrollPosition)
    {
        if (x0 == 0) goto B3;
        Mysekai.HashTagList.RefreshListView(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.HashTagList.RefreshListView);

    B3:
        UnresolvedCall();
    }

    public void RefreshView(bool resetScrollPosition = false)
    {
        Mysekai.FixtureTagSearch.RefreshFilterView(/* … */);
        if (x0 == 0) goto B3;
        Mysekai.HashTagList.RefreshListView(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.HashTagList.RefreshListView);

    B3:
        UnresolvedCall();
    }

    public void Setup(MysekaiFixtureFilteredData filteredData, bool isShowNotCreatedFilter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        Mysekai.FixtureTagSearch.SetupFreeWordFilter(/* … */);
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        UIPartsSortOrder.Setup(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (x8 == 0) goto B8;
        Mysekai.FixtureTagSearch.SetupNotCreatedFilterCheckBox(/* … */);
        TailCall(Sekai.Mysekai.FixtureTagSearch.Refresh);

    B8:
        UnresolvedCall();
    }

    private void SetupFreeWordFilter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        FreeWordFilterContent.SetText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void SetupNotCreatedFilterCheckBox(bool isShowNotCreatedFilter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x9 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private void SwitchRegisterTag(int tagId)
    {
        if (x0 == 0) goto B9;
        Mysekai.MysekaiFixtureFilteredData.Contains(/* … */);
        if (w8 == 0) goto B4;
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.MysekaiFixtureFilteredData.RemoveTag);

    B4:
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp w8, #4
        if (ArmCondition.GT) goto B8;
        TailCall(Sekai.Mysekai.MysekaiFixtureFilteredData.AddTag);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

}
