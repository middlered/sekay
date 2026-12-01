// Sekai.Core.Streaming.LightRotationBehaviour
namespace Sekai.Core.Streaming;

class LightRotationBehaviour
{
    public LightRotationBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private float GetEvaluateTimeForCurve(AnimationCurve curve, double clipTime)
    {
        if (x1 == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B8;
        _ = UnityEngine.AnimationCurve.length;
        // cmp w0, #1
        if (ArmCondition.LT) goto B8;
        _ = UnityEngine.AnimationCurve.keys;
        _ = UnityEngine.AnimationCurve.length;
        if (x20 == 0) goto B9;
        // cmp w8, w9
        if (ArmCondition.HS) goto B10;
        _ = UnityEngine.Keyframe.time;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B7;
        // fcmp s1, s0
        // fcmp s1, #0.0

    B7:
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public float GetLoopDuration()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B3;
        if (x9 == 0) goto B3;
        if (w9 == 0) goto B16;
        if (x8 == 0) goto B15;
        if (x21 == 0) goto B15;
        _ = UnityEngine.AnimationCurve.keys;
        _ = UnityEngine.AnimationCurve.length;
        if (x20 == 0) goto B15;
        // cmp w8, w9
        if (ArmCondition.HS) goto B16;
        _ = UnityEngine.Keyframe.time;
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public float GetPanValue(int lightIndex, double clipTime)
    {
        Core.Streaming.LightRotationBehaviour.LogGroupCurveDataNullOnce(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        Core.Streaming.LightRotationBehaviour.LogRotationCurvesNullOnce(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w9, w20
        if (ArmCondition.LE) goto B20;
        if (ArmCondition.LS) goto B15;
        if (x8 == 0) goto B14;
        Core.Streaming.LightRotationBehaviour.GetEvaluateTimeForCurve(/* … */);
        if (x20 == 0) goto B14;
        TailCall(UnityEngine.AnimationCurve.Evaluate);

    B20:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private float GetSpeedByBPM()
    {
        return Result();
    }

    public float GetTiltValue(int lightIndex, double clipTime)
    {
        Core.Streaming.LightRotationBehaviour.LogGroupCurveDataNullOnce(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        Core.Streaming.LightRotationBehaviour.LogRotationCurvesNullOnce(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w9, w20
        if (ArmCondition.LE) goto B20;
        if (ArmCondition.LS) goto B15;
        if (x8 == 0) goto B14;
        Core.Streaming.LightRotationBehaviour.GetEvaluateTimeForCurve(/* … */);
        if (x20 == 0) goto B14;
        TailCall(UnityEngine.AnimationCurve.Evaluate);

    B20:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public float GetZoomValue(int lightIndex, double clipTime)
    {
        Core.Streaming.LightRotationBehaviour.LogGroupCurveDataNullOnce(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        Core.Streaming.LightRotationBehaviour.LogRotationCurvesNullOnce(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w9, w20
        if (ArmCondition.LE) goto B20;
        if (ArmCondition.LS) goto B15;
        if (x8 == 0) goto B14;
        Core.Streaming.LightRotationBehaviour.GetEvaluateTimeForCurve(/* … */);
        if (x20 == 0) goto B14;
        TailCall(UnityEngine.AnimationCurve.Evaluate);

    B20:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private bool LogGroupCurveDataNullOnce(int lightIndex, double clipTime)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B3:
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        // cmp x8, #0
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Debug.LogError(/* … */);

    B10:
        return Result();
    }

    private bool LogRotationCurvesNullOnce(int lightIndex, double clipTime)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B6:
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B10;

    B9:
        return Result();

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        // cmp x8, #0
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Debug.LogError(/* … */);

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public override void OnGraphStart(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnGraphStart(/* … */);
        return;
    }

}
