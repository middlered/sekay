// Sekai.ScreenLayerRecollectionWishListModel
namespace Sekai;

class ScreenLayerRecollectionWishListModel
{
    public ScreenLayerRecollectionWishListModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<RecollectionSelectCardFilterDialog.SettingData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public void ChangeSelectedState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x9 == 0) goto B18;
        if (x10 == 0) goto B16;
        // cmp w9, w10
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
        goto B19;

    B17:
        UnresolvedCall();
        goto B19;

    B18:
        UnresolvedCall();

    B19:

    B20:
        UnresolvedCall();
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ChangeSelectingWishDetail(RecollectionGachaWishListViewData data)
    {
        // Generated implementations: 2, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x21 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (w8 == 0) goto B8;
        if (x22 == 0) goto B9;

    B6:
        if (x21 != 0) goto B12;
        goto B24;

    B8:
        UnresolvedCall();
        if (x22 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B24;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        // cmn w0, #1
        // ccmp w0, w20, #4, ne
        if (ArmCondition.EQ) goto B18;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B24;
        if (x22 == 0) goto B18;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallIndirect(x8);

    B18:
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B24;
        if (x22 == 0) goto B23;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallIndirect(x8);

    B23:
        // cmp w8, #0
        UnresolvedCall();
        return;

    B24:
        UnresolvedCall();
    }

    private bool ContainsCardSupplyId(MasterGachaDetail detail, int[] targetCardSupplyIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B6;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    private IEnumerable<RecollectionGachaWishListViewData> GetFilterDetailList(IEnumerable<RecollectionGachaWishListViewData> list)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>);
    }

    private List<RecollectionGachaWishListViewData> GetFilteredSelectableDetailList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        ScreenLayerRecollectionWishListModel.GetSortDetailList(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    private IEnumerable<RecollectionGachaWishListViewData> GetSortDetailList(IEnumerable<RecollectionGachaWishListViewData> list)
    {
        // Generated implementations: 4, 216 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x21 != 0) goto B9;
        goto B6;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x21 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B18;
        if (x20 != 0) goto B22;
        goto B19;

    B18:
        UnresolvedCall();
        if (x20 != 0) goto B22;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        TailCall(System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);
    }

    private bool IsCardSupplyTypeFilteringTarget(RecollectionGachaWishListViewData cardData, RecollectionSelectCardFilterDialog.FilterCardSupplyType[] filterTypes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        if (x20 == 0) goto B25;
        // cmp w8, #2
        if (ArmCondition.GT) goto B29;
        if (w8 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B35;
        // cmp w8, #2
        if (ArmCondition.NE) goto B13;
        goto B12;

    B29:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B34;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B36;
        // cmp w8, #5
        if (ArmCondition.NE) goto B13;
        goto B37;

    B33:
        goto B37;

    B34:
        goto B37;

    B13:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B15:
        if (w8 == 0) goto B23;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B35:
        goto B37;

    B36:

    B37:

    B12:
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B25:
        UnresolvedCall();
    }

    private bool IsFilterTarget(RecollectionGachaWishListViewData cardData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B34;
        if (x8 == 0) goto B34;
        if (w8 == 0) goto B7;
        CardUtility.IsUnitFilteringTarget(/* … */);
        if (w0 != 0) goto B8;
        goto B33;

    B7:
        UnresolvedCall();
        CardUtility.IsUnitFilteringTarget(/* … */);
        if (w0 == 0) goto B33;

    B8:
        if (x8 == 0) goto B34;
        if (w8 == 0) goto B36;
        CardUtility.IsAttributeFilteringTarget(/* … */);
        if (w0 != 0) goto B13;
        goto B33;

    B36:
        UnresolvedCall();
        CardUtility.IsAttributeFilteringTarget(/* … */);
        if (w0 == 0) goto B33;

    B13:
        if (x8 == 0) goto B34;
        if (w8 == 0) goto B38;
        CardUtility.IsAlreadyHaveFilteringTarget(/* … */);
        if (w0 != 0) goto B18;
        goto B33;

    B38:
        UnresolvedCall();
        CardUtility.IsAlreadyHaveFilteringTarget(/* … */);
        if (w0 == 0) goto B33;

    B18:
        if (x8 == 0) goto B34;
        if (x9 == 0) goto B34;
        if (w9 == 0) goto B41;
        CardUtility.IsCostumeFilteringTarget(/* … */);
        if (w0 != 0) goto B24;
        goto B33;

    B41:
        UnresolvedCall();
        CardUtility.IsCostumeFilteringTarget(/* … */);
        if (w0 == 0) goto B33;

    B24:
        if (x8 == 0) goto B34;
        // cmp w9, #1
        if (ArmCondition.NE) goto B28;
        ScreenLayerRecollectionWishListModel.IsCardSupplyTypeFilteringTarget(/* … */);
        if (w0 == 0) goto B33;
        if (x8 == 0) goto B34;

    B28:
        ScreenLayerRecollectionWishListModel.IsSkillTypeFilteringTarget(/* … */);
        if (w0 == 0) goto B33;
        if (x8 == 0) goto B34;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        TailCall(Sekai.CardUtility.IsCharacterFilteringTarget);

    B33:
        return Result();

    B34:
        UnresolvedCall();
    }

    private bool IsSkillTypeFilteringTarget(RecollectionGachaWishListViewData cardData, SkillFilterType[] filterTypes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        if (x20 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
    }

    public void SaveUserWishedDetail()
    {
        if (x0 == 0) goto B6;
        _ = MasterGachaModel.Id;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x20 == 0) goto B6;
        ApplicationLocalSettings.SetRecollectionGachaSelectedCardId(/* … */);
        ApplicationLocalSettings.SaveToStorage(/* … */);
        if (x8 == 0) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public void Setup(int gachaId, Action<RecollectionGachaWishListViewData> onChangeSelectingListViewData)
    {
        // Generated implementations: 5, 728 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterGacha(/* … */);
        UnresolvedCall();
        CallConstructor<MasterGachaModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = MasterGachaModel.Id;
        if (x22 == 0) goto B21;
        ApplicationLocalSettings.GetRecollectionGachaSelectedCardId(/* … */);
        if (x8 == 0) goto B21;
        GachaUtility.GetNextGachaBonusRewardSelectCard(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterCardSupplyGroupMap(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x1 != 0) goto B26;
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = MasterGachaModel.GachaDetails;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B21;
        if (x9 == 0) goto B21;
        // cmp w8, #1
        ScreenLayerRecollectionWishListModel.GetFilteredSelectableDetailList(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B19;
        goto B20;

    B19:

    B20:
        UnresolvedCall();
        UnresolvedCall();
        return;

    B21:
        UnresolvedCall();
    }

    public void UpdateFiltered(RecollectionSelectCardFilterDialog.SettingData filterSetting)
    {
        TailCall(Unresolved);
    }

    public void UpdateFilteredSelectableDetailList()
    {
        ScreenLayerRecollectionWishListModel.GetFilteredSelectableDetailList(/* … */);
        TailCall(Unresolved);
    }

    public RecollectionSelectCardFilterDialog.SettingData get_FilterSetting()
    {
        return Result();
    }

    public IReadOnlyList<RecollectionGachaWishListViewData> get_FilteredSelectableDetailList()
    {
        return Result();
    }

    public bool get_IsNeedSave()
    {
        if (x8 == 0) goto B2;
        // cmp x8, #0
        // ccmp x9, x10, #4, ne
        return Result();

    B2:
        // cmp x8, #0
        // ccmp x9, x10, #4, ne
        return Result();
    }

    public bool get_IsSelecting()
    {
        // cmp x8, #0
        return Result();
    }

    public MasterGachaModel get_MasterGachaModel()
    {
        return Result();
    }

    public MasterGachaDetail get_UserBackupWishDetail()
    {
        return Result();
    }

    public RecollectionGachaWishListViewData get_UserSelectingData()
    {
        return Result();
    }

    private void set_FilterSetting(RecollectionSelectCardFilterDialog.SettingData value)
    {
        TailCall(Unresolved);
    }

    private void set_FilteredSelectableDetailList(IReadOnlyList<RecollectionGachaWishListViewData> value)
    {
        TailCall(Unresolved);
    }

    private void set_MasterGachaModel(MasterGachaModel value)
    {
        TailCall(Unresolved);
    }

    private void set_UserBackupWishDetail(MasterGachaDetail value)
    {
        TailCall(Unresolved);
    }

    private void set_UserSelectingData(RecollectionGachaWishListViewData value)
    {
        TailCall(Unresolved);
    }

}
