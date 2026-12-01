// Sekai.Core.Streaming.LightColorBehaviour
namespace Sekai.Core.Streaming;

class LightColorBehaviour
{
    public LightColorBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private float GetAnimationDuration()
    {
        if (x8 == 0) goto B8;
        // cmp w9, #1
        if (ArmCondition.LE) goto B14;
        // cmp w9, #2
        if (ArmCondition.EQ) goto B5;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B7;
        // cmp w9, #4
        if (ArmCondition.NE) goto B3;
        return Result();

    B14:
        if (w9 == 0) goto B3;
        // cmp w9, #1
        if (ArmCondition.NE) goto B3;
        return Result();

    B3:
        return Result();

    B5:
        if (x8 == 0) goto B8;
        return Result();

    B7:
        Core.Streaming.LightColorBehaviour.GetGroupCurveDuration(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public float GetColorB(int lightIndex, double clipTime)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B6:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w9, w20
        if (ArmCondition.LE) goto B13;
        if (ArmCondition.LS) goto B15;
        if (x8 == 0) goto B14;
        Core.Streaming.LightColorBehaviour.GetEvaluateTimeForCurve(/* … */);
        if (x20 == 0) goto B14;
        TailCall(UnityEngine.AnimationCurve.Evaluate);

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public float GetColorG(int lightIndex, double clipTime)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B6:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w9, w20
        if (ArmCondition.LE) goto B13;
        if (ArmCondition.LS) goto B15;
        if (x8 == 0) goto B14;
        Core.Streaming.LightColorBehaviour.GetEvaluateTimeForCurve(/* … */);
        if (x20 == 0) goto B14;
        TailCall(UnityEngine.AnimationCurve.Evaluate);

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public float GetColorR(int lightIndex, double clipTime)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B6:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w9, w20
        if (ArmCondition.LE) goto B13;
        if (ArmCondition.LS) goto B15;
        if (x8 == 0) goto B14;
        Core.Streaming.LightColorBehaviour.GetEvaluateTimeForCurve(/* … */);
        if (x20 == 0) goto B14;
        TailCall(UnityEngine.AnimationCurve.Evaluate);

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public Color GetColorValue(int allLightCount, int lightIndex, double clipTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B46:
        // cmp w8, #1
        if (ArmCondition.NE) goto B49;
        Core.Streaming.LightColorBehaviour.IsOverrideIndex(/* … */);
        if (w0 == 0) goto B49;
        Core.Streaming.LightColorBehaviour.GetOverrideColorValue(/* … */);
        goto B43;

    B49:
        if (w8 == 0) goto B53;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B54;

    B51:
        if ((w8 & (1UL << 0)) == 0) goto B57;
        goto B43;

    B53:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B51;

    B54:
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B56;
        // cmp w8, w20
        if (ArmCondition.LE) goto B56;
        Core.Streaming.LightColorBehaviour.GetColorR(/* … */);
        Core.Streaming.LightColorBehaviour.GetColorG(/* … */);
        Core.Streaming.LightColorBehaviour.GetColorB(/* … */);
        // fcmp s10, s0
        // fcmp s1, s9
        // fcmp s2, s9
        // fcmp s11, #0.0
        if (ArmCondition.NE) goto B28;
        goto B43;

    B56:
        goto B43;

    B57:
        // cmp x8, #0
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        // cmp x8, #0
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        if (w9 != 0) goto B59;
        UnresolvedCall();

    B59:
        UnityEngine.Debug.LogError(/* … */);

    B43:
        return Result();

    B28:
        // fcmp s11, s10
        // fcmp s11, s9
        // fcmp s9, #0.0
        if (ArmCondition.NE) goto B30;
        goto B43;

    B30:
        // fcmp s0, #0.0
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        // fcmp s0, s1
        // cmp w8, #1
        if (ArmCondition.LE) goto B36;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B63;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B64;
        // cmp w8, #4
        if (ArmCondition.NE) goto B38;
        goto B43;

    B36:
        if (w8 == 0) goto B65;
        // cmp w8, #1
        if (ArmCondition.NE) goto B38;
        goto B43;

    B63:
        goto B43;

    B64:
        goto B43;

    B65:
        goto B43;

    B38:
        goto B43;

    B22:
        UnresolvedCall();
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

    private float GetGroupCurveDuration()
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
        if (x8 == 0) goto B15;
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

    public float GetLoopDuration(double clipTimeScale)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if (x8 == 0) goto B14;
        // cmp w9, #1
        if (ArmCondition.LE) goto B22;
        // cmp w9, #2
        if (ArmCondition.EQ) goto B7;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B29;
        // cmp w9, #4
        if (ArmCondition.EQ) goto B12;
        goto B26;

    B21:
        TailCall(Sekai.Core.Streaming.LightColorBehaviour.GetGroupCurveDuration);

    B22:
        if (w9 == 0) goto B26;
        // cmp w9, #1
        if (ArmCondition.NE) goto B26;
        // cmp w8, #4
        if (ArmCondition.NE) goto B11;
        goto B12;

    B26:
        // cmp w8, #4
        if (ArmCondition.NE) goto B11;
        goto B12;

    B7:
        if (x9 == 0) goto B14;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B12;

    B11:
        // cmp w8, #2
        return Result();

    B29:
        Core.Streaming.LightColorBehaviour.GetGroupCurveDuration(/* … */);
        if (x8 == 0) goto B14;
        // cmp w8, #4
        if (ArmCondition.NE) goto B11;

    B12:
        if (x8 == 0) goto B14;
        return Result();

    B14:
        UnresolvedCall();
    }

    private Color GetOverrideColorValue(int allLightCount, int lightIndex, float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Core.Streaming.LightColorBehaviour.GetOverrideIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B8;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        return Result();

    B8:
        return Result();

    B22:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B46;
        // cmp w8, #1
        if (ArmCondition.NE) goto B31;
        // cmp w9, #2
        if (ArmCondition.NE) goto B32;
        goto B35;

    B46:
        if (x10 == 0) goto B20;
        // cmp w11, #1
        if (ArmCondition.LT) goto B31;

    B29:
        // cmp w12, w20
        if (ArmCondition.EQ) goto B34;
        // cmp x11, x9
        if (ArmCondition.NE) goto B29;

    B31:
        // cmp w9, #2
        if (ArmCondition.EQ) goto B35;

    B32:
        // cmp w9, #1
        if (ArmCondition.NE) goto B42;
        goto B49;

    B34:
        // cmp w9, #2
        if (ArmCondition.NE) goto B32;

    B35:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B38;
        // cmp w8, #1
        if (ArmCondition.NE) goto B40;
        goto B40;

    B38:
        if (x8 == 0) goto B20;

    B40:

    B49:

    B42:
        if (x8 == 0) goto B20;
        // cmp w9, #1
        if (ArmCondition.LE) goto B56;
        // cmp w9, #2
        if (ArmCondition.EQ) goto B14;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B60;
        // cmp w9, #4
        if (ArmCondition.NE) goto B12;
        if (x0 != 0) goto B59;
        goto B20;

    B56:
        if (w9 == 0) goto B12;
        // cmp w9, #1
        if (ArmCondition.NE) goto B12;
        goto B58;

    B12:
        goto B58;

    B14:
        if (x9 == 0) goto B20;

    B58:
        if (x0 == 0) goto B20;

    B59:
        // cmp w8, #4
        // cmp w9, #0
        UnityEngine.Gradient.Evaluate(/* … */);
        return Result();

    B60:
        Core.Streaming.LightColorBehaviour.GetGroupCurveDuration(/* … */);
        if (x8 == 0) goto B20;
        if (x0 != 0) goto B59;

    B20:
        UnresolvedCall();
    }

    private int GetOverrideIndex(int lightIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (ArmCondition.MI) goto B36;
        goto B6;

    B17:
        // cmp w21, #0
        if (ArmCondition.LE) goto B36;

    B6:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        // cmp w9, #2
        if (ArmCondition.EQ) goto B31;
        // cmp w9, #1
        if (ArmCondition.NE) goto B10;
        // cmp w10, w8
        if (ArmCondition.LE) goto B17;
        goto B10;

    B31:
        if (x11 == 0) goto B12;
        // cmp w9, #1
        if (ArmCondition.LT) goto B17;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B10;

    B33:
        // cmp x10, x8
        if (ArmCondition.EQ) goto B17;
        // cmp w12, w19
        if (ArmCondition.NE) goto B33;
        // cmp x8, x9
        if (ArmCondition.HS) goto B17;

    B10:
        return Result();

    B36:
        return Result();

    B12:
        UnresolvedCall();
    }

    private float GetSpeedByBPM()
    {
        return Result();
    }

    private void HSVToRGB(float h, float s, float v, out float r, out float g, out float b)
    {
        // fcmp s1, #0.0
        if (ArmCondition.NE) goto B19;
        return;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        // fcmp s0, s3
        // cmp w8, #1
        if (ArmCondition.LE) goto B28;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B31;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B32;
        // cmp w8, #4
        if (ArmCondition.NE) goto B34;
        return;

    B28:
        if (w8 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.NE) goto B34;
        return;

    B31:
        return;

    B32:
        return;

    B33:
        return;

    B34:
        return;
    }

    private bool IsOverrideIndex(int lightIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        goto B4;

    B14:
        if (x8 == 0) goto B9;

    B4:
        if (x0 == 0) goto B9;
        // cmp w21, w23
        if (ArmCondition.GE) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B9;
        // cmp w9, #2
        if (ArmCondition.EQ) goto B20;
        // cmp w9, #1
        if (ArmCondition.NE) goto B10;
        // cmp w10, w8
        if (ArmCondition.LE) goto B14;
        goto B10;

    B20:
        if (x11 == 0) goto B9;
        // cmp w9, #1
        if (ArmCondition.LT) goto B14;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B10;

    B28:
        // cmp x10, x8
        if (ArmCondition.EQ) goto B14;
        // cmp w12, w19
        if (ArmCondition.NE) goto B28;
        // cmp x8, x9
        if (ArmCondition.HS) goto B14;

    B10:
        // cmp w21, w23
        return Result();

    B9:
        UnresolvedCall();
    }

    public override void OnGraphStart(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnGraphStart(/* … */);
        return;
    }

    private void RGBToHSV(float r, float g, float b, out float h, out float s, out float v)
    {
        // fcmp s1, s2
        // fcmp s3, s0
        // fcmp s4, s0
        // fcmp s3, #0.0
        if (ArmCondition.NE) goto B2;
        goto B4;

    B2:
        // fcmp s3, s1
        // fcmp s3, s0
        // fcmp s0, #0.0
        if (ArmCondition.PL) goto B5;

    B4:

    B5:
        return;
    }

    private void RGBToRGBV(float r, float g, float b, out float rNorm, out float gNorm, out float bNorm, out float v)
    {
        // fcmp s1, s2
        // fcmp s3, s0
        return;
    }

    private void RGBVToRGB(float rNorm, float gNorm, float bNorm, float v, out float r, out float g, out float b)
    {
        return;
    }

}
