// Sekai.LivePerformance.MusicItemOpacityTrack
namespace Sekai.LivePerformance;

class MusicItemOpacityTrack
{
    public MusicItemOpacityTrack()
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
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x21 == 0) goto B11;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B11;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B8;
        // cmp w11, w10
        if (ArmCondition.HS) goto B10;

    B8:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B11;

    B9:
        LivePerformance.MusicItemOpacityMixerBehaviour.Setup(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B10:
        // cmp x9, x8
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 != 0) goto B9;

    B11:
        UnresolvedCall();
    }

    protected override void OnBeforeTrackSerialize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        UnityEngine.Timeline.TrackAsset.OnBeforeTrackSerialize(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;

    B7:
        return;

    B10:
        UnresolvedCall();
        UnityEngine.Timeline.TrackAsset.OnBeforeTrackSerialize(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;

    B3:
        Timeline.Common.TrackAssetExtensions.FindIndex(/* … */);
        if ((x0 & (1UL << 63)) != 0) goto B5;
        Core.Setup3DUtility.TimelineTrackNames.GetMusicItemOpacityTrackName(/* … */);
        goto B11;

    B5:

    B11:
        UnityEngine.Object.set_name(/* … */);
        return;
    }

    private void OnValidate()
    {
        return;
    }

}
