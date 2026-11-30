// Sekai.Mysekai.Timeline.SkipNextTrack
namespace Sekai.Mysekai.Timeline;

class SkipNextTrack
{
    public SkipNextTrack()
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

    protected override Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip)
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
        if (x20 == 0) goto B6;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject gameObject, int inputCount)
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
        if (x0 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public TimelineClip GetCurrentClip()
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x20 == 0) goto B9;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public IScreenLayerMysekaiCutScene GetScreenLayer()
    {
        return Result();
    }

    public void SetupReferences()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B14;
        // cmp x9, x8
        if (w8 != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        if (x20 == 0) goto B16;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B14:
        if (w8 != 0) goto B11;
        goto B10;

    B16:
        UnresolvedCall();
    }

}
