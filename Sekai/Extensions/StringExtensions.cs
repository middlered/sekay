// Sekai.Extensions.StringExtensions
namespace Sekai.Extensions;

class StringExtensions
{
    public static string AddBreakLine(string self, int count = 1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        // cmp w19, #1
        if (ArmCondition.LT) goto B5;
        if (x20 == 0) goto B7;

    B4:
        System.Text.StringBuilder.AppendLine(/* … */);
        if (ArmCondition.NE) goto B4;

    B5:
        if (x20 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        UnresolvedCall();
    }

    public static bool ContainsOptions(string source, string value, CompareOptions options = (CompareOptions)1073741824)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = System.Globalization.CultureInfo.CurrentCulture;
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        return Result();

    B9:
        UnresolvedCall();
    }

    public static string EllipsisUnder(string message, int limitCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        System.String.Remove(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        TailCall(System.String.Concat);

    B6:
        UnresolvedCall();
    }

    public static string TrimStartLine(string self)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        UnresolvedCall();
        CallConstructor<System.IO.StringReader>(/* … */);
        if (x20 == 0) goto B8;
        CallIndirect(x9);
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B6;

    B5:
        System.String.TrimStart(/* … */);
        System.Text.StringBuilder.Append(/* … */);
        System.Text.StringBuilder.AppendLine(/* … */);
        CallIndirect(x9);
        if (x0 != 0) goto B5;

    B6:
        TailJumpIndirect(x2);

    B7:
        if (x0 != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        System.String.TrimStart(/* … */);
        UnresolvedCall();
    }

}
