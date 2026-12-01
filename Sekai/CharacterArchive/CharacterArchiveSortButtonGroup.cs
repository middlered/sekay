// Sekai.CharacterArchive.CharacterArchiveSortButtonGroup
namespace Sekai.CharacterArchive;

class CharacterArchiveSortButtonGroup
{
    public CharacterArchiveSortButtonGroup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void DisableClick()
    {
        if (x0 == 0) goto B5;
        UIPartsFilterButton.DisableClick(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsSortOrder.DisableClick);

    B5:
        UnresolvedCall();
    }

    public void EnableClick()
    {
        if (x0 == 0) goto B5;
        UIPartsFilterButton.EnableClick(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsSortOrder.EnableClick);

    B5:
        UnresolvedCall();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        UIPartsFilterButton.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        CharacterArchive.CharacterArchiveMemberSortDropdown.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Sekai.UIPartsSortOrder.Initialize);

    B6:
        UnresolvedCall();
    }

    private void OnClickFilterButton()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void OnClickOrder(SortOrderBy sortOrderBy)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    private void OnCloseSortDropdown(int selectedIndex)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public void RegisterCallbackOnClickFilterButton(Action onClickFilterButton)
    {
        TailCall(Unresolved);
    }

    public void RegisterCallbackOnClickMemberSortButton(Action<int> onClickMemberSortButton)
    {
        TailCall(Unresolved);
    }

    public void RegisterCallbackOnSwitchSortOrder(Action<SortOrderBy> onSwitchSortOrderBy)
    {
        TailCall(Unresolved);
    }

    public void UpdateDisplay(SortFilterDisplayStatus displayStatus)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        if (x0 == 0) goto B21;
        UIPartsFilterButton.SetDisplayEnableFilter(/* … */);
        if (x0 == 0) goto B21;
        UIPartsFilterButton.Show(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;

    B24:
        if (x21 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;

    B26:
        if (x0 == 0) goto B21;
        UIPartsSortOrder.SetSortOrder(/* … */);
        if (x0 == 0) goto B21;
        TailCall(Sekai.UIPartsSortOrder.Show);

    B27:
        if (x0 == 0) goto B21;
        UIPartsFilterButton.Hide(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B24;

    B4:
        if (x21 == 0) goto B21;
        if (x0 == 0) goto B21;
        TMPro.TMP_Dropdown.ClearOptions(/* … */);
        if (x0 == 0) goto B21;
        TMPro.TMP_Dropdown.AddOptions(/* … */);
        if (x0 == 0) goto B21;
        TMPro.TMP_Dropdown.SetValueWithoutNotify(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B26;

    B19:
        if (x0 == 0) goto B21;
        TailCall(Sekai.UIPartsSortOrder.Hide);

    B21:
        UnresolvedCall();
    }

    public void UpdateSortTypeCandidates(List<string> candidates, int selectedIndex)
    {
        if (x21 == 0) goto B5;
        if (x0 == 0) goto B5;
        TMPro.TMP_Dropdown.ClearOptions(/* … */);
        if (x0 == 0) goto B5;
        TMPro.TMP_Dropdown.AddOptions(/* … */);
        if (x0 == 0) goto B5;
        TailCall(TMPro.TMP_Dropdown.SetValueWithoutNotify);

    B5:
        UnresolvedCall();
    }

}
