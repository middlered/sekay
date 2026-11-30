// Sekai.Extensions.ColorExtensions
namespace Sekai.Extensions;

class ColorExtensions
{
    public static string ToColorCode(Color color)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        UnityEngine.ColorUtility.ToHtmlStringRGBA(/* … */);
        if (x19 == 0) goto B4;
        System.Text.StringBuilder.Append(/* … */);
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
    }

}
