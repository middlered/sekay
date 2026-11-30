// Sekai.MCTimeline.MCTimelineSETrack
namespace Sekai.MCTimeline;

class MCTimelineSETrack
{
    public MCTimelineSETrack()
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
        TailCall(UnityEngine.Timeline.TrackAsset.CreateTrackMixer);
    }

}
