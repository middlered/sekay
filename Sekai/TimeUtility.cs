// Sekai.TimeUtility
namespace Sekai;

class TimeUtility
{
    static TimeUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.DateTime>(/* … */);
        return Result();
    }

    public TimeUtility()
    {
        TailCall(System.Object..ctor);
    }

    public static void AddOnlyDay(ref DateTime dateTime, int days)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.DateTime.AddDays(/* … */);
        _ = System.DateTime.Year;
        _ = System.DateTime.Month;
        if (w8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B6:
        if (w8 == 0) goto B16;

    B7:
        System.DateTime.DaysInMonth(/* … */);
        _ = System.DateTime.Day;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = System.DateTime.Day;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = System.DateTime.Year;
        _ = System.DateTime.Month;
        _ = System.DateTime.Hour;
        _ = System.DateTime.Minute;
        _ = System.DateTime.Second;
        CallConstructor<System.DateTime>(/* … */);
        return;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B16:
        UnresolvedCall();
        goto B7;
    }

    public static void AddOnlyHour(ref DateTime dateTime, int hours)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.DateTime.AddHours(/* … */);
        _ = System.DateTime.Year;
        _ = System.DateTime.Month;
        _ = System.DateTime.Day;
        _ = System.DateTime.Hour;
        _ = System.DateTime.Minute;
        _ = System.DateTime.Second;
        CallConstructor<System.DateTime>(/* … */);
        return;
    }

    public static void AddOnlyMinutes(ref DateTime dateTime, int minutes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.DateTime.AddMinutes(/* … */);
        _ = System.DateTime.Year;
        _ = System.DateTime.Month;
        _ = System.DateTime.Day;
        _ = System.DateTime.Hour;
        _ = System.DateTime.Minute;
        _ = System.DateTime.Second;
        CallConstructor<System.DateTime>(/* … */);
        return;
    }

    public static void AddOnlyMonth(ref DateTime dateTime, int month)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.DateTime.AddMonths(/* … */);
        _ = System.DateTime.Year;
        _ = System.DateTime.Month;
        _ = System.DateTime.Day;
        _ = System.DateTime.Hour;
        _ = System.DateTime.Minute;
        _ = System.DateTime.Second;
        CallConstructor<System.DateTime>(/* … */);
        return;
    }

    public static void AddOnlySeconds(ref DateTime dateTime, int seconds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.DateTime.AddSeconds(/* … */);
        _ = System.DateTime.Year;
        _ = System.DateTime.Month;
        _ = System.DateTime.Day;
        _ = System.DateTime.Hour;
        _ = System.DateTime.Minute;
        _ = System.DateTime.Second;
        CallConstructor<System.DateTime>(/* … */);
        return;
    }

    public static long ConvertDateTimeToToUnixTimeSeconds(DateTime dateTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<System.DateTimeOffset>(/* … */);
        System.DateTimeOffset.ToUnixTimeSeconds(/* … */);
        return Result();
    }

    public static DateTime ConvertMMDDHHtoDateTime(string mmddhh)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.GetCurrentTime(/* … */);
        if (x19 == 0) goto B8;
        System.String.Substring(/* … */);
        System.Int32.TryParse(/* … */);
        System.String.Substring(/* … */);
        System.Int32.TryParse(/* … */);
        System.String.Substring(/* … */);
        System.Int32.TryParse(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = System.DateTime.Year;
        CallConstructor<System.DateTime>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
        goto B25;
        goto B19;
        goto B19;
        goto B19;
        goto B19;
        goto B19;
        goto B19;
        goto B19;
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogException(/* … */);
        CallConstructor<System.DateTime>(/* … */);
        return Result();

    B24:
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static DateTime ConvertYYYYMMDDHHmmssToDateTime(string YYYYMMDDHHmmss)
    {
        if (x0 == 0) goto B2;
        System.String.Substring(/* … */);
        System.Int32.TryParse(/* … */);
        System.String.Substring(/* … */);
        System.Int32.TryParse(/* … */);
        System.String.Substring(/* … */);
        System.Int32.TryParse(/* … */);
        System.String.Substring(/* … */);
        System.Int32.TryParse(/* … */);
        System.String.Substring(/* … */);
        System.Int32.TryParse(/* … */);
        System.String.Substring(/* … */);
        System.Int32.TryParse(/* … */);
        CallConstructor<System.DateTime>(/* … */);
        return Result();

    B2:
        UnresolvedCall();
        goto B22;
        goto B16;
        goto B16;
        goto B16;
        goto B16;
        goto B16;
        goto B16;
        goto B16;
        goto B16;
        goto B16;
        goto B16;
        goto B16;
        goto B16;
        goto B16;

    B16:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogException(/* … */);
        CallConstructor<System.DateTime>(/* … */);
        return Result();

    B21:
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static long DateTimeToTimestamp(DateTime dateTime)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.TimeUtility.DateTimeToUnixTime);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.DateTimeToUnixTime);
    }

    private static long DateTimeToUnixTime(DateTime unixTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.DateTime.ToLocalTime(/* … */);
        System.DateTime.op_Subtraction(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = System.TimeSpan.TotalSeconds;
        // fcmp d0, d1
        return Result();
    }

    public static long ExtractTimestampHour(long timestamp)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        if (w8 == 0) goto B10;

    B4:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B5:
        if (w8 == 0) goto B12;

    B13:
        return Result();

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B12:
        UnresolvedCall();
        goto B13;
    }

    public static long ExtractTimestampMinute(long timestamp)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        goto B4;
    }

    public static long ExtractTimestampSec(long timestamp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public static long ExtractTimestampWeek(long timestamp)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;

    B4:
        TimeUtility.TimestampToDay(/* … */);
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        goto B4;
    }

    public static float GeAvailableTimeRemain(float expireTime, long targetTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.GetCurrentTimestamp(/* … */);
        return Result();
    }

    public static DateTime GetCurrentTime()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;

    B4:
        TailCall(Sekai.TimeUtility.UnixTimeToDateTime);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.UnixTimeToDateTime);
    }

    public static long GetCurrentTimestamp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Time.realtimeSinceStartup;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        // fcmp s0, s1
        return Result();

    B5:
        UnresolvedCall();
    }

    public static long GetCurrentTimestampForNews()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Time.realtimeSinceStartup;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        // fcmp s0, s1
        return Result();

    B5:
        UnresolvedCall();
    }

    public static string GetDayOfWeekString(DayOfWeek week)
    {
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
        // cmp w19, #6
        if (ArmCondition.HI) goto B5;
        if (w8 != 0) goto B6;
        goto B7;

    B5:
        if (w8 == 0) goto B7;

    B6:
        TailCall(Sekai.WordingManager.Get);

    B7:
        UnresolvedCall();
        TailCall(Sekai.WordingManager.Get);
    }

    public static DateTime GetFirstDayOfThisWeek()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.TimeUtility.GetFirstDayOfThisWeek);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.GetFirstDayOfThisWeek);
    }

    public static DateTime GetFirstDayOfThisWeek(DayOfWeek dayOfWeek)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 == 0) goto B8;

    B3:
        _ = System.DateTime.DayOfWeek;
        _ = System.DateTime.DayOfWeek;
        if (w0 == 0) goto B9;
        if (w8 == 0) goto B15;

    B5:
        System.DateTime.AddDays(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        goto B3;

    B9:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        System.Enum.GetNames(/* … */);
        if (x0 == 0) goto B16;
        if (w8 != 0) goto B5;

    B15:
        UnresolvedCall();
        goto B5;

    B16:
        UnresolvedCall();
    }

    public static int GetMaxDay(int year, int month)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(System.DateTime.DaysInMonth);
    }

    public static DateTime GetNearestDayOfWeek(DateTime day, DayOfWeek wantDayOfWeek)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = System.DateTime.DayOfWeek;
        // cmp w0, w19
        if (ArmCondition.NE) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = System.DateTime.DayOfWeek;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = System.DateTime.DayOfWeek;
        System.DateTime.AddDays(/* … */);
        return Result();
    }

    public static DateTime GetNearestDayOfWeekFromTutorialEndTime(DayOfWeek dayOfWeek)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (w8 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B6:
        if (w8 == 0) goto B11;

    B7:
        TimeUtility.UnixTimeToDateTime(/* … */);
        if (w8 == 0) goto B12;

    B8:
        _ = System.DateTime.Year;
        _ = System.DateTime.Month;
        _ = System.DateTime.Day;
        CallConstructor<System.DateTime>(/* … */);
        TimeUtility.GetNearestDayOfWeek(/* … */);
        return Result();

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B11:
        UnresolvedCall();
        TimeUtility.UnixTimeToDateTime(/* … */);
        if (w8 != 0) goto B8;

    B12:
        UnresolvedCall();
        goto B8;

    B13:
        UnresolvedCall();
    }

    public static DateTime GetNextChangeWeekDateTime(DateTime dateTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = System.DateTime.DayOfWeek;
        // cmp w0, #1
        if (ArmCondition.NE) goto B8;
        if (w8 == 0) goto B13;
        _ = System.DateTime.Hour;
        // cmp w0, w19
        if (ArmCondition.GE) goto B14;

    B8:
        if (w8 != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        TimeUtility.GetNearestDayOfWeek(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = System.DateTime.Year;
        _ = System.DateTime.Month;
        _ = System.DateTime.Day;
        CallConstructor<System.DateTime>(/* … */);
        return Result();

    B13:
        UnresolvedCall();
        _ = System.DateTime.Hour;
        // cmp w0, w19
        if (ArmCondition.LT) goto B8;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        System.DateTime.AddDays(/* … */);
        if (w8 != 0) goto B10;
        goto B9;

    B18:
        UnresolvedCall();
    }

    public static DateTime GetNextMonthFirst()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 == 0) goto B6;

    B3:
        _ = System.DateTime.Year;
        _ = System.DateTime.Month;
        CallConstructor<System.DateTime>(/* … */);
        System.DateTime.AddMonths(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        goto B3;
    }

    public static DateTime GetNextWeekFirst()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;

    B4:
        TimeUtility.GetFirstDayOfThisWeek(/* … */);
        TailCall(Sekai.TimeUtility.GetNextWeekFirst);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        TimeUtility.GetFirstDayOfThisWeek(/* … */);
        TailCall(Sekai.TimeUtility.GetNextWeekFirst);
    }

    public static DateTime GetNextWeekFirst(DateTime dateTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.DateTime.Year;
        _ = System.DateTime.Month;
        _ = System.DateTime.Day;
        CallConstructor<System.DateTime>(/* … */);
        System.DateTime.AddDays(/* … */);
        return Result();
    }

    public static DateTime GetNextWeekFirst(DayOfWeek refreshDayOfWeek, int refreshHour)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 == 0) goto B22;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B23;

    B21:
        System.Enum.GetNames(/* … */);
        if (x0 == 0) goto B24;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = System.DateTime.DayOfWeek;
        if (w20 == 0) goto B14;
        if (w8 == 0) goto B17;

    B13:
        System.DateTime.AddDays(/* … */);
        _ = System.DateTime.Date;
        System.DateTime.AddHours(/* … */);
        return Result();

    B22:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B21;

    B23:
        UnresolvedCall();
        System.Enum.GetNames(/* … */);
        if (x0 != 0) goto B9;

    B24:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = System.DateTime.Hour;
        // cmp w0, w19
        if (w8 != 0) goto B13;

    B17:
        UnresolvedCall();
        goto B13;
    }

    public static bool HasCrossedMonthlyRefresh(long targetAt, int refreshHour)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        TimeUtility.UnixTimeToDateTime(/* … */);
        if (w8 == 0) goto B10;

    B5:
        _ = System.DateTime.Year;
        _ = System.DateTime.Month;
        _ = System.DateTime.Day;
        CallConstructor<System.DateTime>(/* … */);
        _ = System.DateTime.Year;
        _ = System.DateTime.Month;
        CallConstructor<System.DateTime>(/* … */);
        System.DateTime.AddMonths(/* … */);
        TimeUtility.GetCurrentTime(/* … */);
        System.DateTime.op_LessThanOrEqual(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        TimeUtility.UnixTimeToDateTime(/* … */);
        if (w8 != 0) goto B5;

    B10:
        UnresolvedCall();
        goto B5;
    }

    public static bool HasCrossedWeeklyRefresh(long targetAt, int refreshHour, DayOfWeek weeklyReference)
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B13;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B3:
        if (w8 == 0) goto B15;

    B4:
        TimeUtility.UnixTimeToDateTime(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = System.DateTime.Year;
        _ = System.DateTime.Month;
        _ = System.DateTime.Day;
        CallConstructor<System.DateTime>(/* … */);
        _ = System.DateTime.DayOfWeek;
        System.DateTime.AddDays(/* … */);
        if (w8 == 0) goto B20;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B21;

    B19:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B16;

    B11:
        _ = System.Array.Length;
        System.DateTime.AddDays(/* … */);
        TimeUtility.GetCurrentTime(/* … */);
        System.DateTime.op_LessThanOrEqual(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B15:
        UnresolvedCall();
        goto B4;

    B20:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B19;

    B21:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B11;

    B16:
        UnresolvedCall();
    }

    public static long HourToTimestamp(int hour)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        goto B4;
    }

    public static bool IsDateChange()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.TimeUtility.IsDateChangeInternal);

    B5:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.IsDateChangeInternal);

    B6:
        UnresolvedCall();
    }

    public static bool IsDateChange(long last)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.TimeUtility.IsDateChangeInternal);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.IsDateChangeInternal);
    }

    private static bool IsDateChangeInternal(long last)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (w8 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B5:
        if (w8 == 0) goto B11;

    B6:
        TimeUtility.UnixTimeToDateTime(/* … */);
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 == 0) goto B12;
        _ = System.DateTime.Hour;
        // cmp w19, w0
        if (ArmCondition.LE) goto B13;
        goto B15;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        goto B6;

    B12:
        UnresolvedCall();
        _ = System.DateTime.Hour;
        // cmp w19, w0
        if (ArmCondition.GT) goto B15;

    B13:
        if (w8 == 0) goto B19;
        _ = System.DateTime.Hour;
        // cmp w0, #0x17
        if (ArmCondition.LE) goto B20;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = System.DateTime.Year;
        _ = System.DateTime.Month;
        _ = System.DateTime.Day;
        CallConstructor<System.DateTime>(/* … */);
        System.DateTime.AddDays(/* … */);
        System.DateTime.op_GreaterThan(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        return Result();

    B19:
        UnresolvedCall();
        _ = System.DateTime.Hour;
        // cmp w0, #0x17
        if (ArmCondition.GT) goto B15;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        _ = System.DateTime.Year;
        _ = System.DateTime.Month;
        _ = System.DateTime.Day;
        CallConstructor<System.DateTime>(/* … */);
        System.DateTime.op_GreaterThan(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        return Result();

    B24:
        return Result();

    B25:
        UnresolvedCall();
    }

    public static bool IsPassedCurrentTime(DateTime passedTime)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        if (w8 == 0) goto B10;

    B4:
        TimeUtility.DateTimeToUnixTime(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B5:
        if (w8 == 0) goto B12;

    B6:
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x0, x19
        return Result();

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        TimeUtility.DateTimeToUnixTime(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B12:
        UnresolvedCall();
        goto B6;
    }

    public static bool IsPassedCurrentTime(long passedAt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x0, x19
        return Result();
    }

    public static bool IsPassedTime(long checkAt, long passedAt)
    {
        // cmp x1, x0
        return Result();
    }

    public static bool IsSameDay(DateTime[] times)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B23;
        if (x8 == 0) goto B22;
        // cmp w8, #2
        if (ArmCondition.GE) goto B6;

    B5:
        return Result();

    B6:

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = System.DateTime.Year;
        // cmp x22, x8
        if (ArmCondition.HS) goto B22;
        _ = System.DateTime.Year;
        // cmp w21, w0
        if (ArmCondition.NE) goto B21;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = System.DateTime.Month;
        // cmp x22, x8
        if (ArmCondition.HS) goto B22;
        _ = System.DateTime.Month;
        // cmp w21, w0
        if (ArmCondition.NE) goto B21;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = System.DateTime.Day;
        // cmp x22, x8
        if (ArmCondition.HS) goto B22;
        _ = System.DateTime.Day;
        // cmp w21, w0
        if (ArmCondition.NE) goto B21;
        // cmp x22, x8
        if (ArmCondition.LT) goto B7;
        goto B5;

    B21:
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    public static bool IsWithinCurrentTime(DateTime startTime, DateTime endTime)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B3:
        if (w8 == 0) goto B14;

    B4:
        TimeUtility.DateTimeToUnixTime(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B5:
        if (w8 == 0) goto B16;

    B6:
        TimeUtility.DateTimeToUnixTime(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B7:
        if (w8 == 0) goto B18;

    B8:
        TimeUtility.GetCurrentTimestamp(/* … */);
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B19;
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        return Result();

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B14:
        UnresolvedCall();
        TimeUtility.DateTimeToUnixTime(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B16:
        UnresolvedCall();
        TimeUtility.DateTimeToUnixTime(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B18:
        UnresolvedCall();
        goto B8;

    B19:
        // cmp x19, x20
        if (ArmCondition.GE) goto B22;
        return Result();

    B21:
        // cmp x8, x19
        return Result();

    B22:
        // cmp x8, x19
        return Result();
    }

    public static bool IsWithinCurrentTime(long startAt, long endAt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.GetCurrentTimestamp(/* … */);
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B7;
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        return Result();

    B7:
        // cmp x20, x19
        if (ArmCondition.GE) goto B10;
        return Result();

    B9:
        // cmp x8, x20
        return Result();

    B10:
        // cmp x8, x20
        return Result();
    }

    public static bool IsWithinTime(long checkAt, long startAt, Nullable<long> endAt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 == 0) goto B12;
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B13;

    B7:
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        return Result();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        // cmp x20, x19
        return Result();

    B12:
        UnresolvedCall();
        System.Int64.Equals(/* … */);
        if (w0 != 0) goto B7;

    B13:
        // cmp x20, x19
        if (ArmCondition.LE) goto B16;
        return Result();

    B15:
        // cmp x8, x19
        return Result();

    B16:
        // cmp x8, x19
        return Result();
    }

    public static bool IsWithinTime(long checkAt, long startAt, long endAt)
    {
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B3;
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B3:
        // cmp x20, x19
        if (ArmCondition.LE) goto B6;
        return Result();

    B5:
        // cmp x8, x19
        return Result();

    B6:
        // cmp x8, x19
        return Result();
    }

    public static bool IsWithinTime(long timestamp, string fromMMDDHH, string toMMDDHH)
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B3:
        if (w8 == 0) goto B18;

    B4:
        TimeUtility.UnixTimeToDateTime(/* … */);
        TimeUtility.ConvertMMDDHHtoDateTime(/* … */);
        TimeUtility.ConvertMMDDHHtoDateTime(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.DateTime.AddHours(/* … */);
        _ = System.DateTime.Year;
        if (w0 == 0) goto B27;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = System.DateTime.Year;
        if (w0 == 0) goto B27;
        if (w8 == 0) goto B19;
        System.DateTime.op_GreaterThan(/* … */);
        if (w0 != 0) goto B20;

    B12:
        if (w8 == 0) goto B23;

    B13:
        System.DateTime.op_GreaterThanOrEqual(/* … */);
        if (w0 != 0) goto B24;
        goto B29;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B18:
        UnresolvedCall();
        goto B4;

    B19:
        UnresolvedCall();
        System.DateTime.op_GreaterThan(/* … */);
        if (w0 == 0) goto B12;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        System.DateTime.AddYears(/* … */);
        if (w8 != 0) goto B13;

    B23:
        UnresolvedCall();
        System.DateTime.op_GreaterThanOrEqual(/* … */);
        if (w0 == 0) goto B29;

    B24:
        if (w8 == 0) goto B28;
        System.DateTime.op_LessThan(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;

    B26:

    B27:
        return Result();

    B28:
        UnresolvedCall();
        System.DateTime.op_LessThan(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;

    B29:
        return Result();
    }

    public static long MinuteToTimestamp(int minute)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public static string SecToTimeString(long secTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public static long SecToTimestamp(int sec)
    {
        return Result();
    }

    public static string TimestampToDateString(long timeStamp, bool isWithDayOfWeek = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        TimeUtility.UnixTimeToDateTime(/* … */);
        if (w19 == 0) goto B10;

    B12:
        if (w8 == 0) goto B15;
        _ = System.DateTime.DayOfWeek;
        if (w9 == 0) goto B16;

    B14:
        TimeUtility.GetDayOfWeekString(/* … */);
        goto B11;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        TimeUtility.UnixTimeToDateTime(/* … */);
        if (w19 != 0) goto B12;

    B10:

    B11:
        Extensions.DateTimeExtenstions.ToMonthAndDayString(/* … */);
        System.String.Concat(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        _ = System.DateTime.DayOfWeek;
        if (w9 != 0) goto B14;

    B16:
        UnresolvedCall();
        goto B14;
    }

    public static DateTime TimestampToDateTime(long timestamp)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.TimeUtility.UnixTimeToDateTime);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.UnixTimeToDateTime);
    }

    public static DateTime TimestampToDateTime(ulong timeStamp)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.TimeUtility.UnixTimeToDateTime);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.UnixTimeToDateTime);
    }

    public static long TimestampToDay(long timestamp)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        if (w8 == 0) goto B10;

    B4:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B5:
        if (w8 == 0) goto B12;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B12:
        UnresolvedCall();
        goto B6;
    }

    public static long TimestampToHour(long timestamp)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        goto B4;
    }

    public static string TimestampToHourMinuteString(long timeStamp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.UnixTimeToDateTime(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.DateTime.ToString(/* … */);
        return Result();
    }

    public static long TimestampToMinute(long timestamp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public static long TimestampToSec(long timestamp)
    {
        return Result();
    }

    public static long TimestampToWeek(long timestamp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.TimestampToDay(/* … */);
        return Result();
    }

    private static DateTime UnixTimeToDateTime(long unixTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        System.DateTime.AddSeconds(/* … */);
        return Result();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        System.DateTime.AddSeconds(/* … */);
        System.DateTime.ToLocalTime(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

}
