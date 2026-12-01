// Sekai.MaterialExchangeUtility
namespace Sekai;

class MaterialExchangeUtility
{
    public static List<MasterMaterialExchangeSummary> GetAlivableExchangeSummries()
    {
        // Generated implementations: 1, 396 bytes total.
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

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterMaterialExchangeSummaries(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B7;
        if (x20 == 0) goto B8;

    B5:
        if (x19 == 0) goto B11;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        return Result();

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B6;

    B11:
        UnresolvedCall();
    }

    public static DateTime GetEndAtTime(MasterMaterialExchangeSummary summary)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        MaterialExchangeUtility.GetEndAtTimeStamp(/* … */);
        if (w9 == 0) goto B9;

    B7:
        TailCall(Sekai.TimeUtility.TimestampToDateTime);

    B8:
        UnresolvedCall();
        MaterialExchangeUtility.GetEndAtTimeStamp(/* … */);
        if (w9 != 0) goto B7;

    B9:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.TimestampToDateTime);
    }

    public static long GetEndAtTimeStamp(MasterMaterialExchangeSummary summary)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        _ = MasterMaterialExchangeSummary.ExchangeType;
        if (w0 == 0) goto B22;
        _ = MasterMaterialExchangeSummary.ExchangeType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = UserTutorial.TutorialStatus;
        // cmp w0, #0xb
        if (ArmCondition.NE) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (w9 == 0) goto B23;
        TimeUtility.HourToTimestamp(/* … */);
        return Result();

    B21:
        return Result();

    B22:
        return Result();

    B23:
        UnresolvedCall();
        TimeUtility.HourToTimestamp(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    public static int GetExchangeItemNum(MasterMaterialExchangeSummary.Category category)
    {
        // Generated implementations: 2, 440 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterMaterialExchangeSummaries(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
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
        TailCall(System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    public static int GetHasUserCostFrom(MasterMaterialExchangeSummary summary, bool checkTime = true)
    {
        MaterialExchangeUtility.GetHasUserMaterialFrom(/* … */);
        if (x0 == 0) goto B2;

    B2:
        return Result();
    }

    public static int GetHasUserCostFrom(int summaryId, bool checkTime = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterMaterialExchangeSummary(/* … */);
        MaterialExchangeUtility.GetHasUserMaterialFrom(/* … */);
        if (x0 == 0) goto B5;

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static UserMaterial GetHasUserMaterialFrom(MasterMaterialExchangeSummary summary, bool checkTime = true)
    {
        // Generated implementations: 1, 340 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public static DateTime GetStartAtTime(MasterMaterialExchangeSummary summary)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        MaterialExchangeUtility.GetStartAtTimeStamp(/* … */);
        if (w9 == 0) goto B9;

    B7:
        TailCall(Sekai.TimeUtility.TimestampToDateTime);

    B8:
        UnresolvedCall();
        MaterialExchangeUtility.GetStartAtTimeStamp(/* … */);
        if (w9 != 0) goto B7;

    B9:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.TimestampToDateTime);
    }

    public static long GetStartAtTimeStamp(MasterMaterialExchangeSummary summary)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        _ = MasterMaterialExchangeSummary.ExchangeType;
        if (w0 == 0) goto B10;
        _ = MasterMaterialExchangeSummary.ExchangeType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UserTutorial.TutorialStatus;
        // cmp w0, #0xb
        if (ArmCondition.NE) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x19 == 0) goto B13;

    B10:
        return Result();

    B11:
        return Result();

    B13:
        UnresolvedCall();
    }

    private static bool IsWithinAvailableTime(MasterMaterialExchangeSummary summary)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        // cmp x20, #1
        if (ArmCondition.LT) goto B7;
        if (w8 == 0) goto B10;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B13;

    B7:
        if (w8 == 0) goto B12;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 != 0) goto B13;

    B9:
        return Result();

    B10:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B11:
        return Result();

    B12:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B9;

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public static void SaveShowPreTimeLimit(MasterMaterialExchangeSummary summary)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B7;
        if (w8 == 0) goto B8;

    B5:
        TimeUtility.GetCurrentTime(/* … */);
        if (x20 != 0) goto B9;
        goto B20;

    B7:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        TimeUtility.GetCurrentTime(/* … */);
        if (x20 == 0) goto B20;

    B9:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w8 == 0) goto B15;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = System.DateTime.Ticks;
        if (x21 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B23;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = System.DateTime.Ticks;
        if (x21 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B23:
        ApplicationLocalSettings.SaveToStorage(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    public static bool ShouldShowPreTimeLimit(MasterMaterialExchangeSummary summary)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B25;
        if (x0 == 0) goto B7;
        if (x19 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B8;
        goto B9;

    B7:
        goto B9;

    B8:

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CallConstructor<System.DateTime>(/* … */);
        if (w8 == 0) goto B14;
        TimeUtility.GetCurrentTime(/* … */);
        // cmp x8, #1
        if (ArmCondition.GE) goto B15;
        goto B24;

    B14:
        UnresolvedCall();
        TimeUtility.GetCurrentTime(/* … */);
        // cmp x8, #1
        if (ArmCondition.LT) goto B24;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = System.DateTime.Year;
        _ = System.DateTime.Year;
        // cmp w19, w0
        if (ArmCondition.NE) goto B24;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = System.DateTime.Month;
        _ = System.DateTime.Month;
        // cmp w19, w0
        if (ArmCondition.NE) goto B24;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = System.DateTime.Day;
        _ = System.DateTime.Day;
        // cmp w19, w0
        return Result();

    B24:
        return Result();

    B25:
        UnresolvedCall();
    }

    public static bool TryGetMaterialExchangeSummaryWithInCurrentTime(int summaryId, out MasterMaterialExchangeSummary summary)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterMaterialExchangeSummary(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        // cmp x20, #1
        if (ArmCondition.LT) goto B10;
        if (w8 == 0) goto B13;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        goto B16;

    B8:

    B9:
        return Result();

    B10:
        if (w8 == 0) goto B15;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B9;
        goto B16;

    B13:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B14:
        return Result();

    B15:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B9;

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

}
