// Sekai.LivePerformance.BPMClip
namespace Sekai.LivePerformance;

class BPMClip
{
    public BPMClip()
    {
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Playables.Playable.Create);
    }

    public float get_BPM()
    {
        return Result();
    }

    public int get_BeatPerMeasure()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

}
