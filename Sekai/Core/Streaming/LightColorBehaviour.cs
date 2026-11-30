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
        // cmp w9, #4
        if (ArmCondition.HI) goto B3;
        TailJumpIndirect(x11);

    B3:
        return Result();
        return Result();
        if (x8 == 0) goto B8;
        return Result();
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
        if (x0 == 0) goto B14;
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
        if (x0 == 0) goto B14;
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
        if (x0 == 0) goto B14;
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
        if (w8 == 0) goto B3;
        Core.Streaming.LightColorBehaviour.IsOverrideIndex(/* … */);
        if (w0 == 0) goto B3;
        Core.Streaming.LightColorBehaviour.GetOverrideColorValue(/* … */);
        goto B10;

    B3:
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B9;
        // cmp w8, w20
        if (ArmCondition.LE) goto B9;
        Core.Streaming.LightColorBehaviour.GetColorR(/* … */);
        Core.Streaming.LightColorBehaviour.GetColorG(/* … */);
        Core.Streaming.LightColorBehaviour.GetColorB(/* … */);
        // fcmp s11, s0
        // fcmp s1, s10
        // fcmp s2, s10
        // fcmp s9, #0.0
        if (ArmCondition.EQ) goto B8;
        // fcmp s9, s11
        // fcmp s9, s10
        // fcmp s10, #0.0
        if (ArmCondition.NE) goto B11;

    B8:
        goto B10;

    B9:

    B10:
        return Result();

    B11:
        // fcmp s0, #0.0
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        // fcmp s0, s1
        // cmp w8, #4
        if (ArmCondition.HI) goto B18;
        TailJumpIndirect(x10);
        goto B10;

    B18:
        goto B10;
        goto B10;
        goto B10;
        goto B10;

    B22:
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
        if (w8 == 0) goto B5;
        if (x8 == 0) goto B14;
        // cmp w9, #4
        if (ArmCondition.HI) goto B4;
        TailJumpIndirect(x11);

    B4:
        goto B10;

    B5:
        TailCall(Sekai.Core.Streaming.LightColorBehaviour.GetGroupCurveDuration);
        goto B10;
        if (x9 == 0) goto B14;
        goto B10;
        Core.Streaming.LightColorBehaviour.GetGroupCurveDuration(/* … */);
        if (x8 == 0) goto B14;

    B10:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #2
        return Result();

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
        if (ArmCondition.EQ) goto B26;
        // cmp w8, #1
        if (ArmCondition.NE) goto B31;
        // cmp w9, #2
        if (ArmCondition.NE) goto B32;
        goto B35;

    B26:
        if (x11 == 0) goto B20;
        // cmp w10, #1
        if (ArmCondition.LT) goto B31;

    B29:
        // cmp w12, w20
        if (ArmCondition.EQ) goto B34;
        // cmp x10, x9
        if (ArmCondition.NE) goto B29;

    B31:
        // cmp w9, #2
        if (ArmCondition.EQ) goto B35;

    B32:
        // cmp w9, #1
        if (ArmCondition.NE) goto B42;
        goto B41;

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

    B41:
        UnresolvedCall();

    B42:
        if (x8 == 0) goto B20;
        // cmp w9, #4
        if (ArmCondition.HI) goto B12;
        TailJumpIndirect(x11);

    B12:
        goto B16;
        goto B16;
        if (x9 == 0) goto B20;

    B16:
        // fcmp s0, s2

    B44:
        if (x19 == 0) goto B20;
        // cmp w8, #4
        UnresolvedCall();
        // cmp w20, #0
        UnityEngine.Gradient.Evaluate(/* … */);
        return Result();
        Core.Streaming.LightColorBehaviour.GetGroupCurveDuration(/* … */);
        // fcmp s0, s2
        if (x8 != 0) goto B44;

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
        if (ArmCondition.MI) goto B30;
        goto B6;

    B15:

    B16:
        // cmp x8, x9
        if (ArmCondition.LT) goto B10;

    B17:
        // cmp w21, #0
        if (ArmCondition.LE) goto B30;

    B6:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        // cmp w9, #2
        if (ArmCondition.EQ) goto B23;
        // cmp w9, #1
        if (ArmCondition.NE) goto B10;
        // cmp w10, w8
        if (ArmCondition.LE) goto B17;
        goto B10;

    B23:
        if (x12 == 0) goto B12;
        // cmp w9, #1
        if (ArmCondition.LT) goto B17;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B10;

    B27:
        // cmp x11, x8
        if (ArmCondition.EQ) goto B15;
        // cmp w13, w19
        if (ArmCondition.NE) goto B27;
        goto B16;

    B30:

    B10:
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
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        if (w8 == 0) goto B8;
        if (w8 != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        // fcmp s0, s1
        // cmp w8, #4
        if (ArmCondition.HI) goto B10;
        TailJumpIndirect(x10);
        goto B12;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B5;
        goto B4;

    B10:
        return;

    B12:
        return;
        return;
        goto B16;

    B16:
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

    B12:

    B13:
        // cmp x8, x9
        if (ArmCondition.LT) goto B10;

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

    B24:
        // cmp x12, x8
        if (ArmCondition.EQ) goto B12;
        // cmp w13, w19
        if (ArmCondition.NE) goto B24;
        goto B13;

    B10:
        // cmp w21, w23
        return Result();

    B9:
        UnresolvedCall();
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
