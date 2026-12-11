// Sekai.CustomProfile.CustomProfileSelectMemberSubWindow
namespace Sekai.CustomProfile;

class CustomProfileSelectMemberSubWindow
{
    public CustomProfileSelectMemberSubWindow()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    private void OnUpdateSelectList(CustomProfileSelectMemberSubWindow.StateType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        // cmp w20, #0
        CustomProfile.CustomProfileSelectMemberSubWindow.SetActiveSortOptions(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        // cmp w20, #2
        UnityEngine.GameObject.SetActive(/* … */);
        CustomProfile.CustomProfileSelectMemberSubWindow.UpdateFilterView(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void OnUpdateSortOption(CustomProfileUtility.SortType type, SortOrderBy orderBy)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (w20 == 0) goto B6;
        // cmp w20, #1
        if (ArmCondition.NE) goto B7;
        goto B8;

    B6:
        goto B8;

    B7:

    B8:
        if (x0 == 0) goto B12;
        UIPartsSortFilterButton.set_TextKey(/* … */);
        CP.SystemUtility.SafeCallback(/* … */);
        if (x8 == 0) goto B11;
        TailJumpIndirect(x3);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void SetActiveSortOptions(bool active)
    {
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    public void SetMemorializationPublishBaseTime(long baseTime)
    {
        return;
    }

    public override void Setup(CustomProfileSubWindowData data)
    {
        // Generated implementations: 1, 4 bytes total.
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
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<FSM.StateMachine<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CustomProfile.SelectCardState>(/* … */);
        if (x20 == 0) goto B13;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.SelectStandImageState>(/* … */);
        if (x20 == 0) goto B13;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.SelectMemberIconState>(/* … */);
        if (x20 == 0) goto B13;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UIPartsFilterButton.Setup(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        UI.UIPartsTabGroup.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        return;

    B13:
        UnresolvedCall();
    }

    public void SetupFilterSortData(CustomProfileSelectMemberSubWindow.FilterSortData filterSortData, Action<CustomProfileSelectMemberSubWindow.FilterSortData> onUpdateFilterSort)
    {
        // Generated implementations: 2, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        UIPartsSortOrder.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B11;
        UIPartsSortFilterButton.Setup(/* … */);
        if (x8 == 0) goto B11;
        CustomProfile.CustomProfileSelectMemberSubWindow.OnUpdateSortOption(/* … */);
        if (x8 == 0) goto B11;
        CustomProfile.CustomProfileSelectMemberSubWindow.OnUpdateSelectList(/* … */);
        TailCall(Sekai.CustomProfile.CustomProfileSelectMemberSubWindow.UpdateFilterView);

    B11:
        UnresolvedCall();
    }

    private void ShowFilterDialog()
    {
        // Generated implementations: 2, 1000 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B9;
        if (x23 == 0) goto B10;

    B7:
        if (x21 != 0) goto B13;
        goto B40;

    B9:
        UnresolvedCall();
        if (x23 != 0) goto B7;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B40;

    B13:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B22;
        if (w8 != 0) goto B27;
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x21 == 0) goto B40;
        CharacterFilterDialog.Setup(/* … */);
        if (x8 == 0) goto B40;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B40;
        CustomProfileMemberFilterDialog.SetFilterRarityTypes(/* … */);
        if (x0 == 0) goto B40;
        if (x8 == 0) goto B40;
        TailCall(Sekai.CustomProfileMemberFilterDialog.SetFilterIllustVariants);

    B22:
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 == 0) goto B40;
        CharacterFilterDialog.Setup(/* … */);
        if (x0 == 0) goto B40;
        CustomProfileMemberFilterDialog.SetActiveRarityFilter(/* … */);
        if (x0 == 0) goto B40;
        TailCall(Sekai.CustomProfileMemberFilterDialog.SetActiveIllustVariantFilter);

    B27:
        if (x0 == 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B30:
        if (w8 == 0) goto B38;

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        CP.LogUtility.LogError(/* … */);
        return;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B40:
        UnresolvedCall();
    }

    private void UpdateFilterView()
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
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.EQ) goto B20;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B15;
        if (w8 != 0) goto B40;
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        CharacterUtility.GetAllCharacterIds(/* … */);
        if (x0 == 0) goto B36;
        // cmp w21, w8
        if (ArmCondition.NE) goto B51;
        if (x8 == 0) goto B36;
        if (x21 == 0) goto B36;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x0 == 0) goto B36;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        if (x8 == 0) goto B36;
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        CardList.IsAllFilterIllustVariants(/* … */);
        if (x20 != 0) goto B52;
        goto B36;

    B15:
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        CharacterUtility.GetAllCharacterIds(/* … */);
        if (x0 == 0) goto B36;
        if (x19 == 0) goto B36;
        // cmp w20, w8
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B20:
        if (x0 == 0) goto B36;
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B40:
        if (x0 == 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B53;
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B51:
        if (x20 == 0) goto B36;

    B52:
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B53:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B23:
        if (w8 == 0) goto B34;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CP.LogUtility.LogError(/* … */);
        return;

    B36:
        UnresolvedCall();
    }

    public List<int> get_CharacterIdFilter()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public CardList.FilterIllustVariant[] get_IllustVariantFilter()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public List<ProfileContentViewBase> get_PlacedContents()
    {
        return Result();
    }

    public CardRarityFilterType[] get_RarityFilter()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public SortOrderBy get_SortOrderBy()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public CustomProfileUtility.SortType get_SortType()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public List<int> get_StandImageCharacterIdFilter()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public void set_ActiveEmpty(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    private void set_PlacedContents(List<ProfileContentViewBase> value)
    {
        TailCall(Unresolved);
    }

}
