// Sekai.Core.Live.MusicItemUvScrollClip
namespace Sekai.Core.Live;

class MusicItemUvScrollClip
{
    public MusicItemUvScrollClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if ((w9 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.Timeline.Common.ReferenceClipBase..ctor);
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

    private void OnDestroy()
    {
        return;
    }

    public Vector2 get_UvOffset()
    {
        return Result();
    }

    public Vector2 get_UvScale()
    {
        return Result();
    }

    public override ClipCaps get_clipCaps()
    {
        return Result();
    }

}
