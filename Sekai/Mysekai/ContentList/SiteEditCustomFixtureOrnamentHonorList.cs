// Sekai.Mysekai.ContentList.SiteEditCustomFixtureOrnamentHonorList
namespace Sekai.Mysekai.ContentList;

class SiteEditCustomFixtureOrnamentHonorList
{
    public SiteEditCustomFixtureOrnamentHonorList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private List<HonorUtility.HonorGroupData> CreateHonorGroupData()
    {
        // Generated implementations: 2, 64 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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
        if (w8 == 0) goto B6;
        CustomProfile.CustomProfileUtility.GetSelectableUserHonor(/* … */);
        if (w8 == 0) goto B70;

    B69:
        if (x1 != 0) goto B73;
        goto B71;

    B6:
        UnresolvedCall();
        CustomProfile.CustomProfileUtility.GetSelectableUserHonor(/* … */);
        if (w8 != 0) goto B69;

    B70:
        UnresolvedCall();
        if (x1 != 0) goto B73;

    B71:
        if (w9 != 0) goto B72;
        UnresolvedCall();

    B72:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B73:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:
        if (x1 != 0) goto B78;
        if (w9 != 0) goto B77;
        UnresolvedCall();

    B77:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B78:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B34;

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if ((w9 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B80:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B48;
        if (x8 == 0) goto B50;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        if (x8 == 0) goto B40;
        UnresolvedCall();
        CallConstructor<HonorUtility.HonorGroupData>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B31:
        if (x8 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B38;
        HonorUtility.HonorGroupData.AddHonor(/* … */);
        goto B20;

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B42;

    B35:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B36:
        if (x19 == 0) goto B41;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B38:
        UnresolvedCall();
        goto B52;

    B39:
        UnresolvedCall();
        goto B52;

    B40:
        UnresolvedCall();
        goto B52;

    B41:
        UnresolvedCall();

    B42:
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        goto B45;

    B44:

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B49;

    B48:
        UnresolvedCall();
        goto B52;

    B49:
        if (x8 != 0) goto B51;

    B50:
        UnresolvedCall();
        goto B52;

    B51:
        UnresolvedCall();

    B52:
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;

    B65:
        // cmp w1, #1
        if (ArmCondition.NE) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B36;
        UnresolvedCall();

    B68:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B6;
        System.Array.Clear(/* … */);

    B6:
        TailCall(Unresolved);

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private IEnumerable<UserResource> GetFilteredCellDataList(List<UserResource> cellDatas)
    {
        if ((w8 & (1UL << 0)) != 0) goto B1;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B1:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B9;
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B4:
        if (w8 == 0) goto B12;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        return Result();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>);

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B7;
    }

    private string GetSortTypeAlphabeticalOrderOrderValue(UserResource sort)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        _ = UserResource.ResourceType;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w20, #0x20
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterBondsHonor(/* … */);
        if (x0 == 0) goto B13;
        goto B12;

    B7:
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterHonor(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B15;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterHonorGroup(/* … */);
        if (x0 == 0) goto B13;

    B12:
        goto B14;

    B13:

    B14:
        // cmp x8, #0
        return Result();

    B15:
        UnresolvedCall();
    }

    private int GetSortTypeDefaultOrderValue(UserResource sort)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterHonor(/* … */);
        if (x0 == 0) goto B6;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    protected override bool HasCellDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void Initialize(Action<MysekaiCustomFixtureOrnamentHonorData, int> onSelectCell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        Mysekai.ContentList.ContentListSortDropDown.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B5;
        UIPartsFilterButton.Initialize(/* … */);
        CallIndirect(x9);
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentHonorList.CreateHonorGroupData(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    protected override void InitializeListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        TailCall(Sekai.Mysekai.ContentList.SiteEditContentListViewBase.InitializeListView);

    B5:
        UnresolvedCall();
    }

    private void InvokeOnSelectCell(int index, BondsUtility.BondsHonorStruct data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiCustomFixtureOrnamentHonorData>(/* … */);
        CallIndirect(x8);

    B4:
        return;
    }

    private void InvokeOnSelectCell(int index, HonorUtility.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiCustomFixtureOrnamentHonorData>(/* … */);
        CallIndirect(x8);

    B4:
        return;
    }

    private bool IsBondsHonor(UserResource target)
    {
        if (x1 == 0) goto B2;
        _ = UserResource.ResourceType;
        // cmp w0, #0x20
        return Result();

    B2:
        UnresolvedCall();
    }

    private bool IsFiltered()
    {
        // cmp w8, #0
        return Result();
    }

    private bool IsHonorTypeMatch(string honorType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #3
        if (ArmCondition.NE) goto B15;
        goto B11;

    B14:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B9:
        return Result();

    B10:

    B11:
        TailCall(System.String.op_Equality);

    B15:
        return Result();

    B16:
        goto B11;
    }

    private bool IsValidFilter(UserResource target)
    {
        // cmp w9, #2
        if (ArmCondition.GT) goto B12;
        if (w9 == 0) goto B14;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B13;
        // cmp w9, #2
        if (ArmCondition.NE) goto B15;
        if (x1 == 0) goto B7;
        _ = UserResource.ResourceType;
        // cmp w0, #0x20
        return Result();

    B12:
        // cmp w9, #2
        if (ArmCondition.HS) goto B15;

    B13:
        TailCall(Sekai.Mysekai.ContentList.SiteEditCustomFixtureOrnamentHonorList.IsValidHonor);

    B14:

    B15:
        return Result();

    B7:
        UnresolvedCall();
    }

    private bool IsValidHonor(UserResource target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterHonor(/* … */);
        if (x0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterHonorGroup(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.ContentList.SiteEditCustomFixtureOrnamentHonorList.IsHonorTypeMatch);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem item, int listIndex)
    {
        // Generated implementations: 1, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B16;
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x21 == 0) goto B11;
        // cmp w10, w8
        if (ArmCondition.LO) goto B17;
        // cmp x9, x1
        if (ArmCondition.NE) goto B17;
        // cmp w10, w8
        if (ArmCondition.LO) goto B17;
        // cmp x8, x1
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();
        if (x21 != 0) goto B12;
        goto B16;

    B11:
        UnresolvedCall();
        if (x21 == 0) goto B16;

    B12:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.ContentList.UIPartsHonorThumbnailListViewItem.Setup(/* … */);
        if (x8 == 0) goto B15;
        CallIndirect(x9);

    B15:
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    private void OnFiltered(HonorGroupFilterType filterType)
    {
        if (x0 == 0) goto B2;
        // cmp w1, #0
        UIPartsFilterButton.set_Filter(/* … */);
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        return;
    }

    private void OpenBondsHonorRarityAndSizeSelectDialog(int resourceId, int index)
    {
        // Generated implementations: 1, 188 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterBondsHonor(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.BondsUtility.OpenBondsHonorRarityAndSizeSelectDialog);

    B6:
        UnresolvedCall();
    }

    private void RefreshFilterButton()
    {
        if (x0 == 0) goto B5;
        // cmp w8, #0
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B5:
        UnresolvedCall();
    }

    private void SelectContent(UserResource honorResource, int index)
    {
        // Generated implementations: 1, 76 bytes total.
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B27;
        _ = UserResource.ResourceType;
        // cmp w0, #0x20
        if (ArmCondition.EQ) goto B19;
        // cmp w0, #0x10
        if (ArmCondition.NE) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterHonor(/* … */);
        if (x0 == 0) goto B27;
        if (x22 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterHonorGroup(/* … */);
        if (x0 == 0) goto B27;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B23;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterHonor(/* … */);
        UnresolvedCall();
        CallConstructor<HonorUtility.ViewData>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x22 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiCustomFixtureOrnamentHonorData>(/* … */);
        CallIndirect(x8);

    B18:
        return;

    B19:
        TailCall(Sekai.Mysekai.ContentList.SiteEditCustomFixtureOrnamentHonorList.OpenBondsHonorRarityAndSizeSelectDialog);

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        HonorUtility.CanSelectHonorBackgroundAndWord(/* … */);
        if (w0 == 0) goto B26;
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentHonorList.ShowHonorBackgroundAndWordSelectDialog(/* … */);
        return;

    B26:
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentHonorList.ShowHonorRaritySelectDialog(/* … */);
        return;

    B27:
        UnresolvedCall();
    }

    private void ShowFilterDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B9;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B9:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B8;
        TailCall(Sekai.HonorGroupFilterDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void ShowHonorBackgroundAndWordSelectDialog(HonorUtility.HonorGroupData honorGroupData, int index)
    {
        // Generated implementations: 2, 440 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B28;
        _ = HonorUtility.HonorGroupData.MainViewData;
        if (x0 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (w9 == 0) goto B18;
        HonorUtility.FindEquippedProfileHonor(/* … */);
        if (x0 == 0) goto B19;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterHonor(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x23 == 0) goto B28;
        MasterDataManager.GetMasterHonorBackground(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B18:
        UnresolvedCall();
        HonorUtility.FindEquippedProfileHonor(/* … */);
        if (x0 != 0) goto B11;

    B19:
        goto B26;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x24 == 0) goto B28;
        MasterDataManager.GetMasterHonorWord(/* … */);
        goto B26;

    B25:

    B26:
        if (x20 == 0) goto B28;
        HonorBackgroundAndWordSelectDialog.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B28:
        UnresolvedCall();
    }

    private void ShowHonorRaritySelectDialog(HonorUtility.HonorGroupData honorGroupData, int index)
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B8;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        TailCall(Sekai.HonorRaritySelectDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private IEnumerable<UserResource> SortCellDataList(IEnumerable<UserResource> sortList, SortType sortType, SortOrderBy sortOrder)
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
        // cmp w22, #4
        if (ArmCondition.EQ) goto B10;
        if (w22 != 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w19 != 0) goto B5;

    B7:
        return Result();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w19 == 0) goto B7;

    B5:
        TailCall(System.Linq.Enumerable.Reverse<__Il2CppFullySharedGenericType>);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateCellDataList(SortType sortType, SortOrderBy sortOrder)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UserResourceFactory.GetUserResources(/* … */);
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentHonorList.GetFilteredCellDataList(/* … */);
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentHonorList.SortCellDataList(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B14;
        UI.ListView.SetContentPosition(/* … */);
        TailCall(Sekai.Mysekai.ContentList.SiteEditContentListViewBase.SetNothingMessage);

    B14:
        UnresolvedCall();
    }

    public override void UpdateView()
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        Mysekai.ContentList.SiteEditCustomFixtureOrnamentHonorList.UpdateCellDataList(/* … */);
        if (x0 == 0) goto B4;
        // cmp w8, #0
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B4:
        UnresolvedCall();
    }

}
