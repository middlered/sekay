// Sekai.Timeline.Common.ShaderProperty.MetaIntensityTrack
namespace Sekai.Timeline.Common.ShaderProperty;

class MetaIntensityTrack
{
    public MetaIntensityTrack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Timeline.Common.ControlGroupTrackBase<__Il2CppFullySharedGenericType>..ctor);
    }

    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x20 == 0) goto B12;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B12;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B8;
        // cmp w11, w10
        if (ArmCondition.HS) goto B9;

    B8:
        goto B10;

    B9:
        // cmp x9, x8

    B10:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        Timeline.Common.ControlGroupTrackBase<__Il2CppFullySharedGenericType>.GetTimelineClips(/* … */);
        if (x22 == 0) goto B12;
        Timeline.Common.MetaControlGroupMixerBehaviourBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

}
