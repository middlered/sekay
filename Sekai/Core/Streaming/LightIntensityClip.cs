// Sekai.Core.Streaming.LightIntensityClip
namespace Sekai.Core.Streaming;

class LightIntensityClip
{
    public LightIntensityClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Streaming.LightOverridePreset>(/* … */);
        UnresolvedCall();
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
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public LightGroupIntensityCurveData get_GroupCurveData()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

    public override double get_duration()
    {
        if (x19 == 0) goto B3;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Timeline.TimelineClip.timeScale;
        Core.Streaming.LightIntensityBehaviour.GetLoopDuration(/* … */);
        return Result();

    B3:
        TailCall(UnityEngine.Playables.PlayableAsset.get_duration);

    B4:
        UnresolvedCall();
    }

}
