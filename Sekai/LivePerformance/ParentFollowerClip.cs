// Sekai.LivePerformance.ParentFollowerClip
namespace Sekai.LivePerformance;

class ParentFollowerClip
{
    public ParentFollowerClip()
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

    public Transform GetParentTransformFromExposedReference()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Playables.PlayableGraph.IsValid(/* … */);
        if (w0 == 0) goto B8;
        UnityEngine.Playables.PlayableGraph.GetResolver(/* … */);
        TailCall(UnityEngine.ExposedReference<object>.Resolve);

    B8:
        return Result();
    }

    private void OnValidate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Playables.PlayableGraph.IsValid(/* … */);
        if (w0 != 0) goto B14;
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B7:
        return;

    B14:
        UnityEngine.Playables.PlayableGraph.GetResolver(/* … */);
        UnityEngine.ExposedReference<object>.Resolve(/* … */);
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B10:
        if (x20 == 0) goto B12;
        _ = UnityEngine.Object.name;
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    public ParentFollowerTrack get_ParentFollowerTrack()
    {
        return Result();
    }

    public Transform get_ParentTransform()
    {
        return Result();
    }

    public string get_ParentTransformName()
    {
        return Result();
    }

    public Vector3 get_PositionOffset()
    {
        return Result();
    }

    public Quaternion get_RotationOffset()
    {
        return Result();
    }

    public TimelineClip get_TimelineClip()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

    public void set_ParentFollowerTrack(ParentFollowerTrack value)
    {
        TailCall(Unresolved);
    }

    public void set_ParentTransform(Transform value)
    {
        TailCall(Unresolved);
    }

    private void set_ParentTransformName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_PositionOffset(Vector3 value)
    {
        return;
    }

    public void set_RotationOffset(Quaternion value)
    {
        return;
    }

    public void set_TimelineClip(TimelineClip value)
    {
        TailCall(Unresolved);
    }

}
