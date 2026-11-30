// Sekai.Mysekai.Timeline.Site.SiteEnvironmentValueClip
namespace Sekai.Mysekai.Timeline.Site;

class SiteEnvironmentValueClip
{
    public SiteEnvironmentValueClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.AnimationCurve>(/* … */);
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

    public AnimationCurve get_Curve()
    {
        return Result();
    }

    public float get_Scale()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

}
