// Sekai.Core.Streaming.LightRotationMixer
namespace Sekai.Core.Streaming;

class LightRotationMixer
{
    public LightRotationMixer()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B97;
        if (w9 == 0) goto B98;

    B96:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B79;

    B97:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B96;

    B98:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B79;

    B6:
        if (x8 == 0) goto B83;
        // cmp w9, #1
        if (ArmCondition.LT) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B83;
        // cmp w9, #1
        if (ArmCondition.LT) goto B12;
        UnresolvedCall();

    B12:
        if (x8 == 0) goto B83;
        // cmp w9, #1
        if (ArmCondition.LT) goto B15;
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B83;
        goto B20;

    B17:
        // cmp w8, #1
        if (ArmCondition.GE) goto B80;

    B18:

    B19:
        if (x8 == 0) goto B83;

    B20:
        // cmp w23, w8
        if (ArmCondition.GE) goto B71;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B19;
        UnityEngine.Playables.PlayableExtensions.GetInput<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w9 != 0) goto B101;
        UnresolvedCall();

    B101:
        UnityEngine.Playables.ScriptPlayable<object>.op_Explicit(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B83;
        if (x24 == 0) goto B17;
        goto B28;

    B27:
        if (x8 == 0) goto B83;

    B28:
        // cmp x21, x8
        if (ArmCondition.GE) goto B18;
        if (x8 == 0) goto B83;
        // cmp x21, x9
        if (ArmCondition.HS) goto B82;
        if ((w8 & (1UL << 0)) == 0) goto B35;
        if (w8 == 0) goto B36;

    B33:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        goto B43;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;

    B37:
        if (x8 == 0) goto B83;
        if (x8 == 0) goto B83;
        // cmp x21, x9
        if (ArmCondition.GE) goto B43;
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B83;
        UnityEngine.AnimationCurve.Evaluate(/* … */);

    B43:
        if (x8 == 0) goto B83;
        // cmp x21, x9
        if (ArmCondition.HS) goto B82;
        if ((w8 & (1UL << 0)) == 0) goto B103;
        if (w9 == 0) goto B104;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B51;
        goto B57;

    B103:
        UnresolvedCall();
        if (w9 != 0) goto B2;

    B104:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B57;

    B51:
        if (x8 == 0) goto B83;
        if (x8 == 0) goto B83;
        // cmp x21, x9
        if (ArmCondition.GE) goto B57;
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B83;
        UnityEngine.AnimationCurve.Evaluate(/* … */);

    B57:
        if (x8 == 0) goto B83;
        // cmp x21, x9
        if (ArmCondition.HS) goto B82;
        if ((w8 & (1UL << 0)) == 0) goto B63;
        if (w8 == 0) goto B64;

    B61:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        goto B65;

    B63:
        UnresolvedCall();
        if (w8 != 0) goto B61;

    B64:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B65:
        if (x8 == 0) goto B83;
        if (x8 == 0) goto B83;
        // cmp x21, x9
        if (ArmCondition.GE) goto B27;
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B83;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        goto B27;

    B71:
        if (w8 == 0) goto B79;
        if (x0 == 0) goto B83;
        Core.Streaming.MeshLightGroup.SetNormalizedPan(/* … */);
        if (x0 == 0) goto B83;
        Core.Streaming.MeshLightGroup.SetNormalizedTilt(/* … */);
        if (x8 == 0) goto B83;
        if (x20 == 0) goto B83;
        if (x19 == 0) goto B79;
        if (x8 == 0) goto B79;

    B90:
        // cmp x21, x9
        if (ArmCondition.GE) goto B79;
        // cmp x21, x9
        if (ArmCondition.GE) goto B79;
        if (x0 == 0) goto B83;
        Core.Streaming.LightRotationController.SetNormalizedZoom(/* … */);
        if (x8 != 0) goto B90;
        goto B83;

    B79:
        return;

    B80:
        if (x8 == 0) goto B83;
        if (w8 != 0) goto B83;

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();
    }

    private void ResetArrayValue(float[] array)
    {
        if (x1 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        TailCall(Unresolved);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void SetUp()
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        UnresolvedCall();
        TailCall(Unresolved);

    B10:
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

    public MeshLightGroup get_MeshLightGroup()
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

    public void set_MeshLightGroup(MeshLightGroup value)
    {
        TailCall(Unresolved);
    }

}
