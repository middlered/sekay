// Sekai.Mysekai.Timeline.Site.ValueNoiseClip
namespace Sekai.Mysekai.Timeline.Site;

class ValueNoiseClip
{
    public ValueNoiseClip()
    {
        UnityEngine.AnimationCurve.Linear(/* … */);
        UnresolvedCall();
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

    public float get_NoiseFrequency()
    {
        return Result();
    }

    public float get_NoiseIntensity()
    {
        return Result();
    }

    public AnimationCurve get_NoiseIntensityCurve()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

}
