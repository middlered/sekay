// Sekai.MCTimeline.GlobalSpotLightClip
namespace Sekai.MCTimeline;

class GlobalSpotLightClip
{
    public GlobalSpotLightClip()
    {
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public Vector3 get_CenterPosition()
    {
        return Result();
    }

    public float get_FadeEndRadius()
    {
        return Result();
    }

    public float get_FadeStartRadius()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

}
