// Sekai.Core.Streaming.CommentTargetClip
namespace Sekai.Core.Streaming;

class CommentTargetClip
{
    public CommentTargetClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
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

    public Transform ResolveTarget(Transform stageRoot)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B17;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B7:
        if (x19 == 0) goto B19;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B17;
        goto B12;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B11:
        _ = UnityEngine.Transform.childCount;
        // cmp w21, w0
        if (ArmCondition.GE) goto B17;

    B12:
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if (w0 == 0) goto B11;
        UnityEngine.Transform.Find(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();
        goto B10;

    B17:

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    public bool get_ApplyTargetHeightToOwn()
    {
        return Result();
    }

    public List<StreamingLiveTargetArea> get_Areas()
    {
        return Result();
    }

    public float get_HeightOffset()
    {
        return Result();
    }

    public string get_ObjectPath()
    {
        return Result();
    }

    public List<StreamingLiveTargetArea> get_OtherAreas()
    {
        return Result();
    }

    public Vector3 get_OtherOffset()
    {
        return Result();
    }

    public StreamingLiveOtherCommentPlacement get_OtherPlacement()
    {
        return Result();
    }

    public Vector3 get_OwnOffset()
    {
        return Result();
    }

    public StreamingLiveOwnCommentPlacement get_OwnPlacement()
    {
        return Result();
    }

    public float get_Radius()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

}
