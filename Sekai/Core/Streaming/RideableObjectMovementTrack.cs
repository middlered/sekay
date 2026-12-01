// Sekai.Core.Streaming.RideableObjectMovementTrack
namespace Sekai.Core.Streaming;

class RideableObjectMovementTrack
{
    public RideableObjectMovementTrack()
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
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B21;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B21;
        UnresolvedCall();
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B10;
        Core.Streaming.RideableObjectRegistry.Get(/* … */);
        if (w8 == 0) goto B11;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B14;

    B10:
        UnresolvedCall();
        Core.Streaming.RideableObjectRegistry.Get(/* … */);
        if (w8 != 0) goto B8;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B12:
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B14:
        if (w9 != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B18:
        if (x0 == 0) goto B21;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        if (w9 != 0) goto B16;
        goto B15;

    B21:
        UnresolvedCall();
    }

    public void RebindVehicle(RideableObject vehicle)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Playables.PlayableDirector.SetGenericBinding);

    B8:
        UnresolvedCall();
    }

    public string get_VehicleId()
    {
        return Result();
    }

}
