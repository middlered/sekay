// Sekai.Core.Streaming.VirtualItemTargetMixerBehaviour
namespace Sekai.Core.Streaming;

class VirtualItemTargetMixerBehaviour
{
    public VirtualItemTargetMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private void ClearOverride()
    {
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        TailCall(Unresolved);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public override void OnGraphStop(Playable playable)
    {
        TailCall(Sekai.Core.Streaming.VirtualItemTargetMixerBehaviour.ClearOverride);
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        TailCall(Sekai.Core.Streaming.VirtualItemTargetMixerBehaviour.ClearOverride);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B143;
        if (x8 == 0) goto B143;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B95;
        goto B10;

    B66:

    B67:

    B68:

    B69:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp x8, w0, sxtw
        if (ArmCondition.GE) goto B91;

    B10:
        if (x8 == 0) goto B61;
        // cmp x24, x8
        if (ArmCondition.GE) goto B91;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B69;
        if (x8 == 0) goto B61;
        // cmp x24, x9
        if (ArmCondition.HS) goto B62;
        if (x8 == 0) goto B61;
        if (x8 == 0) goto B75;
        // cmp w12, w11
        if (ArmCondition.HS) goto B78;

    B75:
        if (w8 != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B68;
        // fcmp s0, s12
        if (x8 == 0) goto B61;
        // cmp x24, x9
        if (ArmCondition.HS) goto B62;
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B79;
        goto B82;

    B78:
        // cmp x10, x9
        if (w8 != 0) goto B20;
        goto B19;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B82;

    B79:
        if (x25 == 0) goto B61;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B61;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if ((w0 & (1UL << 0)) == 0) goto B82;
        goto B49;

    B82:
        _ = UnityEngine.Time.frameCount;
        if (x28 == 0) goto B61;
        // cmp x24, x8
        if (ArmCondition.HS) goto B62;
        // cmp w0, w8
        if (ArmCondition.LT) goto B42;
        _ = UnityEngine.Time.frameCount;
        // cmp x24, x8
        if (ArmCondition.HS) goto B62;
        if (x23 == 0) goto B61;
        Core.Streaming.VirtualItemTargetClip.ResolveTarget(/* … */);
        if (x28 == 0) goto B61;
        if (x0 == 0) goto B86;
        UnresolvedCall();
        if (x0 == 0) goto B63;

    B86:
        // cmp x24, x8
        if (ArmCondition.HS) goto B62;
        UnresolvedCall();

    B42:
        if (w8 == 0) goto B45;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;
        goto B87;

    B45:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;

    B87:
        if (x25 == 0) goto B61;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B61;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if (w0 == 0) goto B67;

    B49:
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B90;
        UnresolvedCall();

    B90:
        if (x23 == 0) goto B61;
        goto B68;

    B91:
        if ((w26 & (1UL << 31)) != 0) goto B95;
        // fcmp s2, #0.0
        if (ArmCondition.LE) goto B96;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x20 == 0) goto B61;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x20 == 0) goto B61;
        goto B97;

    B95:
        Core.Streaming.VirtualItemTargetMixerBehaviour.ClearOverride(/* … */);
        goto B143;

    B96:
        if (x20 == 0) goto B61;
        if (x8 == 0) goto B61;

    B97:
        if (x8 == 0) goto B61;
        // cmp w26, w9
        if (ArmCondition.HS) goto B62;
        if (x8 == 0) goto B61;
        if (x20 == 0) goto B103;
        // cmp w10, w9
        if (ArmCondition.LO) goto B144;
        // cmp x8, x1
        if (ArmCondition.NE) goto B144;

    B103:
        if (x8 == 0) goto B61;
        // cmp w26, w9
        if (ArmCondition.HS) goto B62;
        if (x9 == 0) goto B61;
        // cmp w26, w10
        if (ArmCondition.HS) goto B62;
        if (x22 == 0) goto B61;
        Core.Streaming.StreamingLiveTargetAreaSet.Refresh(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B110;
        UnresolvedCall();

    B110:
        if (x8 == 0) goto B113;
        if (w8 == 0) goto B113;
        goto B51;

    B113:

    B51:
        if (x23 == 0) goto B61;
        // cmp w8, #0
        UnresolvedCall();
        if (x20 == 0) goto B61;
        // cmp w8, #1
        if (ArmCondition.NE) goto B117;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B117:
        if (x22 == 0) goto B61;
        if (x8 == 0) goto B61;
        // cmp w26, w9
        if (ArmCondition.HS) goto B62;
        // cmp w9, #2
        if (ArmCondition.NE) goto B128;
        if (x22 == 0) goto B61;
        if ((w8 & (1UL << 0)) != 0) goto B124;
        UnresolvedCall();

    B124:
        if (x8 == 0) goto B128;
        if (w8 == 0) goto B128;
        Core.Streaming.StreamingLiveTargetAreaSet.Refresh(/* … */);
        if (x0 == 0) goto B61;
        goto B130;

    B128:
        if (x0 == 0) goto B61;

    B130:
        UnresolvedCall();
        if (x8 == 0) goto B61;
        // cmp w26, w9
        if (ArmCondition.HS) goto B62;
        // cmp w9, #1
        if (ArmCondition.NE) goto B140;
        if (x20 == 0) goto B61;
        if ((w8 & (1UL << 0)) != 0) goto B136;
        UnresolvedCall();

    B136:
        if (x8 == 0) goto B140;
        if (w8 == 0) goto B140;
        Core.Streaming.StreamingLiveTargetAreaSet.Refresh(/* … */);
        if (x0 == 0) goto B61;
        goto B142;

    B140:
        if (x0 == 0) goto B61;

    B142:
        UnresolvedCall();

    B143:
        return;

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();

    B144:
        UnresolvedCall();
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
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B45;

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
        if (x23 == 0) goto B4;

    B20:
        UnresolvedCall();
        CallConstructor<Core.Streaming.StreamingLiveTargetAreaSet>(/* … */);
        if (x21 == 0) goto B4;
        if (x24 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B47;

    B23:
        // cmp w26, w8
        if (ArmCondition.HS) goto B46;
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
        if (x23 == 0) goto B4;

    B30:
        UnresolvedCall();
        CallConstructor<Core.Streaming.StreamingLiveTargetAreaSet>(/* … */);
        if (x21 == 0) goto B4;
        if (x24 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B47;

    B33:
        // cmp w26, w8
        if (ArmCondition.HS) goto B46;
        UnresolvedCall();
        if (w8 == 0) goto B37;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B38;
        goto B40;

    B37:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B40;

    B38:
        if (x23 == 0) goto B4;

    B40:
        UnresolvedCall();
        CallConstructor<Core.Streaming.StreamingLiveTargetAreaSet>(/* … */);
        if (x21 == 0) goto B4;
        if (x23 == 0) goto B43;
        UnresolvedCall();
        if (x0 == 0) goto B47;

    B43:
        // cmp w26, w8
        if (ArmCondition.HS) goto B46;
        UnresolvedCall();
        // cmp w26, w8
        if (ArmCondition.LT) goto B10;

    B45:
        return;

    B4:
        UnresolvedCall();

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetResourceAdapter(ResourceAdapter resourceAdapter)
    {
        TailCall(Unresolved);
    }

    public void SetStageRoot(Transform stageRoot)
    {
        TailCall(Unresolved);
    }

}
