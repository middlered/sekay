// Sekai.LivePerformance.BlendShapeMuteMixerBehaviour
namespace Sekai.LivePerformance;

class BlendShapeMuteMixerBehaviour
{
    public BlendShapeMuteMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause(/* … */);
        LivePerformance.BlendShapeMuteMixerBehaviour.RefreshBlendShapeController(/* … */);
        return;
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        LivePerformance.BlendShapeMuteMixerBehaviour.RefreshBlendShapeController(/* … */);
        return;
    }

    private void RefreshBlendShapeController()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B24;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B24;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B21;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B10:
        if (x8 == 0) goto B40;
        if (w9 == 0) goto B41;
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B15;
        // cmp w12, w11
        if (ArmCondition.HS) goto B17;

    B15:
        if (x0 != 0) goto B18;
        goto B40;

    B17:
        // cmp x10, x9
        if (x0 == 0) goto B40;

    B18:
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B22;
        // cmp x9, x8
        LivePerformance.BlendShapeMuteMixerBehaviour.Setup(/* … */);
        if (w8 == 0) goto B23;

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;

    B21:
        return;

    B22:
        LivePerformance.BlendShapeMuteMixerBehaviour.Setup(/* … */);
        if (w8 != 0) goto B20;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B24:
        if (x0 == 0) goto B40;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x9 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B36;
        goto B29;

    B28:
        if (ArmCondition.EQ) goto B36;

    B29:
        if (x10 == 0) goto B40;
        if (x11 == 0) goto B40;
        // cmp w11, #1
        if (ArmCondition.EQ) goto B38;
        // fcmp d2, #0.0
        if (ArmCondition.LS) goto B28;
        // fcmp s2, #0.0
        if (ArmCondition.HI) goto B28;
        if (x8 == 0) goto B40;
        return;

    B36:
        if (x8 == 0) goto B40;
        return;

    B38:
        if (x8 == 0) goto B40;
        return;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
    }

    public void Setup(GameObject go)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B3:
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B6:
        if (x20 == 0) goto B8;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B8:
        UnresolvedCall();
    }

    public TimelineClip[] get_Clips()
    {
        return Result();
    }

    public PlayableDirector get_Director()
    {
        return Result();
    }

    public void set_Clips(TimelineClip[] value)
    {
        TailCall(Unresolved);
    }

    public void set_Director(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

}
