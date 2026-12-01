// Sekai.Core.Streaming.PassengerClip
namespace Sekai.Core.Streaming;

class PassengerClip
{
    public PassengerClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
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

    public Transform ResolveParentTransform(IExposedPropertyTable resolver)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B4;
        TailCall(UnityEngine.ExposedReference<object>.Resolve);

    B4:
        return Result();
    }

    public Vector3 get_PositionOffset()
    {
        return Result();
    }

    public string get_RidePointId()
    {
        return Result();
    }

    public Quaternion get_RotationOffset()
    {
        return Result();
    }

    public string get_VehicleId()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

}
