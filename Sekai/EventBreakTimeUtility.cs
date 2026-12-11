// Sekai.EventBreakTimeUtility
namespace Sekai;

class EventBreakTimeUtility
{
    public static float CalcTimeUntilNextDecrease(UserEventBreakTime user, MasterEventBreakTime master, long currentTimeMillis)
    {
        EventBreakTimeUtility.GetReferenceTimeMillis(/* … */);
        if (x20 == 0) goto B3;
        if (x19 == 0) goto B3;
        // fcmp s0, #0.0
        return Result();

    B3:
        UnresolvedCall();
    }

    public static int CalculateDisplayPointFromValues(UserEventBreakTime userBreakTime, MasterEventBreakTime masterBreakTime, long currentTimeMillis)
    {
        if (x20 == 0) goto B6;
        if (x1 == 0) goto B6;
        EventBreakTimeUtility.CalculateRestTimeMillis(/* … */);
        // cmp x0, #0
        if (ArmCondition.LE) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        // fcmp s0, s1

    B6:
        return Result();

    B7:
        return Result();
    }

    public static long CalculateRestTimeMillis(UserEventBreakTime userBreakTime, MasterEventBreakTime masterBreakTime, long currentTimeMillis)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if (x21 == 0) goto B11;
        if (x19 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        EventBreakTimeUtility.GetLatestUpdateTime(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp x8, x9
        if (ArmCondition.LT) goto B17;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp x8, x9

    B17:
        return Result();

    B11:
        return Result();

    B18:
        return Result();
    }

    public static int CalculateUpdatedLocalIncrease(int increaseAmount, int currentLocalBreakTimePointIncrease)
    {
        EventBreakTimeUtility.GetEventBreakTimeData(/* … */);
        if (x0 == 0) goto B4;
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B5;
        // cmp w8, w9

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public static bool CheckCrossedBorder(int pointBefore, int pointAfter)
    {
        EventBreakTimeUtility.GetEventBreakTimeData(/* … */);
        if (x0 == 0) goto B3;
        if (x8 == 0) goto B4;
        // cmp w8, w20
        // ccmp w8, w19, #0, gt

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public static EventBreakTimeUtility.EventBreakTimeData GetEventBreakTimeData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        EventBreakTimeUtility.IsSetEventBreakTimeMaster(/* … */);
        if (w0 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x19 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B15;
        MasterDataManager.GetMasterEventBreakTime(/* … */);
        if (x0 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B19:
        return Result();

    B20:
        return Result();

    B15:
        UnresolvedCall();
    }

    public static Nullable<long> GetLatestUpdateTime(UserEventBreakTime userBreakTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp x8, x9
        if (ArmCondition.LT) goto B21;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp x8, x9
        if (ArmCondition.LT) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp x20, x8
        if (ArmCondition.LE) goto B17;

    B16:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B17:
        return Result();

    B18:
        return Result();
    }

    public static long GetReferenceTimeMillis(UserEventBreakTime userBreakTime, MasterEventBreakTime masterBreakTime, long currentTimeMillis)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B10;
        if (x20 == 0) goto B10;
        EventBreakTimeUtility.GetLatestUpdateTime(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp x8, x9
        if (ArmCondition.LT) goto B10;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B10;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;

    B10:
        return Result();
    }

    public static bool IsBreakTimeOverMaxWithLocal()
    {
        EventBreakTimeUtility.GetEventBreakTimeData(/* … */);
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B8;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B5;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B8;
        Mysekai.HarvestUserDataManager.GetLocalBreakTimePointIncrease(/* … */);

    B5:
        if (x8 == 0) goto B8;
        // cmp w8, w20

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool IsEventBreakPointOverMaxValue()
    {
        EventBreakTimeUtility.GetEventBreakTimeData(/* … */);
        if (x0 == 0) goto B4;
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B5;
        // cmp w9, w8

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public static bool IsEventBreakPointOverMaxValueWithTimeDecrease()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        EventBreakTimeUtility.GetEventBreakTimeData(/* … */);
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B17;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x19 == 0) goto B13;
        if (x20 == 0) goto B13;
        EventBreakTimeUtility.CalculateRestTimeMillis(/* … */);
        // cmp x0, #0
        if (ArmCondition.LE) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        // fcmp s0, s1
        goto B13;

    B12:

    B13:
        // cmp w8, w21

    B23:
        return Result();

    B17:
        UnresolvedCall();
    }

    public static bool IsSetEventBreakTimeMaster()
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (w8 == 0) goto B11;
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x8, x0
        if (ArmCondition.LE) goto B12;

    B8:

    B9:
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x8, x0
        if (ArmCondition.GT) goto B8;

    B12:
        // cmp x0, x8
        return Result();
    }

}
