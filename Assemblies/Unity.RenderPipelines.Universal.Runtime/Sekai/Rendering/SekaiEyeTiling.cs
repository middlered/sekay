// Sekai.Rendering.SekaiEyeTiling
namespace Sekai.Rendering;

class SekaiEyeTiling
{
    public Vector2 GetTileOffset()
    {
        if (w8 == 0) goto B8;
        if (w9 == 0) goto B8;
        return Result();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        return Result();
    }

}
