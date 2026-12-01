// Sekai.Core.Streaming.CommentTargetMixerBehaviour
namespace Sekai.Core.Streaming;

class CommentTargetMixerBehaviour
{
    public CommentTargetMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private void ClearOverride()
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
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        return;

    B9:
        UnresolvedCall();
    }

    public override void OnGraphStop(Playable playable)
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
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        return;

    B9:
        UnresolvedCall();
    }

    public override void OnPlayableDestroy(Playable playable)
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
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        return;

    B9:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w9 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B65;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B65;

    B6:
        if (x8 == 0) goto B65;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B62;
        goto B14;

    B11:

    B12:

    B13:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp x8, w0, sxtw
        if (ArmCondition.GE) goto B58;

    B14:
        if (x8 == 0) goto B66;
        // cmp x27, x8
        if (ArmCondition.GE) goto B58;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B13;
        if (x8 == 0) goto B66;
        // cmp x27, x9
        if (ArmCondition.HS) goto B67;
        if (x8 == 0) goto B66;
        if (x8 == 0) goto B22;
        // cmp w12, w11
        if (ArmCondition.HS) goto B30;

    B22:
        if (w8 != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x8 == 0) goto B66;
        // cmp x27, x9
        if (ArmCondition.HS) goto B67;
        if (w8 == 0) goto B32;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        goto B37;

    B30:
        // cmp x10, x9
        if (w8 != 0) goto B24;
        goto B23;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;

    B33:
        if (x24 == 0) goto B66;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B66;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if ((w0 & (1UL << 0)) == 0) goto B37;
        goto B54;

    B37:
        _ = UnityEngine.Time.frameCount;
        if (x26 == 0) goto B66;
        // cmp x27, x8
        if (ArmCondition.HS) goto B67;
        // cmp w0, w8
        if (ArmCondition.LT) goto B47;
        _ = UnityEngine.Time.frameCount;
        // cmp x27, x8
        if (ArmCondition.HS) goto B67;
        if (x23 == 0) goto B66;
        Core.Streaming.CommentTargetClip.ResolveTarget(/* … */);
        if (x26 == 0) goto B66;
        if (x0 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B68;

    B45:
        // cmp x27, x8
        if (ArmCondition.HS) goto B67;
        UnresolvedCall();

    B47:
        if (w8 == 0) goto B50;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        goto B51;

    B50:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B51:
        if (x24 == 0) goto B66;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B66;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if (w0 == 0) goto B12;

    B54:
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();

    B56:
        if (x23 == 0) goto B66;
        goto B13;

    B58:
        // fcmp s1, #0.0
        if (ArmCondition.LE) goto B62;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x20 == 0) goto B66;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x19 == 0) goto B66;
        goto B65;

    B62:
        if (x8 == 0) goto B66;
        if (x8 == 0) goto B66;

    B65:
        return;

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetCanvas(StreamingLiveCheerMessageCanvas canvas)
    {
        TailCall(Unresolved);
    }

    public void SetClips(TimelineClip[] clips)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void SetStageRoot(Transform stageRoot)
    {
        TailCall(Unresolved);
    }

}
