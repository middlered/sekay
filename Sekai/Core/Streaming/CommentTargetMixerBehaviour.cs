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

    B8:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x22 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x23 == 0) goto B9;
        if (x8 == 0) goto B9;
        return;

    B9:
        UnresolvedCall();
    }

    public override void OnGraphStop(Playable playable)
    {
        TailCall(Sekai.Core.Streaming.CommentTargetMixerBehaviour.ClearOverride);
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        TailCall(Sekai.Core.Streaming.CommentTargetMixerBehaviour.ClearOverride);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w9 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B116;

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
        if ((w0 & (1UL << 0)) != 0) goto B116;

    B6:
        if (x8 == 0) goto B116;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B93;
        goto B14;

    B11:

    B12:

    B71:

    B72:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp x8, w0, sxtw
        if (ArmCondition.GE) goto B89;

    B14:
        if (x8 == 0) goto B66;
        // cmp x24, x8
        if (ArmCondition.GE) goto B89;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B72;
        if (x8 == 0) goto B66;
        // cmp x24, x9
        if (ArmCondition.HS) goto B67;
        if (x8 == 0) goto B66;
        if (x8 == 0) goto B77;
        // cmp w12, w11
        if (ArmCondition.HS) goto B80;

    B77:
        if (w8 != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B71;
        // fcmp s0, s12
        if (x8 == 0) goto B66;
        // cmp x24, x9
        if (ArmCondition.HS) goto B67;
        if (w8 == 0) goto B32;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B81;
        goto B82;

    B80:
        // cmp x10, x9
        if (w8 != 0) goto B24;
        goto B23;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B82;

    B81:
        if (x25 == 0) goto B66;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B66;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if ((w0 & (1UL << 0)) == 0) goto B82;
        goto B54;

    B82:
        _ = UnityEngine.Time.frameCount;
        if (x27 == 0) goto B66;
        // cmp x24, x8
        if (ArmCondition.HS) goto B67;
        // cmp w0, w8
        if (ArmCondition.LT) goto B87;
        _ = UnityEngine.Time.frameCount;
        // cmp x24, x8
        if (ArmCondition.HS) goto B67;
        if (x23 == 0) goto B66;
        Core.Streaming.CommentTargetClip.ResolveTarget(/* … */);
        if (x27 == 0) goto B66;
        if (x0 == 0) goto B86;
        UnresolvedCall();
        if (x0 == 0) goto B68;

    B86:
        // cmp x24, x8
        if (ArmCondition.HS) goto B67;
        UnresolvedCall();

    B87:
        if (w8 == 0) goto B50;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        goto B88;

    B50:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B88:
        if (x25 == 0) goto B66;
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
        goto B71;

    B89:
        if ((w26 & (1UL << 31)) != 0) goto B93;
        // fcmp s2, #0.0
        if (ArmCondition.LE) goto B94;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x20 == 0) goto B66;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x20 == 0) goto B66;
        goto B95;

    B93:
        Core.Streaming.CommentTargetMixerBehaviour.ClearOverride(/* … */);
        goto B116;

    B94:
        if (x20 == 0) goto B66;
        if (x8 == 0) goto B66;

    B95:
        if (x8 == 0) goto B66;
        // cmp w26, w9
        if (ArmCondition.HS) goto B67;
        if (x8 == 0) goto B66;
        if (x20 == 0) goto B101;
        // cmp w10, w9
        if (ArmCondition.LO) goto B117;
        // cmp x8, x1
        if (ArmCondition.NE) goto B117;

    B101:
        if (x8 == 0) goto B66;
        // cmp w26, w9
        if (ArmCondition.HS) goto B67;
        if (x9 == 0) goto B66;
        // cmp w26, w10
        if (ArmCondition.HS) goto B67;
        if (x21 == 0) goto B66;
        Core.Streaming.StreamingLiveTargetAreaSet.Refresh(/* … */);
        _ = Core.Streaming.StreamingLiveTargetAreaSet.IsEmpty;
        if (x22 == 0) goto B66;
        // cmp w0, #0
        UnresolvedCall();
        if (x8 == 0) goto B66;
        // cmp w26, w9
        if (ArmCondition.HS) goto B67;
        if (x9 == 0) goto B66;
        // cmp w26, w10
        if (ArmCondition.HS) goto B67;
        if (x21 == 0) goto B66;
        Core.Streaming.StreamingLiveTargetAreaSet.Refresh(/* … */);
        _ = Core.Streaming.StreamingLiveTargetAreaSet.IsEmpty;
        if (x22 == 0) goto B66;
        // cmp w0, #0
        UnresolvedCall();
        if (x20 == 0) goto B66;
        if (x8 == 0) goto B66;

    B116:
        return;

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();
        UnresolvedCall();

    B117:
        UnresolvedCall();
    }

    public void SetCanvas(StreamingLiveCheerMessageCanvas canvas)
    {
        TailCall(Unresolved);
    }

    public void SetClips(TimelineClip[] clips)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if (x19 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B35;

    B10:
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B13;
        // cmp w12, w11
        if (ArmCondition.HS) goto B16;

    B13:
        if (w8 == 0) goto B17;

    B14:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;
        goto B20;

    B16:
        // cmp x10, x9
        if (w8 != 0) goto B14;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B18:
        if (x22 == 0) goto B4;

    B20:
        UnresolvedCall();
        CallConstructor<Core.Streaming.StreamingLiveTargetAreaSet>(/* … */);
        if (x20 == 0) goto B4;
        if (x23 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B23:
        // cmp w25, w8
        if (ArmCondition.HS) goto B36;
        UnresolvedCall();
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B28;
        goto B30;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B28:
        if (x22 == 0) goto B4;

    B30:
        UnresolvedCall();
        CallConstructor<Core.Streaming.StreamingLiveTargetAreaSet>(/* … */);
        if (x20 == 0) goto B4;
        if (x22 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B33:
        // cmp w25, w8
        if (ArmCondition.HS) goto B36;
        UnresolvedCall();
        // cmp w25, w8
        if (ArmCondition.LT) goto B10;

    B35:
        return;

    B4:
        UnresolvedCall();

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetStageRoot(Transform stageRoot)
    {
        TailCall(Unresolved);
    }

}
