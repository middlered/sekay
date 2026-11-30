// Sekai.Mysekai.MysekaiBGMSelectSortFilterDataModel
namespace Sekai.Mysekai;

class MysekaiBGMSelectSortFilterDataModel
{
    public MysekaiBGMSelectSortFilterDataModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void SetFreeWordFilterSetting(string freeWordFilterSetting)
    {
        TailCall(Unresolved);
    }

    public void SetSortType(MysekaiBGMSelectSortType sortType)
    {
        return;
    }

    public void SetTabType(MysekaiBGMSelectTabType tabType)
    {
        return;
    }

    public string get_FreeWordFilterSetting()
    {
        return Result();
    }

    public bool get_IsSettingFreeWord()
    {
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

    public MysekaiBGMSelectSortType get_SortType()
    {
        return Result();
    }

    public MysekaiBGMSelectTabType get_TabType()
    {
        return Result();
    }

    private void set_FreeWordFilterSetting(string value)
    {
        TailCall(Unresolved);
    }

    private void set_SortType(MysekaiBGMSelectSortType value)
    {
        return;
    }

    private void set_TabType(MysekaiBGMSelectTabType value)
    {
        return;
    }

}
