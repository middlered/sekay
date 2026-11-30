// Sekai.Extensions.DecimalExtensions
namespace Sekai.Extensions;

class DecimalExtensions
{
    public static decimal TruncatedToDecimalPlaces(decimal self, int n)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Math.Pow(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Decimal.op_Explicit(/* … */);
        System.Decimal.op_Multiply(/* … */);
        if (w8 == 0) goto B9;
        if (w8 == 0) goto B10;

    B8:
        System.Decimal.Truncate(/* … */);
        TailCall(System.Decimal.op_Division);

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B10:
        UnresolvedCall();
        goto B8;
    }

}
