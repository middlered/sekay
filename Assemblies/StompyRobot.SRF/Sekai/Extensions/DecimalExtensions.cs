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
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        System.Math.Pow(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        System.Decimal.op_Explicit(/* … */);
        System.Decimal.op_Multiply(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        System.Decimal.Truncate(/* … */);
        TailCall(System.Decimal.op_Division);
    }

}
