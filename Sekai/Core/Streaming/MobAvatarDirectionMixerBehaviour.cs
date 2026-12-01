// Sekai.Core.Streaming.MobAvatarDirectionMixerBehaviour
namespace Sekai.Core.Streaming;

class MobAvatarDirectionMixerBehaviour
{
    public MobAvatarDirectionMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnGraphStop(Playable playable)
    {
        TailCall(Sekai.Core.Streaming.MobAvatarDirectionMixerBehaviour.RestoreDirection);
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        TailCall(Sekai.Core.Streaming.MobAvatarDirectionMixerBehaviour.RestoreDirection);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w9 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B62;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B62;

    B6:
        if (x8 == 0) goto B62;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B61;
        goto B14;

    B11:

    B12:

    B13:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp x8, w0, sxtw
        if (ArmCondition.GE) goto B57;

    B14:
        if (x8 == 0) goto B63;
        // cmp x28, x8
        if (ArmCondition.GE) goto B57;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B13;
        if (x8 == 0) goto B63;
        // cmp x28, x9
        if (ArmCondition.HS) goto B64;
        if (x8 == 0) goto B63;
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
        if (x8 == 0) goto B63;
        // cmp x28, x9
        if (ArmCondition.HS) goto B64;
        if (w8 == 0) goto B32;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        goto B36;

    B30:
        // cmp x10, x9
        if (w8 != 0) goto B24;
        goto B23;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B36;

    B33:
        if (x24 == 0) goto B63;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B63;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if ((w0 & (1UL << 0)) != 0) goto B53;

    B36:
        _ = UnityEngine.Time.frameCount;
        if (x26 == 0) goto B63;
        // cmp x28, x8
        if (ArmCondition.HS) goto B64;
        // cmp w0, w8
        if (ArmCondition.LT) goto B46;
        _ = UnityEngine.Time.frameCount;
        // cmp x28, x8
        if (ArmCondition.HS) goto B64;
        if (x23 == 0) goto B63;
        Core.Streaming.MobAvatarDirectionClip.ResolveTarget(/* … */);
        if (x26 == 0) goto B63;
        if (x0 == 0) goto B44;
        UnresolvedCall();
        if (x0 == 0) goto B65;

    B44:
        // cmp x28, x8
        if (ArmCondition.HS) goto B64;
        UnresolvedCall();

    B46:
        if (w8 == 0) goto B49;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        goto B50;

    B49:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B50:
        if (x24 == 0) goto B63;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B63;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if (w0 == 0) goto B12;

    B53:
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        if (x23 == 0) goto B63;
        goto B13;

    B57:
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B61;
        if (x0 == 0) goto B63;
        _ = Core.Streaming.StreamingLiveController.MobAvatarManager;
        if (x0 == 0) goto B63;
        Core.Streaming.MobAvatarManager.SetDirection(/* … */);
        goto B62;

    B61:
        Core.Streaming.MobAvatarDirectionMixerBehaviour.RestoreDirection(/* … */);

    B62:
        return;

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RestoreDirection()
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
        if (x0 == 0) goto B10;
        _ = Core.Streaming.StreamingLiveController.MobAvatarManager;
        if (x0 == 0) goto B10;
        _ = Core.Streaming.StreamingLiveController.StageCenterPosition;
        if (x20 == 0) goto B10;
        TailCall(Sekai.Core.Streaming.MobAvatarManager.SetDirection);

    B10:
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

}
