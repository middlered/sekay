// Sekai.Mysekai.MysekaiWeatherUtility
namespace Sekai.Mysekai;

class MysekaiWeatherUtility
{
    public static List<MysekaiPhenomenaSchedule> GetOrderWeatherList()
    {
        // Generated implementations: 1, 124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B10:
        UnresolvedCall();
    }

    public static TimeSpan GetTimeSpan(int hour)
    {
        CallConstructor<System.TimeSpan>(/* … */);
        return Result();
    }

    public static bool IsInRefreshTime(TimeSpan startTime, TimeSpan endTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = System.DateTime.TimeOfDay;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = System.TimeSpan.Hours;
        if ((w0 & (1UL << 31)) != 0) goto B13;
        if (w8 == 0) goto B16;
        _ = System.TimeSpan.Hours;
        // cmp w0, #4
        if (ArmCondition.LE) goto B17;

    B13:
        if (w8 == 0) goto B20;

    B14:
        System.TimeSpan.op_LessThanOrEqual(/* … */);
        if (w0 != 0) goto B21;

    B15:
        return Result();

    B16:
        UnresolvedCall();
        _ = System.TimeSpan.Hours;
        // cmp w0, #4
        if (ArmCondition.GT) goto B13;

    B17:
        CallConstructor<System.TimeSpan>(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        System.TimeSpan.Add(/* … */);
        if (w8 != 0) goto B14;

    B20:
        UnresolvedCall();
        System.TimeSpan.op_LessThanOrEqual(/* … */);
        if (w0 == 0) goto B15;

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        System.TimeSpan.op_LessThan(/* … */);
        return Result();

    B24:
        UnresolvedCall();
    }

}
