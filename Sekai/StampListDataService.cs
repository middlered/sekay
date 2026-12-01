// Sekai.StampListDataService
namespace Sekai;

class StampListDataService
{
    public StampListDataService()
    {
        TailCall(System.Object..ctor);
    }

    private IReadOnlyList<UserStamp> CollectCheerfulUserStamp()
    {
        // Generated implementations: 2, 160 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x19 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterStampCheerfulCarnival(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x20 != 0) goto B13;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B14:
        UnresolvedCall();
    }

    public IReadOnlyList<UserStamp> CollectUserCharacterStamps(MasterStampModel[] stampModels, int[] filteringCharacterIds, bool isOtherChecked, StampUtility.StampSortMode currentSortMode, SortOrderBy currentOrder)
    {
        // Generated implementations: 3, 768 bytes total.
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
        if (x24 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        UserDataManager.GetStamps(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.StampUtility.SortAndOrderStampList);

    B7:
        UnresolvedCall();
    }

    public IReadOnlyList<UserStamp> CollectUserTextStamps(MasterStampModel[] stampModels, StampUtility.StampSortMode currentSortMode, SortOrderBy currentOrder, bool needsCheerfulLiveStamp)
    {
        // Generated implementations: 3, 448 bytes total.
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
        if (x22 == 0) goto B22;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        UserDataManager.GetStamps(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x24 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        StampUtility.SortAndOrderStampList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w27 == 0) goto B21;
        StampListDataService.CollectCheerfulUserStamp(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w19 == 0) goto B19;
        // cmp w19, #1
        if (ArmCondition.NE) goto B21;
        if (x20 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Reverse(/* … */);
        if (x21 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B21;

    B19:
        if (x21 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.InsertRange(/* … */);

    B21:
        return Result();

    B22:
        UnresolvedCall();
    }

    public IReadOnlyList<UserStamp> CollectValidUserFavoriteStamps(int tabNum)
    {
        // Generated implementations: 1, 12 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        StampUtility.GetUserFavoriteStampIdList(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    public void SetupFavoriteStampTabsName(List<UIPartsSelectorCell> selectorCellList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        UserDataManager.GetFavoriteStampTabs(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B25;
        // cmp w8, #1
        if (x21 == 0) goto B20;
        if (ArmCondition.LT) goto B24;

    B9:
        if (x8 == 0) goto B13;
        // cmp x22, w8, uxtw
        if (ArmCondition.HS) goto B26;
        if (x8 == 0) goto B25;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B13:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        goto B17;

    B14:
        // cmp x22, x8
        if (ArmCondition.HS) goto B26;
        if (x8 == 0) goto B25;

    B17:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B25;
        UI.UIPartsSelectorCellBase<object>.SetText(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B9;
        goto B24;

    B20:
        if (ArmCondition.LT) goto B24;

    B22:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B25;
        UI.UIPartsSelectorCellBase<object>.SetText(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B22;

    B24:
        return;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    public List<StampCell.ViewData> SortAllStamps(List<StampCell.ViewData> list, StampUtility.StampSortMode currentSortMode, SortOrderBy currentOrder)
    {
        if ((w8 & (1UL << 0)) != 0) goto B81;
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
        UnresolvedCall();
        UnresolvedCall();

    B81:
        UnresolvedCall();
        System.Enum.Equals(/* … */);
        if (w0 == 0) goto B83;
        UnresolvedCall();
        System.Enum.Equals(/* … */);
        if (w8 == 0) goto B11;
        if (w9 == 0) goto B17;
        if (x20 != 0) goto B21;
        goto B18;

    B83:
        UnresolvedCall();
        System.Enum.Equals(/* … */);
        if (w8 == 0) goto B14;
        if (w9 == 0) goto B24;
        if (x20 != 0) goto B28;
        goto B25;

    B11:
        if (w9 == 0) goto B31;
        if (x20 != 0) goto B35;
        goto B32;

    B14:
        if (w9 == 0) goto B38;
        if (x20 != 0) goto B42;
        goto B39;

    B17:
        UnresolvedCall();
        if (x20 != 0) goto B21;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B45;
        if (x20 != 0) goto B72;
        goto B46;

    B24:
        UnresolvedCall();
        if (x20 != 0) goto B28;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B49;
        if (x20 != 0) goto B53;
        goto B50;

    B31:
        UnresolvedCall();
        if (x20 != 0) goto B35;

    B32:
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B35:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B56;
        if (x20 != 0) goto B78;
        goto B57;

    B38:
        UnresolvedCall();
        if (x20 != 0) goto B42;

    B39:
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B42:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B60;
        if (x20 != 0) goto B64;
        goto B61;

    B45:
        UnresolvedCall();
        if (x20 != 0) goto B72;

    B46:
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B71;

    B49:
        UnresolvedCall();
        if (x20 != 0) goto B53;

    B50:
        if (w9 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B53:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B67;
        if (x20 != 0) goto B72;
        goto B68;

    B56:
        UnresolvedCall();
        if (x20 != 0) goto B78;

    B57:
        if (w9 != 0) goto B59;
        UnresolvedCall();

    B59:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B77;

    B60:
        UnresolvedCall();
        if (x20 != 0) goto B64;

    B61:
        if (w9 != 0) goto B63;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B64:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B73;
        if (x20 != 0) goto B78;
        goto B74;

    B67:
        UnresolvedCall();
        if (x20 != 0) goto B72;

    B68:
        if (w9 != 0) goto B70;
        UnresolvedCall();

    B70:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B71:
        UnresolvedCall();

    B72:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B84;

    B73:
        UnresolvedCall();
        if (x20 != 0) goto B78;

    B74:
        if (w9 != 0) goto B76;
        UnresolvedCall();

    B76:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B77:
        UnresolvedCall();

    B78:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B84:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public List<StampSettingCell.ViewData> SortAllStamps(List<StampSettingCell.ViewData> list, StampUtility.StampSortMode currentSortMode, SortOrderBy currentOrder)
    {
        if ((w8 & (1UL << 0)) != 0) goto B53;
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

    B53:
        UnresolvedCall();
        System.Enum.Equals(/* … */);
        if (w0 == 0) goto B55;
        UnresolvedCall();
        System.Enum.Equals(/* … */);
        if (w8 == 0) goto B11;
        if (w9 == 0) goto B17;
        if (x20 != 0) goto B21;
        goto B18;

    B55:
        UnresolvedCall();
        System.Enum.Equals(/* … */);
        if (w8 == 0) goto B14;
        if (w9 == 0) goto B22;
        if (x20 != 0) goto B26;
        goto B23;

    B11:
        if (w9 == 0) goto B29;
        if (x20 != 0) goto B33;
        goto B30;

    B14:
        if (w9 == 0) goto B34;
        if (x20 != 0) goto B38;
        goto B35;

    B17:
        UnresolvedCall();
        if (x20 != 0) goto B21;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B56;

    B22:
        UnresolvedCall();
        if (x20 != 0) goto B26;

    B23:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B41;
        if (x20 != 0) goto B45;
        goto B42;

    B29:
        UnresolvedCall();
        if (x20 != 0) goto B33;

    B30:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B33:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B56;

    B34:
        UnresolvedCall();
        if (x20 != 0) goto B38;

    B35:
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B46;
        if (x20 != 0) goto B50;
        goto B47;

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
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B56;

    B46:
        UnresolvedCall();
        if (x20 != 0) goto B50;

    B47:
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B50:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B56:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    // Generated implementations without a unique parent method: 16.
}
