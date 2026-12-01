// Sekai.StampUtility
namespace Sekai;

class StampUtility
{
    static StampUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public static List<UserStamp> AddUserStampHistory(List<UserStamp> userStampHistoryList, int id)
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B2:
        StampUtility.VerifyStampHistoryAddition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        UserDataManager.GetStamp(/* … */);
        if (x0 == 0) goto B20;
        if (x19 == 0) goto B25;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);
        if (w8 == 0) goto B43;
        if (x1 != 0) goto B45;
        goto B32;

    B9:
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
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        StampUtility.VerifyStampHistoryAddition(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B11:
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B13:
        if (w8 == 0) goto B42;

    B40:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        CP.LogUtility.LogError(/* … */);

    B19:
        return Result();

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B40;

    B42:
        UnresolvedCall();
        goto B40;

    B20:
        UnresolvedCall();
        CallConstructor<UserStamp>(/* … */);
        if (x21 == 0) goto B38;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (x19 != 0) goto B6;

    B25:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B38;
        UnresolvedCall();
        return Result();

    B43:
        UnresolvedCall();
        if (x1 != 0) goto B45;

    B32:
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B45:
        CP.IEnumerableExtensions.Distinct<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B38;
        // cmp w8, #0x15
        if (ArmCondition.LT) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        return Result();

    B38:
        UnresolvedCall();
    }

    public static void AddUserStampUseHistory(int id)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w8 == 0) goto B12;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B17;
        return;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<UserStampUseHistory>(/* … */);
        if (x21 == 0) goto B17;
        if (x20 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public static void ClearUserStampUseHistory()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static int[] GetAllFilteringIds()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CharacterUtility.GetAllCharacterIds(/* … */);
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B4:
        UnresolvedCall();
    }

    public static List<int> GetUserFavoriteStampIdList(int tabNum)
    {
        // Generated implementations: 1, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<StampUtility.<>c__DisplayClass10_0>(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        UserDataManager.GetFavoriteStamps(/* … */);
        if (x21 == 0) goto B14;
        goto B19;

    B6:

    B7:
        UnresolvedCall();
        // cmp w8, #0x14
        if (ArmCondition.GE) goto B20;

    B19:
        if (x22 != 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B6;
        goto B7;

    B20:
        return Result();

    B13:
        UnresolvedCall();

    B14:
        if (x21 != 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
    }

    public static List<UserStampUseHistory> GetUserStampUseHistory()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B9;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B8;

    B9:
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    private static int MatrixChange(int num)
    {
        // cmp w0, #9
        return Result();
    }

    public static List<UserStamp> SortAndOrderStampList(StampUtility.StampSortMode currentSortMode, SortOrderBy currentOrder, List<UserStamp> userStampList)
    {
        // Generated implementations: 6, 512 bytes total.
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

    B2:
        if (w21 == 0) goto B20;
        // cmp w21, #1
        if (ArmCondition.NE) goto B19;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B31;
        if (w20 != 0) goto B19;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x20 != 0) goto B12;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        if (x19 != 0) goto B18;
        if (w9 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B49;

    B19:
        return Result();

    B20:
        if (w20 == 0) goto B24;
        if (w8 == 0) goto B44;
        if (x20 != 0) goto B48;
        goto B45;

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x20 != 0) goto B30;
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B49;

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x20 != 0) goto B37;
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B37:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        if (x20 != 0) goto B43;
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B43:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B49;

    B44:
        UnresolvedCall();
        if (x20 != 0) goto B48;

    B45:
        if (w9 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B48:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B49:
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    private static bool VerifyStampHistoryAddition(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        UserDataManager.GetStamp(/* … */);
        UnresolvedCall();
        CallConstructor<MasterStampModel>(/* … */);
        if (x21 == 0) goto B5;
        return Result();

    B5:
        if (x20 == 0) goto B10;
        _ = MasterStampModel.IsExist;
        if (w0 == 0) goto B9;
        _ = MasterStampModel.IsCheerfulCarnivalMessage;
        if ((w0 & (1UL << 0)) == 0) goto B9;
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

}
