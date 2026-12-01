// Sekai.LivePerformance.CinemachineDollyCartClip
namespace Sekai.LivePerformance;

class CinemachineDollyCartClip
{
    public CinemachineDollyCartClip()
    {
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        // cmp w9, #3
        if (ArmCondition.LS) goto B7;

    B2:
        if (w8 == 0) goto B6;

    B3:
        TailCall(UnityEngine.Playables.Playable.Create);

    B4:
        UnresolvedCall();
        // cmp w9, #3
        if (ArmCondition.HI) goto B2;

    B7:
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        goto B3;
    }

    public CinemachineSmoothPath GetSmoothPathFromExposedReference()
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
        if ((w8 & (1UL << 0)) == 0) goto B8;
        // cmp w8, #3
        if (ArmCondition.LS) goto B17;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B3:
        UnresolvedCall();

    B16:
        UnityEngine.Playables.PlayableGraph.IsValid(/* … */);
        if (w0 != 0) goto B18;
        if (w8 == 0) goto B12;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B7:
        return;

    B8:
        UnresolvedCall();
        // cmp w8, #3
        if (ArmCondition.HI) goto B2;

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B16;

    B18:
        UnityEngine.Playables.PlayableGraph.GetResolver(/* … */);
        UnityEngine.ExposedReference<object>.Resolve(/* … */);
        if (w8 != 0) goto B6;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B13:
        if (x20 == 0) goto B15;
        _ = UnityEngine.Object.name;
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
    }

    public void SetSmoothPath(CinemachineSmoothPath smoothPath)
    {
        TailCall(Unresolved);
    }

    private void UpdateValueMode()
    {
        // cmp w8, #3
        if (ArmCondition.HI) goto B2;

    B2:
        return;
    }

    public float get_Begin()
    {
        return Result();
    }

    public float get_End()
    {
        return Result();
    }

    public bool get_IsEaseInOut()
    {
        return Result();
    }

    public CinemachineSmoothPath get_SmoothPath()
    {
        return Result();
    }

    public string get_SmoothPathName()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

}
