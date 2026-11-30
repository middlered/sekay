// Sekai.Extensions.FloatExtensions
namespace Sekai.Extensions;

class FloatExtensions
{
    public static string ConvertStringWithTruncating(float self, int n)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Math.Pow(/* … */);
        if (w8 == 0) goto B7;
        if (w8 == 0) goto B8;

    B6:
        System.Math.Round(/* … */);
        System.Math.Pow(/* … */);
        System.Math.Truncate(/* … */);
        System.Double.ToString(/* … */);
        return Result();

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B8:
        UnresolvedCall();
        goto B6;
    }

    public static float Remap(float self, float fromSrc, float toSrc, float fromDest, float toDest)
    {
        // fcmp s0, s4
        // fcmp s0, s3
        return Result();
    }

    public static float RoundedToDecimalPlaces(float self, int n)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Math.Pow(/* … */);
        if (w8 == 0) goto B7;
        if (w8 == 0) goto B8;

    B6:
        System.Math.Round(/* … */);
        return Result();

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B8:
        UnresolvedCall();
        goto B6;
    }

    public static float TruncatedToDecimalPlaces(float self, int n)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Math.Pow(/* … */);
        System.Math.Truncate(/* … */);
        return Result();
    }

}
