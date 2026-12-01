// Sekai.Core.Streaming.MobAvatarDirectionTrack
namespace Sekai.Core.Streaming;

class MobAvatarDirectionTrack
{
    public MobAvatarDirectionTrack()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B13;
        Core.Streaming.MobAvatarDirectionMixerBehaviour.SetClips(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.FindObjectOfType<object>(/* … */);
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;
        UnresolvedCall();
        if (x19 == 0) goto B13;
        Core.Streaming.StreamingLiveController.GetStageRoot(/* … */);
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

}
