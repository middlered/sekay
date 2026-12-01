// Sekai.Core.Streaming.CameraResetTargetMixerBehaviour
namespace Sekai.Core.Streaming;

class CameraResetTargetMixerBehaviour
{
    public CameraResetTargetMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private void ApplyTargetOffset(Vector3 position)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B4:
        return;

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B8:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B4;
        if (x20 == 0) goto B4;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        return;

    B18:
        UnresolvedCall();
    }

    private IVirtualLiveCamera GetCamera()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B9;
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public override void OnGraphStart(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B5;
        System.Array.Clear(/* … */);

    B5:
        if (x0 == 0) goto B7;
        TailCall(System.Array.Clear);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public override void OnGraphStop(Playable playable)
    {
        TailCall(Sekai.Core.Streaming.CameraResetTargetMixerBehaviour.RestoreTargetOffset);
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        TailCall(Sekai.Core.Streaming.CameraResetTargetMixerBehaviour.RestoreTargetOffset);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B63;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B63;

    B6:
        if (x8 == 0) goto B63;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B62;
        goto B16;

    B11:
        if (x23 == 0) goto B64;
        Core.Streaming.CameraResetTargetMixerBehaviour.WarnTargetUnresolvedOnce(/* … */);

    B13:

    B14:

    B15:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp x8, w0, sxtw
        if (ArmCondition.GE) goto B59;

    B16:
        if (x8 == 0) goto B64;
        // cmp x28, x8
        if (ArmCondition.GE) goto B59;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B15;
        if (x8 == 0) goto B64;
        // cmp x28, x9
        if (ArmCondition.HS) goto B65;
        if (x8 == 0) goto B64;
        if (x8 == 0) goto B24;
        // cmp w12, w11
        if (ArmCondition.HS) goto B32;

    B24:
        if (w8 != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x8 == 0) goto B64;
        // cmp x28, x9
        if (ArmCondition.HS) goto B65;
        if (w8 == 0) goto B34;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        goto B38;

    B32:
        // cmp x10, x9
        if (w8 != 0) goto B26;
        goto B25;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B38;

    B35:
        if (x24 == 0) goto B64;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B64;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if ((w0 & (1UL << 0)) != 0) goto B55;

    B38:
        _ = UnityEngine.Time.frameCount;
        if (x26 == 0) goto B64;
        // cmp x28, x8
        if (ArmCondition.HS) goto B65;
        // cmp w0, w8
        if (ArmCondition.LT) goto B49;
        _ = UnityEngine.Time.frameCount;
        // cmp x28, x8
        if (ArmCondition.HS) goto B65;
        if (x0 == 0) goto B64;
        Core.Streaming.StreamingLiveController.GetStageRoot(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B64;
        Core.Streaming.CameraResetTargetClip.ResolveTarget(/* … */);
        if (x26 == 0) goto B64;
        if (x0 == 0) goto B47;
        UnresolvedCall();
        if (x0 == 0) goto B66;

    B47:
        // cmp x28, x8
        if (ArmCondition.HS) goto B65;
        UnresolvedCall();

    B49:
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x24 == 0) goto B64;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B64;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B55:
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();

    B57:
        if (x23 == 0) goto B64;
        goto B13;

    B59:
        // fcmp s1, #0.0
        if (ArmCondition.LE) goto B61;
        Core.Streaming.CameraResetTargetMixerBehaviour.ApplyTargetOffset(/* … */);
        goto B63;

    B61:
        if ((w24 & (1UL << 0)) != 0) goto B63;

    B62:
        Core.Streaming.CameraResetTargetMixerBehaviour.RestoreTargetOffset(/* … */);

    B63:
        return;

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();

    B66:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RestoreTargetOffset(bool forceClearOverrideFlag = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B21;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        goto B21;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B13:
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B21;
        if (x21 == 0) goto B21;
        _ = Core.Streaming.StreamingLiveController.StageCenterPosition;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B25;

    B21:
        if ((w20 & (1UL << 0)) == 0) goto B23;

    B22:

    B23:
        return;

    B24:

    B25:
        CallIndirect(x8);
        goto B22;

    B26:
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

    public void SetController(StreamingLiveController controller)
    {
        TailCall(Unresolved);
    }

    public void SetStageRoot(Transform stageRoot)
    {
        TailCall(Unresolved);
    }

    private void WarnTargetUnresolvedOnce(string objectPath)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (x19 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x19 != 0) goto B2;

    B5:
        if (x0 == 0) goto B16;

    B6:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (w0 == 0) goto B11;
        if (x19 == 0) goto B16;
        if (w8 == 0) goto B12;
        System.String.Concat(/* … */);
        if (w9 == 0) goto B15;
        TailCall(UnityEngine.Debug.LogWarning);

    B11:
        return;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(UnityEngine.Debug.LogWarning);

    B15:
        UnresolvedCall();
        TailCall(UnityEngine.Debug.LogWarning);

    B16:
        UnresolvedCall();
    }

}
