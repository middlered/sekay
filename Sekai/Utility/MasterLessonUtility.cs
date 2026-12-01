// Sekai.Utility.MasterLessonUtility
namespace Sekai.Utility;

class MasterLessonUtility
{
    public static string GetConfirmationText(Dictionary<int, IEnumerable<MasterLessonCost>> costDictionary, IReadOnlyList<int> selectedCostIds)
    {
        // Generated implementations: 3, 432 bytes total.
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
        if (x20 == 0) goto B135;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B135;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B143;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B143:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B144;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B145;

    B144:
        if ((w9 & (1UL << 0)) != 0) goto B145;

    B15:
        UnresolvedCall();

    B145:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B5;
        if ((w9 & (1UL << 0)) != 0) goto B146;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B147;

    B146:
        if ((w9 & (1UL << 0)) != 0) goto B147;

    B23:
        UnresolvedCall();

    B147:
        UnresolvedCall();
        UnresolvedCall();
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B95;
        _ = MasterLessonCost.ResourceType;
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x19 == 0) goto B97;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B5;

    B27:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B28:
        if (w8 == 0) goto B31;
        if (x21 != 0) goto B35;
        goto B32;

    B31:
        UnresolvedCall();
        if (x21 != 0) goto B35;

    B32:
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B35:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B135;
        if (x9 == 0) goto B149;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B152;
        if (ArmCondition.NE) goto B38;

    B149:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B153;

    B43:
        goto B45;

    B44:
        if (x21 == 0) goto B154;

    B45:
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B77;
        if (x21 == 0) goto B92;
        if (x9 == 0) goto B57;

    B55:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B55;

    B57:
        UnresolvedCall();
        goto B59;

    B58:

    B59:
        CallIndirect(x8);
        if (x0 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B150;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B64;
        goto B65;

    B150:
        if ((w9 & (1UL << 0)) != 0) goto B65;

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B151;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B69;
        goto B70;

    B151:
        if ((w9 & (1UL << 0)) != 0) goto B70;

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B94;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w20, w8
        if (ArmCondition.GE) goto B44;
        if (w8 != 0) goto B76;
        UnresolvedCall();

    B76:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        goto B44;

    B77:
        if (x19 == 0) goto B85;

    B78:
        if (x9 == 0) goto B82;

    B80:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B83;
        if (ArmCondition.NE) goto B80;

    B82:
        UnresolvedCall();
        goto B84;

    B152:
        CallIndirect(x9);
        if (x0 != 0) goto B43;

    B153:

    B154:
        UnresolvedCall();
        goto B98;

    B83:

    B84:
        CallIndirect(x8);

    B85:
        if (x0 != 0) goto B169;
        // cmp w21, #9
        if (ArmCondition.EQ) goto B88;
        if (w21 != 0) goto B91;

    B88:
        if (w8 != 0) goto B90;
        UnresolvedCall();

    B90:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);

    B91:
        return Result();

    B92:
        UnresolvedCall();
        goto B98;

    B93:
        UnresolvedCall();
        goto B98;

    B94:
        UnresolvedCall();
        goto B98;

    B95:
        UnresolvedCall();
        goto B98;

    B97:
        UnresolvedCall();

    B98:

    B135:
        UnresolvedCall();
        goto B131;
        goto B131;
        goto B167;
        goto B131;
        goto B131;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B131;
        goto B131;
        goto B131;
        goto B131;
        goto B131;
        goto B131;
        goto B131;
        goto B131;
        goto B131;
        goto B131;
        goto B131;
        goto B167;
        goto B131;
        goto B167;
        goto B167;
        goto B131;
        goto B131;
        goto B131;

    B131:
        // cmp w1, #1
        if (ArmCondition.NE) goto B166;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 != 0) goto B78;
        goto B85;

    B166:
        UnresolvedCall();
        goto B142;
        goto B167;

    B167:
        // cmp w1, #1
        if (ArmCondition.NE) goto B170;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B28;

    B169:
        UnresolvedCall();

    B170:
        UnresolvedCall();

    B142:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static Dictionary<int, int> GetCostQuantityTable(IReadOnlyList<MasterLessonCost> masterLessonCostList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B55:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B43;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B28;

    B11:
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x20 == 0) goto B40;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (x0 == 0) goto B39;
        if (x19 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x20 != 0) goto B11;

    B28:
        UnresolvedCall();
        goto B42;

    B29:
        if (x21 == 0) goto B37;

    B30:
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);

    B37:
        if (x20 != 0) goto B44;
        return Result();

    B39:
        UnresolvedCall();
        goto B42;

    B40:
        UnresolvedCall();
        goto B42;

    B41:
        UnresolvedCall();

    B42:

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;

    B56:
        // cmp w1, #1
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B30;
        goto B37;

    B58:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static int GetDecrementCostQuantity(IReadOnlyDictionary<int, int> costQuantityTable, int value)
    {
        // Generated implementations: 2, 24 bytes total.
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
        if (x20 == 0) goto B19;
        if (x19 == 0) goto B19;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x1 != 0) goto B24;
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B18;
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    public static int GetIncrementCostQuantity(IReadOnlyDictionary<int, int> costQuantityTable, int value)
    {
        // Generated implementations: 2, 24 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B25;
        if (x19 == 0) goto B25;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x1 != 0) goto B30;
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        goto B24;

    B18:
        System.Linq.Enumerable.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();

    B24:
        return Result();

    B25:
        UnresolvedCall();
    }

    public static int GetMasterLessonCostCount(IReadOnlyDictionary<int, int> costQuantityTable, int value)
    {
        // Generated implementations: 1, 224 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public static IEnumerable<int> GetMasterLessonCostIds(IReadOnlyDictionary<int, int> costQuantityTable, int value)
    {
        // Generated implementations: 2, 420 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x21 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        TailCall(System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    public static int GetMaxCostCount(IReadOnlyDictionary<int, int> costQuantityTable, int value)
    {
        // Generated implementations: 1, 224 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public static int GetNearestCost(IReadOnlyDictionary<int, int> costQuantityTable, int value)
    {
        // Generated implementations: 1, 200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #1
        if (ArmCondition.LT) goto B6;
        if (w8 == 0) goto B7;
        if (x21 != 0) goto B11;
        goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(CP.IEnumerableExtensions.Nearest);
    }

    public static int GetTotalCost(IReadOnlyDictionary<int, int> costQuantityTable, int count)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
