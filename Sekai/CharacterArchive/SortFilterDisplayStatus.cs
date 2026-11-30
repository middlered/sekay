// Sekai.CharacterArchive.SortFilterDisplayStatus
namespace Sekai.CharacterArchive;

class SortFilterDisplayStatus
{
    public SortFilterDisplayStatus(bool shouldShowFilter, bool enabledFilter, bool shouldShowSortTypeDropdown, int sortTypeDropdownIndex, List<string> sortTypeCandidates, bool shouldShowSortOrder, SortOrderBy sortOrder)
    {
        UnresolvedCall();
        return Result();
    }

    public SortFilterDisplayStatus(bool shouldShowFilter, bool shouldMemberSortDropdown, bool shouldShowSortOrder)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void SetEnabledFiler(bool enabledFilter)
    {
        return;
    }

    public void SetSortOrder(SortOrderBy sortOrder)
    {
        return;
    }

    public void SetSortTypeCandidates(List<string> candidates, int selectedIndex)
    {
        UnresolvedCall();
        return;
    }

    public void SetSortTypeDropdownIndex(int index)
    {
        return;
    }

    public bool get_EnabledFilter()
    {
        return Result();
    }

    public bool get_ShouldShowFilter()
    {
        return Result();
    }

    public bool get_ShouldShowSortOrder()
    {
        return Result();
    }

    public bool get_ShouldShowSortTypeDropdown()
    {
        return Result();
    }

    public SortOrderBy get_SortOrder()
    {
        return Result();
    }

    public List<string> get_SortTypeCandidates()
    {
        return Result();
    }

    public int get_SortTypeDropdownIndex()
    {
        return Result();
    }

    private void set_EnabledFilter(bool value)
    {
        return;
    }

    private void set_ShouldShowFilter(bool value)
    {
        return;
    }

    private void set_ShouldShowSortOrder(bool value)
    {
        return;
    }

    private void set_ShouldShowSortTypeDropdown(bool value)
    {
        return;
    }

    private void set_SortOrder(SortOrderBy value)
    {
        return;
    }

    private void set_SortTypeCandidates(List<string> value)
    {
        TailCall(Unresolved);
    }

    private void set_SortTypeDropdownIndex(int value)
    {
        return;
    }

}
