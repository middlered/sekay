// Sekai.Mysekai.TextureTilingOffsetLibrary
namespace Sekai.Mysekai;

class TextureTilingOffsetLibrary
{
    static TextureTilingOffsetLibrary()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static Vector4 Get(bool xFill, bool yFill)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B7;
        if ((w19 & (1UL << 0)) == 0) goto B11;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        goto B17;

    B7:
        if ((w19 & (1UL << 0)) == 0) goto B14;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        goto B17;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        goto B17;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:

    B17:
        return Result();
    }

}
