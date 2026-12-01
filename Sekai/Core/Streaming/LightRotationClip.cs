// Sekai.Core.Streaming.LightRotationClip
namespace Sekai.Core.Streaming;

class LightRotationClip
{
    public LightRotationClip()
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
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public LightGroupRotationCurveData get_GroupCurveData()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

    public override double get_duration()
    {
        if (x8 == 0) goto B5;
        Core.Streaming.LightRotationBehaviour.GetLoopDuration(/* … */);
        return Result();

    B5:
        TailCall(UnityEngine.Playables.PlayableAsset.get_duration);
    }

}
