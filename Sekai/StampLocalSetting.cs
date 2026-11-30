// Sekai.StampLocalSetting
namespace Sekai;

class StampLocalSetting
{
    public StampLocalSetting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        StampUtility.GetAllFilteringIds(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void Set(StampUtility.StampViewPage viewPage, int[] filteringCharacterIds, bool isOtherChecked, StampUtility.StampSortMode sortMode, SortOrderBy sortOrder)
    {
        UnresolvedCall();
        return;
    }

    public int[] get_FilteringCharacterIds()
    {
        return Result();
    }

    public bool get_IsOtherChecked()
    {
        return Result();
    }

    public StampUtility.StampSortMode get_SortMode()
    {
        return Result();
    }

    public SortOrderBy get_SortOrder()
    {
        return Result();
    }

    public StampUtility.StampViewPage get_ViewPage()
    {
        return Result();
    }

    public void set_FilteringCharacterIds(int[] value)
    {
        TailCall(Unresolved);
    }

    public void set_IsOtherChecked(bool value)
    {
        return;
    }

    public void set_SortMode(StampUtility.StampSortMode value)
    {
        return;
    }

    public void set_SortOrder(SortOrderBy value)
    {
        return;
    }

    public void set_ViewPage(StampUtility.StampViewPage value)
    {
        return;
    }

}
