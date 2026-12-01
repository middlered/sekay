// Sekai.Core.Live.WaterSurfaceTrack
namespace Sekai.Core.Live;

class WaterSurfaceTrack
{
    public WaterSurfaceTrack()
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

    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject gameObject, int inputCount)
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
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x21 == 0) goto B15;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B15;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B18;
        // cmp w11, w10
        if (ArmCondition.HS) goto B20;

    B18:
        if (x20 == 0) goto B14;

    B9:
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B15;
        Core.Live.WaterSurfaceMixerBehaviour.Initialize(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B20:
        // cmp x9, x8
        if (x20 != 0) goto B9;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    protected override void OnBeforeTrackSerialize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        UnityEngine.Timeline.TrackAsset.OnBeforeTrackSerialize(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;

    B4:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Timeline.TrackAsset.OnBeforeTrackSerialize(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;

    B8:
        UnityEngine.Object.set_name(/* … */);
        return;
    }

}
