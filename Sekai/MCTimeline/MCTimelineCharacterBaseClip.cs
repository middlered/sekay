// Sekai.MCTimeline.MCTimelineCharacterBaseClip
namespace Sekai.MCTimeline;

class MCTimelineCharacterBaseClip
{
    public MCTimelineCharacterBaseClip()
    {
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Playables.Playable.get_Null);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Playables.Playable.get_Null);
    }

    public string get_FacialKey()
    {
        return Result();
    }

    public string get_MotionKey()
    {
        return Result();
    }

    public void set_FacialKey(string value)
    {
        TailCall(Unresolved);
    }

    public void set_MotionKey(string value)
    {
        TailCall(Unresolved);
    }

}
