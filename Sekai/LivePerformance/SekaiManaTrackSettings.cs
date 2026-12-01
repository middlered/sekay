// Sekai.LivePerformance.SekaiManaTrackSettings
namespace Sekai.LivePerformance;

class SekaiManaTrackSettings
{
    public SekaiManaTrackSettings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public Texture get_GridTexture()
    {
        return Result();
    }

    public Vector2 get_GridTiling()
    {
        return Result();
    }

}
