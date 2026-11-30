// Sekai.LivePerformance.ImageSequenceTextureBuffer
namespace Sekai.LivePerformance;

class ImageSequenceTextureBuffer
{
    public ImageSequenceTextureBuffer()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public Texture2D GetTexture(float time)
    {
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B4;
        // fcmp s0, s1
        // cmp w10, w9
        if (ArmCondition.HS) goto B6;
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public void Setup(int fps, Texture2D[] textures)
    {
        TailCall(Unresolved);
    }

}
