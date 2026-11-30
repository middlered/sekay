// Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopViewData
namespace Sekai.Mysekai.MysekaiHousingCompetition.BackNumber;

class BackNumberTopViewData
{
    public BackNumberTopViewData(AssetBundleLoader assetBundleLoader, int selectedYearIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B4:
        if (w8 == 0) goto B13;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopPageData.CreateEmpty(/* … */);
        UnresolvedCall();
        return Result();

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B13:
        UnresolvedCall();
        goto B5;

    B14:
        UnresolvedCall();
    }

    public BackNumberTopCellData[] GetCellDataArrayCurrentPage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w1 & (1UL << 31)) != 0) goto B7;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        // cmp w1, w8
        if (ArmCondition.GE) goto B7;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopPageData.GetCellDataArray);

    B7:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B9:
        if (w8 == 0) goto B14;

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B11:
        return Result();

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B15:
        UnresolvedCall();
        return Result();

    B16:
        UnresolvedCall();
    }

    public string GetMessage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (w8 == 0) goto B6;
        return Result();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(Sekai.WordingManager.Get);

    B9:
        UnresolvedCall();
    }

    public bool IsValidPageIndex(int pageIndex)
    {
        if ((w1 & (1UL << 31)) != 0) goto B4;
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        // cmp w8, w1
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public void ResetCurrentPageIndex()
    {
        return;
    }

    public void SetCurrentPageIndex(int pageIndex)
    {
        if ((w1 & (1UL << 31)) != 0) goto B5;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        // cmp w8, w1
        if (ArmCondition.LE) goto B5;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void SetPageData(BackNumberTopPageData value)
    {
        TailCall(Unresolved);
    }

    public void SetSelectedYearIndex(int value)
    {
        return;
    }

    public void SetYearTabViewDataArray(UIPartsSelectorCell.ViewData[] value)
    {
        TailCall(Unresolved);
    }

    public int get_CurrentPage()
    {
        return Result();
    }

    public int get_CurrentPageIndex()
    {
        return Result();
    }

    public bool get_HasMultiPage()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        // cmp w8, #1
        return Result();

    B3:
        UnresolvedCall();
    }

    public BackNumberTopPageData get_PageData()
    {
        return Result();
    }

    public PageHeaderViewData get_PageHeaderViewData()
    {
        return Result();
    }

    public int get_SelectedYearIndex()
    {
        return Result();
    }

    public int get_TotalPageCount()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public UIPartsSelectorCell.ViewData[] get_YearTabViewDataArray()
    {
        return Result();
    }

    private void set_CurrentPageIndex(int value)
    {
        return;
    }

    private void set_PageData(BackNumberTopPageData value)
    {
        TailCall(Unresolved);
    }

    private void set_PageHeaderViewData(PageHeaderViewData value)
    {
        TailCall(Unresolved);
    }

    private void set_SelectedYearIndex(int value)
    {
        return;
    }

    private void set_YearTabViewDataArray(UIPartsSelectorCell.ViewData[] value)
    {
        TailCall(Unresolved);
    }

}
