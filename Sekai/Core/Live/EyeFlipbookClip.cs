// Sekai.Core.Live.EyeFlipbookClip
namespace Sekai.Core.Live;

class EyeFlipbookClip
{
    public EyeFlipbookClip()
    {
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        TailCall(UnityEngine.Playables.ScriptPlayable<object>.op_Implicit);
    }

    public int get_Columns()
    {
        return Result();
    }

    public Texture2D get_EyeFlipbookTex()
    {
        return Result();
    }

    public float get_Fps()
    {
        return Result();
    }

    public float get_OffsetX()
    {
        return Result();
    }

    public float get_OffsetY()
    {
        return Result();
    }

    public int get_Rows()
    {
        return Result();
    }

}
