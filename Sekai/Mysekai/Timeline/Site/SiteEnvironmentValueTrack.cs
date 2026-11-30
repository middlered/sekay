// Sekai.Mysekai.Timeline.Site.SiteEnvironmentValueTrack
namespace Sekai.Mysekai.Timeline.Site;

class SiteEnvironmentValueTrack
{
    public SiteEnvironmentValueTrack()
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

    protected override Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip timelineClip)
    {
        TailCall(UnityEngine.Timeline.TrackAsset.CreatePlayable);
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B9;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.Timeline.Site.SiteEnvironmentValueMixer.GetSubTrack<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    private void OnValidate()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.Timeline.Site.SiteEnvironmentValueMixer.Execute);

    B2:
        return;
    }

    public ValueControlTarget get_ControlTarget()
    {
        return Result();
    }

    public float get_Scale()
    {
        return Result();
    }

}
