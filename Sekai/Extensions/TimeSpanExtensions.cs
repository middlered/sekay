// Sekai.Extensions.TimeSpanExtensions
namespace Sekai.Extensions;

class TimeSpanExtensions
{
    static TimeSpanExtensions()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.TimeSpan>(/* … */);
        CallConstructor<System.TimeSpan>(/* … */);
        CallConstructor<System.TimeSpan>(/* … */);
        return Result();
    }

    public static string ToDisplayString(TimeSpan time)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        if (w8 == 0) goto B10;

    B3:
        System.TimeSpan.op_GreaterThan(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = System.TimeSpan.Days;
        UnresolvedCall();

    B7:
        System.String.Format(/* … */);
        return Result();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B10:
        UnresolvedCall();
        goto B3;

    B11:
        if (w8 == 0) goto B17;
        if (w8 == 0) goto B18;

    B13:
        System.TimeSpan.op_GreaterThan(/* … */);
        if (w0 == 0) goto B19;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = System.TimeSpan.Hours;
        UnresolvedCall();
        _ = System.TimeSpan.Minutes;
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B18:
        UnresolvedCall();
        System.TimeSpan.op_GreaterThan(/* … */);
        if (w0 != 0) goto B14;

    B19:
        if (w8 == 0) goto B25;
        if (w8 == 0) goto B26;

    B21:
        System.TimeSpan.op_GreaterThan(/* … */);
        if (w0 == 0) goto B27;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        _ = System.TimeSpan.Minutes;
        UnresolvedCall();
        goto B7;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B26:
        UnresolvedCall();
        System.TimeSpan.op_GreaterThan(/* … */);
        if (w0 != 0) goto B22;

    B27:
        if (w8 == 0) goto B31;
        if (w8 == 0) goto B32;

    B29:
        System.TimeSpan.op_LessThan(/* … */);
        if (w0 == 0) goto B33;

    B30:
        goto B34;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B32:
        UnresolvedCall();
        System.TimeSpan.op_LessThan(/* … */);
        if (w0 != 0) goto B30;

    B33:

    B34:
        return Result();
    }

    public static ValueTuple<TimeSpanType, int> ToDisplayTypeInt(TimeSpan time)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        System.TimeSpan.op_GreaterThan(/* … */);
        if (w0 == 0) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = System.TimeSpan.Days;
        goto B24;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        goto B3;

    B10:
        if (w8 == 0) goto B16;
        if (w8 == 0) goto B17;

    B12:
        System.TimeSpan.op_GreaterThan(/* … */);
        if (w0 == 0) goto B18;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = System.TimeSpan.Hours;
        goto B24;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B17:
        UnresolvedCall();
        System.TimeSpan.op_GreaterThan(/* … */);
        if (w0 != 0) goto B13;

    B18:
        if (w8 == 0) goto B26;
        if (w8 == 0) goto B27;

    B20:
        System.TimeSpan.op_GreaterThan(/* … */);
        if (w0 == 0) goto B28;

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = System.TimeSpan.Minutes;

    B24:

    B25:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B27:
        UnresolvedCall();
        System.TimeSpan.op_GreaterThan(/* … */);
        if (w0 != 0) goto B21;

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        System.TimeSpan.op_LessThan(/* … */);
        if (w0 == 0) goto B34;
        goto B35;

    B34:

    B35:
        goto B25;
    }

    public static string ToTimeString(TimeSpan timeSpan)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.TimeSpan.TotalHours;
        // fcmp d0, d1
        System.Int32.ToString(/* … */);
        _ = System.TimeSpan.Minutes;
        System.Int32.ToString(/* … */);
        _ = System.TimeSpan.Seconds;
        System.Int32.ToString(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        if (w8 == 0) goto B11;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B11;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B11;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B11;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B11;
        UnresolvedCall();
        System.String.Concat(/* … */);
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

}
