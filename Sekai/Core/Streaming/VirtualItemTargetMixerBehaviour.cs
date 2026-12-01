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
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B4;

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public override void OnGraphStop(Playable playable)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B4;

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B4;

    B3:
        return;

    B4:
        UnresolvedCall();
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
        if (x8 == 0) goto B60;
        if (x8 == 0) goto B60;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B57;
        goto B10;

    B8:

    B9:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp x8, w0, sxtw
        if (ArmCondition.GE) goto B53;

    B10:
        if (x8 == 0) goto B61;
        // cmp x28, x8
        if (ArmCondition.GE) goto B53;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B9;
        if (x8 == 0) goto B61;
        // cmp x28, x9
        if (ArmCondition.HS) goto B62;
        if (x8 == 0) goto B61;
        if (x8 == 0) goto B18;
        // cmp w12, w11
        if (ArmCondition.HS) goto B26;

    B18:
        if (w8 != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x8 == 0) goto B61;
        // cmp x28, x9
        if (ArmCondition.HS) goto B62;
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        goto B32;

    B26:
        // cmp x10, x9
        if (w8 != 0) goto B20;
        goto B19;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;

    B29:
        if (x24 == 0) goto B61;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B61;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if ((w0 & (1UL << 0)) != 0) goto B49;

    B32:
        _ = UnityEngine.Time.frameCount;
        if (x26 == 0) goto B61;
        // cmp x28, x8
        if (ArmCondition.HS) goto B62;
        // cmp w0, w8
        if (ArmCondition.LT) goto B42;
        _ = UnityEngine.Time.frameCount;
        // cmp x28, x8
        if (ArmCondition.HS) goto B62;
        if (x23 == 0) goto B61;
        Core.Streaming.VirtualItemTargetClip.ResolveTarget(/* … */);
        if (x26 == 0) goto B61;
        if (x0 == 0) goto B40;
        UnresolvedCall();
        if (x0 == 0) goto B63;

    B40:
        // cmp x28, x8
        if (ArmCondition.HS) goto B62;
        UnresolvedCall();

    B42:
        if (w8 == 0) goto B45;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        goto B46;

    B45:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B46:
        if (x24 == 0) goto B61;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B61;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if (w0 == 0) goto B9;

    B49:
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();

    B51:
        if (x23 == 0) goto B61;
        goto B9;

    B53:
        // fcmp s1, #0.0
        if (ArmCondition.LE) goto B57;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x20 == 0) goto B61;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x19 == 0) goto B61;
        goto B60;

    B57:
        if (x8 == 0) goto B61;
        if (x8 == 0) goto B61;

    B60:
        return;

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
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

    public void SetResourceAdapter(ResourceAdapter resourceAdapter)
    {
        TailCall(Unresolved);
    }

    public void SetStageRoot(Transform stageRoot)
    {
        TailCall(Unresolved);
    }

}
