// Sekai.StreamingLive.TextureAnimationData
namespace Sekai.StreamingLive;

class TextureAnimationData
{
    public TextureAnimationData()
    {
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public int get_FrameRate()
    {
        return Result();
    }

    public Vector3 get_Max()
    {
        return Result();
    }

    public Vector3 get_Min()
    {
        return Result();
    }

    public TextureAnimationData.TextureClipPattern[] get_TextureClipPatterns()
    {
        return Result();
    }

}
