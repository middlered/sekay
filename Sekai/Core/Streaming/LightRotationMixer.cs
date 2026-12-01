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
        if (x8 == 0) goto B129;
        // cmp w9, #1
        if (ArmCondition.LT) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B129;
        // cmp w9, #1
        if (ArmCondition.LT) goto B12;
        UnresolvedCall();

    B12:
        if (x8 == 0) goto B129;
        // cmp w9, #1
        if (ArmCondition.LT) goto B15;
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B129;
        goto B107;

    B17:
        // cmp w8, #1
        if (ArmCondition.GE) goto B80;

    B106:

    B19:
        if (x8 == 0) goto B129;

    B107:
        // cmp w22, w8
        if (ArmCondition.GE) goto B130;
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
        if (x8 == 0) goto B129;
        if (x23 == 0) goto B17;
        goto B111;

    B110:
        UnityEngine.AnimationCurve.Evaluate(/* … */);

    B27:
        if (x8 == 0) goto B129;

    B111:
        // cmp x24, x8
        if (ArmCondition.GE) goto B106;
        if (x8 == 0) goto B129;
        // cmp x24, x9
        if (ArmCondition.HS) goto B82;
        Core.Streaming.LightRotationBehaviour.LogGroupCurveDataNullOnce(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;
        Core.Streaming.LightRotationBehaviour.LogRotationCurvesNullOnce(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;
        if (x8 == 0) goto B129;
        if (x8 == 0) goto B129;
        // cmp x24, x9
        if (ArmCondition.GE) goto B43;
        if (x8 == 0) goto B129;
        Core.Streaming.LightRotationBehaviour.GetEvaluateTimeForCurve(/* … */);
        if (x25 == 0) goto B129;
        UnityEngine.AnimationCurve.Evaluate(/* … */);

    B43:
        if (x8 == 0) goto B129;
        // cmp x24, x9
        if (ArmCondition.HS) goto B82;
        Core.Streaming.LightRotationBehaviour.LogGroupCurveDataNullOnce(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B57;
        Core.Streaming.LightRotationBehaviour.LogRotationCurvesNullOnce(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B57;
        if (x8 == 0) goto B129;
        if (x8 == 0) goto B129;
        // cmp x24, x9
        if (ArmCondition.GE) goto B57;
        if (x8 == 0) goto B129;
        Core.Streaming.LightRotationBehaviour.GetEvaluateTimeForCurve(/* … */);
        if (x25 == 0) goto B129;
        UnityEngine.AnimationCurve.Evaluate(/* … */);

    B57:
        if (x8 == 0) goto B129;
        // cmp x24, x9
        if (ArmCondition.HS) goto B82;
        Core.Streaming.LightRotationBehaviour.LogGroupCurveDataNullOnce(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        Core.Streaming.LightRotationBehaviour.LogRotationCurvesNullOnce(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        if (x8 == 0) goto B129;
        if (x8 == 0) goto B129;
        // cmp x24, x9
        if (ArmCondition.GE) goto B27;
        if (x8 == 0) goto B129;
        Core.Streaming.LightRotationBehaviour.GetEvaluateTimeForCurve(/* … */);
        if (x25 != 0) goto B110;

    B129:
        UnresolvedCall();

    B130:
        if (w26 == 0) goto B79;
        if (x0 == 0) goto B129;
        Core.Streaming.MeshLightGroup.SetNormalizedPan(/* … */);
        if (x0 == 0) goto B129;
        Core.Streaming.MeshLightGroup.SetNormalizedTilt(/* … */);
        if (x8 == 0) goto B129;
        if (x20 == 0) goto B129;
        if (x19 == 0) goto B79;
        if (x8 == 0) goto B79;

    B90:
        // cmp x21, x9
        if (ArmCondition.GE) goto B79;
        // cmp x21, x9
        if (ArmCondition.GE) goto B79;
        if (x0 == 0) goto B129;
        Core.Streaming.LightRotationController.SetNormalizedZoom(/* … */);
        if (x8 != 0) goto B90;
        goto B129;

    B79:
        return;

    B80:
        if (x8 == 0) goto B129;
        if (w8 != 0) goto B129;

    B82:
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
