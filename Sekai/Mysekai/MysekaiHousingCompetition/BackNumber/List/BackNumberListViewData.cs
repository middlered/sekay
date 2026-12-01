// Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListViewData
namespace Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List;

class BackNumberListViewData
{
    public BackNumberListViewData(AssetBundleLoader assetBundleLoader)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingCompetition.BackNumber.PageHeaderViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public CellViewData[] GetCellViewDataArrayCurrentPage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B7:
        if (w8 == 0) goto B20;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B14:
        if (w8 == 0) goto B24;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B26:
        UnresolvedCall();
    }

    public bool IsTopPage()
    {
        // cmp w8, #0
        return Result();
    }

    public bool IsValidPageIndex(int pageIndex)
    {
        if ((w1 & (1UL << 31)) != 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B6;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, w19
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public T LoadResource<T>(string name)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        UnresolvedCall();
        TailJumpIndirect(x3);

    B4:
        UnresolvedCall();
    }

    public void Refresh(Color themeColor, string theme, Dictionary<int, CellViewData[]> pageDataDictionary)
    {
        // Generated implementations: 1, 8 bytes total.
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

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B22;
        if (x21 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B65;

    B5:
        if (w8 == 0) goto B63;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.GetFormat(/* … */);
        if (x22 == 0) goto B22;
        Mysekai.MysekaiHousingCompetition.BackNumber.PageHeaderViewData.SetTitle(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B22;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 == 0) goto B80;
        if (x20 == 0) goto B81;

    B12:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B22;

    B77:
        if (x9 == 0) goto B78;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B83;
        if (ArmCondition.NE) goto B15;

    B78:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B25;
        goto B59;

    B80:
        UnresolvedCall();
        if (x20 != 0) goto B12;

    B81:
        if (w9 != 0) goto B82;
        UnresolvedCall();

    B82:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B77;

    B22:
        UnresolvedCall();

    B83:
        CallIndirect(x9);
        if (x0 == 0) goto B59;

    B25:
        goto B27;

    B26:
        if (x20 == 0) goto B59;

    B27:
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x20 == 0) goto B61;
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);
        if (x0 == 0) goto B60;
        if (x0 == 0) goto B44;
        UnresolvedCall();

    B44:
        if (x0 == 0) goto B26;
        UnresolvedCall();
        goto B26;

    B46:
        if (x21 == 0) goto B54;

    B47:
        if (x9 == 0) goto B51;

    B49:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B49;

    B51:
        UnresolvedCall();
        goto B53;

    B52:

    B53:
        CallIndirect(x8);

    B54:
        if (x20 != 0) goto B64;
        // cmp w22, #5
        if (ArmCondition.EQ) goto B57;
        if (w22 != 0) goto B58;

    B57:

    B58:
        return;

    B59:
        UnresolvedCall();
        goto B62;

    B60:
        UnresolvedCall();
        goto B62;

    B61:
        UnresolvedCall();

    B62:

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();
        UnresolvedCall();
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;

    B84:
        // cmp w1, #1
        if (ArmCondition.NE) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B47;
        goto B54;

    B86:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ResetCurrentPageIndex()
    {
        return;
    }

    public void SetCurrentPageIndex(int pageIndex)
    {
        if ((w1 & (1UL << 31)) != 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B7;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, w19
        if (ArmCondition.LE) goto B6;

    B6:
        return;

    B7:
        UnresolvedCall();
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        return Result();

    B4:
        UnresolvedCall();
    }

    public PageHeaderViewData get_PageHeaderViewData()
    {
        return Result();
    }

    public Color get_ThemeColor()
    {
        return Result();
    }

    public int get_TotalPageCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Count);

    B4:
        UnresolvedCall();
    }

    private void set_CurrentPageIndex(int value)
    {
        return;
    }

    private void set_PageHeaderViewData(PageHeaderViewData value)
    {
        TailCall(Unresolved);
    }

    private void set_ThemeColor(Color value)
    {
        return;
    }

}
