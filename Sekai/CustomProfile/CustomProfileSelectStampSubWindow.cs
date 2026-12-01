// Sekai.CustomProfile.CustomProfileSelectStampSubWindow
namespace Sekai.CustomProfile;

class CustomProfileSelectStampSubWindow
{
    public CustomProfileSelectStampSubWindow()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<StampListDataService>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    private void ButtonViewUpdate()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B18;
        if (w8 != 0) goto B19;
        if (x0 == 0) goto B15;
        UIPartsFilterButton.Show(/* … */);
        goto B6;

    B18:
        if (x0 == 0) goto B15;
        UIPartsFilterButton.Hide(/* … */);

    B6:
        if (x0 == 0) goto B15;
        UIPartsSortOrder.Show(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B19:
        if (x0 == 0) goto B15;
        UIPartsFilterButton.Hide(/* … */);
        if (x0 == 0) goto B15;
        UIPartsSortOrder.Hide(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B15:
        UnresolvedCall();
    }

    public override void Close()
    {
        StampViewLocalSetting.LoadFromStorage(/* … */);
        if (x0 == 0) goto B3;
        if (x0 == 0) goto B3;
        StampLocalSetting.Set(/* … */);
        StampViewLocalSetting.SaveToStorage(/* … */);
        TailCall(Sekai.SubWindowDialog.Close);

    B3:
        UnresolvedCall();
    }

    private void LoadStampViewSetting()
    {
        StampViewLocalSetting.LoadFromStorage(/* … */);
        if (x0 == 0) goto B4;
        if (x8 == 0) goto B4;
        UnresolvedCall();
        if (x8 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
    }

    private void OnClickFilterButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        TailCall(Sekai.CharacterFilterDialog.Setup);

    B7:
        UnresolvedCall();
    }

    private void OnCloseFilterDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B10;

    B3:
        if (x0 == 0) goto B14;
        CharacterFilterDialog.GetCheckedIds(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        CharacterFilterDialog.GetOtherChecked(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        CustomProfile.CustomProfileSelectStampSubWindow.SortAllStamps(/* … */);
        if (x8 == 0) goto B14;
        // cmp w8, #0x1a
        if (ArmCondition.NE) goto B11;
        // cmp w8, #0
        goto B12;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B3;

    B10:
        return;

    B11:

    B12:
        if (x0 == 0) goto B14;
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B14:
        UnresolvedCall();
    }

    private void OnSelectedItem(int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterStamp(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateStampData>(/* … */);
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        CallConstructor<CustomProfile.SelectContentInfo>(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void OnTabSelectIndexChanged(int index)
    {
        CustomProfile.CustomProfileSelectStampSubWindow.SortAllStamps(/* … */);
        TailCall(Sekai.CustomProfile.CustomProfileSelectStampSubWindow.ButtonViewUpdate);
    }

    private void OnToggleChange(int page)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x22 == 0) goto B4;
        FixedSizeReuseScroller.GetScrollPosition(/* … */);
        if (x21 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        CustomProfile.CustomProfileSelectStampSubWindow.SortAllStamps(/* … */);
        CustomProfile.CustomProfileSelectStampSubWindow.ButtonViewUpdate(/* … */);
        CustomProfile.CustomProfileSelectStampSubWindow.RefreshList(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B15;
        if (x20 == 0) goto B4;
        FixedSizeReuseScroller.SetScrollPosition(/* … */);

    B15:
        return;

    B4:
        UnresolvedCall();
    }

    private void OnUpdateItem(int dataIndex, int itemIndex, GameObject instance)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (x20 == 0) goto B7;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        StampSettingCell.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void RefreshList(bool resetScroll = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        StampListDataService.SortAllStamps(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.FixedSizeReuseScroller.Refresh);

    B6:
        UnresolvedCall();
    }

    private void SetSortModeText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        goto B7;

    B5:
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B9;
        TailCall(Sekai.UIPartsSortFilterButton.set_TextKey);

    B9:
        UnresolvedCall();
    }

    public override void Setup(CustomProfileSubWindowData data)
    {
        // Generated implementations: 1, 108 bytes total.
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
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UserDataManager.GetStamps(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x1 != 0) goto B22;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        StampViewLocalSetting.LoadFromStorage(/* … */);
        if (x0 == 0) goto B17;
        if (x8 == 0) goto B17;
        UnresolvedCall();
        if (x8 == 0) goto B17;
        CustomProfile.CustomProfileSelectStampSubWindow.SetupSortData(/* … */);
        TailCall(Sekai.CustomProfile.CustomProfileSelectStampSubWindow.SetupTabGroup);

    B17:
        UnresolvedCall();
    }

    private void SetupSortData()
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        // cmp w8, #0x1a
        if (ArmCondition.NE) goto B5;
        // cmp w8, #0
        goto B6;

    B5:

    B6:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B18;
        UIPartsFilterButton.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B18;
        UIPartsSortOrder.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B18;
        UIPartsSortFilterButton.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if (w8 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        goto B16;

    B14:
        goto B16;

    B15:

    B16:
        if (x0 == 0) goto B18;
        TailCall(Sekai.UIPartsSortFilterButton.set_TextKey);

    B18:
        UnresolvedCall();
    }

    private void SetupTabGroup()
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B14;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B14;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B14;
        // cmp w9, #2
        if (ArmCondition.LS) goto B15;
        if (x21 == 0) goto B14;
        UnresolvedCall();
        if (x8 == 0) goto B14;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B14;
        // cmp w9, #4
        if (ArmCondition.LS) goto B15;
        UnresolvedCall();
        if (x20 == 0) goto B14;
        StampListDataService.SetupFavoriteStampTabsName(/* … */);
        TailCall(Sekai.CustomProfile.CustomProfileSelectStampSubWindow.OnToggleChange);

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private void SortAllStamps()
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B27:
        // cmp w8, #1
        if (ArmCondition.LE) goto B31;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #4
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B26;
        goto B36;

    B31:
        if (w8 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B26;
        StampListDataService.CollectUserTextStamps(/* … */);
        if (w8 != 0) goto B19;
        goto B18;

    B12:
        if (x0 == 0) goto B26;
        goto B36;

    B14:
        if (x0 == 0) goto B26;

    B36:
        StampListDataService.CollectValidUserFavoriteStamps(/* … */);
        if (w8 != 0) goto B19;
        goto B18;

    B38:
        if (x0 == 0) goto B26;
        StampListDataService.CollectUserCharacterStamps(/* … */);
        if (w8 != 0) goto B19;
        goto B18;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (x21 != 0) goto B23;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        FixedSizeReuseScroller.Refresh(/* … */);
        TailCall(Sekai.CustomProfile.CustomProfileSelectStampSubWindow.UpdateEmptyText);

    B26:
        UnresolvedCall();
    }

    private void ToggleSort()
    {
        if (x8 == 0) goto B8;
        // cmp w8, #0
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        TailCall(Sekai.CustomProfile.CustomProfileSelectStampSubWindow.RefreshList);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void ToggleSortBy()
    {
        // cmp w8, #1
        // cmp w8, #0
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if (w8 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        goto B7;

    B5:
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B9;
        UIPartsSortFilterButton.set_TextKey(/* … */);
        TailCall(Sekai.CustomProfile.CustomProfileSelectStampSubWindow.RefreshList);

    B9:
        UnresolvedCall();
    }

    private void UpdateEmptyText()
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
        // cmp w9, #3
        if (ArmCondition.HS) goto B10;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        if (x19 != 0) goto B18;
        goto B40;

    B10:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B19;
        if (w8 != 0) goto B22;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B40;

    B18:
        TailJumpIndirect(x3);

    B19:
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        TailCall(UnityEngine.GameObject.SetActive);

    B22:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B24:
        if (w8 == 0) goto B38;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B40;
        CallIndirect(x9);
        return;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B40:
        UnresolvedCall();
    }

    private bool get__isFiltering()
    {
        if (x8 == 0) goto B8;
        // cmp w8, #0x1a
        if (ArmCondition.NE) goto B7;
        // cmp w8, #0
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

}
