// Sekai.Extensions.IntExtensions
namespace Sekai.Extensions;

class IntExtensions
{
    public static bool IsBetWeen<T>(T value, T min, T max)
    {
        if (x27 == 0) goto B3;
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B2:
        UnresolvedCall();
        goto B5;

    B3:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B2;

    B4:

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        goto B8;

    B7:

    B8:
        // cmp w8, #0
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        // cmp w9, #0
        if ((w9 & (1UL << 31)) != 0) goto B13;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B16;
        // cmp w8, #0
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        goto B18;

    B16:
        goto B21;

    B17:

    B18:
        // cmp w8, #0
        if ((w8 & (1UL << 31)) != 0) goto B20;

    B20:
        UnresolvedCall();
        // cmp w8, #1

    B21:
        // cmp x9, x8
        if (ArmCondition.NE) goto B23;
        return Result();

    B23:
        UnresolvedCall();
    }

    public static bool IsEven(int self)
    {
        // tst w0, #1
        return Result();
    }

    public static T TryGetEnum<T>(int value)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Type.GetTypeFromHandle(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B16;
        System.Enum.IsDefined(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B21:
        if (w8 == 0) goto B27;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B28;

    B23:
        System.Enum.ToObject(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x0 == 0) goto B19;
        // cmp x8, x9
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        goto B18;

    B16:
        UnresolvedCall();
        System.Enum.IsDefined(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B17:
        UnresolvedCall();

    B18:
        return Result();

    B27:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B23;

    B28:
        UnresolvedCall();
        goto B23;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

}
