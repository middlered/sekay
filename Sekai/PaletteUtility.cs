// Sekai.PaletteUtility
namespace Sekai;

class PaletteUtility
{
    public static Color GetColor(ColorEntry entry)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = uPalette.Runtime.Core.PaletteStore.Instance;
        if (x0 == 0) goto B12;
        uPalette.Generated.ColorEntryExtensions.ToEntryId(/* … */);
        if (x20 == 0) goto B12;
        uPalette.Runtime.Core.Model.Palette<__Il2CppFullySharedGenericType>.GetActiveValue(/* … */);
        if (x0 == 0) goto B10;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        return Result();

    B10:
        return Result();

    B11:
        CallIndirect(x8);
        return Result();

    B12:
        UnresolvedCall();
    }

    public static string GetColorCode(ColorEntry entry)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        PaletteUtility.GetColor(/* … */);
        UnityEngine.ColorUtility.ToHtmlStringRGBA(/* … */);
        TailCall(System.String.Concat);
    }

}
