// Sekai.CostumeShopSortFilterController
namespace Sekai;

class CostumeShopSortFilterController
{
    public CostumeShopSortFilterController()
    {
        TailCall(System.Object..ctor);
    }

    public List<CostumeShopCell.ViewData> FilterCostumes(List<CostumeShopCell.ViewData> targetCostumes, ScreenLayerCostumeShop.FilterType filterType)
    {
        // Generated implementations: 3, 164 bytes total.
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

    B2:
        // cmp w20, #3
        if (ArmCondition.HI) goto B7;
        TailJumpIndirect(x10);
        if (w8 == 0) goto B21;
        if (x20 != 0) goto B38;
        goto B22;

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B9:
        if (w8 == 0) goto B27;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        return Result();
        if (w8 == 0) goto B29;
        if (x20 != 0) goto B38;
        goto B30;
        if (w8 == 0) goto B33;
        if (x20 != 0) goto B38;
        goto B34;

    B21:
        UnresolvedCall();
        if (x20 != 0) goto B38;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B37;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B29:
        UnresolvedCall();
        if (x20 != 0) goto B38;

    B30:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B37;

    B33:
        UnresolvedCall();
        if (x20 != 0) goto B38;

    B34:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B37:
        UnresolvedCall();

    B38:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    private List<CostumeShopCell.ViewData> SortCostumeById(List<CostumeShopCell.ViewData> maps, SortOrderBy sortOrder)
    {
        // Generated implementations: 4, 312 bytes total.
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

    B2:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B7;
        if (w20 != 0) goto B10;
        if (w8 == 0) goto B18;
        if (x20 != 0) goto B22;
        goto B19;

    B7:
        if (w8 == 0) goto B25;
        if (x20 != 0) goto B29;
        goto B26;

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B12:
        if (w8 == 0) goto B34;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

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
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B36;
        if (x20 != 0) goto B40;
        goto B37;

    B25:
        UnresolvedCall();
        if (x20 != 0) goto B29;

    B26:
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B41;
        if (x20 != 0) goto B45;
        goto B42;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B36:
        UnresolvedCall();
        if (x20 != 0) goto B40;

    B37:
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B40:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B46;

    B41:
        UnresolvedCall();
        if (x20 != 0) goto B45;

    B42:
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B45:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B46:
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    private List<CostumeShopCell.ViewData> SortCostumeByObtainedAt(List<CostumeShopCell.ViewData> maps, SortOrderBy sortOrder)
    {
        // Generated implementations: 6, 360 bytes total.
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

    B2:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B7;
        if (w20 != 0) goto B10;
        if (w8 == 0) goto B18;
        if (x20 != 0) goto B22;
        goto B19;

    B7:
        if (w8 == 0) goto B25;
        if (x20 != 0) goto B29;
        goto B26;

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B12:
        if (w8 == 0) goto B34;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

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
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B36;
        if (x20 != 0) goto B40;
        goto B37;

    B25:
        UnresolvedCall();
        if (x20 != 0) goto B29;

    B26:
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B43;
        if (x20 != 0) goto B47;
        goto B44;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B36:
        UnresolvedCall();
        if (x20 != 0) goto B40;

    B37:
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B40:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B50;
        if (x20 != 0) goto B54;
        goto B51;

    B43:
        UnresolvedCall();
        if (x20 != 0) goto B47;

    B44:
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B47:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B55;
        if (x20 != 0) goto B59;
        goto B56;

    B50:
        UnresolvedCall();
        if (x20 != 0) goto B54;

    B51:
        if (w9 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B54:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B60;

    B55:
        UnresolvedCall();
        if (x20 != 0) goto B59;

    B56:
        if (w9 != 0) goto B58;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B59:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B60:
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    private List<CostumeShopCell.ViewData> SortCostumeByRarity(List<CostumeShopCell.ViewData> maps, SortOrderBy sortOrder)
    {
        // Generated implementations: 6, 384 bytes total.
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

    B2:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B7;
        if (w20 != 0) goto B10;
        if (w8 == 0) goto B18;
        if (x20 != 0) goto B22;
        goto B19;

    B7:
        if (w8 == 0) goto B25;
        if (x20 != 0) goto B29;
        goto B26;

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B12:
        if (w8 == 0) goto B34;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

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
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B36;
        if (x20 != 0) goto B40;
        goto B37;

    B25:
        UnresolvedCall();
        if (x20 != 0) goto B29;

    B26:
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B43;
        if (x20 != 0) goto B47;
        goto B44;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B36:
        UnresolvedCall();
        if (x20 != 0) goto B40;

    B37:
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B40:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B50;
        if (x20 != 0) goto B54;
        goto B51;

    B43:
        UnresolvedCall();
        if (x20 != 0) goto B47;

    B44:
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B47:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B55;
        if (x20 != 0) goto B59;
        goto B56;

    B50:
        UnresolvedCall();
        if (x20 != 0) goto B54;

    B51:
        if (w9 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B54:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B60;

    B55:
        UnresolvedCall();
        if (x20 != 0) goto B59;

    B56:
        if (w9 != 0) goto B58;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B59:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B60:
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    public List<CostumeShopCell.ViewData> SortCostumes(List<CostumeShopCell.ViewData> targetCostumes, CostumeSelectSortDropdown.CostumeSortKey sortKey, SortOrderBy sortOrder)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #2
        if (ArmCondition.EQ) goto B6;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B7;
        if (w21 != 0) goto B8;
        TailCall(Sekai.CostumeShopSortFilterController.SortCostumeById);

    B6:
        TailCall(Sekai.CostumeShopSortFilterController.SortCostumeByRarity);

    B7:
        TailCall(Sekai.CostumeShopSortFilterController.SortCostumeByObtainedAt);

    B8:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        CostumeShopSortFilterController.SortCostumeById(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;
    }

}
