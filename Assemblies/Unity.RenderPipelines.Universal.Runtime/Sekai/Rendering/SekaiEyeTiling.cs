// Sekai.Rendering.SekaiEyeTiling
namespace Sekai.Rendering;

class SekaiEyeTiling
{
    public Vector2 GetTileOffset()
    {
        if (w8 == 0) goto B3;
        if (w9 == 0) goto B3;
        return Result();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        return Result();
    }

}
