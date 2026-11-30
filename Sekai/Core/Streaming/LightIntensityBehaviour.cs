// Sekai.Core.Streaming.LightIntensityBehaviour
namespace Sekai.Core.Streaming;

class LightIntensityBehaviour
{
    public LightIntensityBehaviour()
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
        Core.Streaming.LightIntensityBehaviour.GetGroupCurveDuration(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    private float GetAnimationSpeed()
    {
        if (x8 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;

    B3:
        return Result();

    B4:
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

    public float GetIntensityValue(int allLightCount, int lightIndex, double clipTime)
    {
        if (w8 == 0) goto B3;
        Core.Streaming.LightIntensityBehaviour.IsOverrideIndex(/* … */);
        if (w0 == 0) goto B3;
        TailCall(Sekai.Core.Streaming.LightIntensityBehaviour.GetOverrideIntensityValue);

    B3:
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B10;
        // cmp w9, w20
        if (ArmCondition.LE) goto B10;
        if (ArmCondition.LS) goto B12;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.AnimationCurve.Evaluate);

    B10:
        return Result();

    B11:
        UnresolvedCall();

    B12:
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
        TailCall(Sekai.Core.Streaming.LightIntensityBehaviour.GetGroupCurveDuration);
        goto B10;
        if (x9 == 0) goto B14;
        goto B10;
        Core.Streaming.LightIntensityBehaviour.GetGroupCurveDuration(/* … */);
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

    private float GetOverrideIntensityValue(int allLightCount, int lightIndex, float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Core.Streaming.LightIntensityBehaviour.GetOverrideIndex(/* … */);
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
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        return Result();
        Core.Streaming.LightIntensityBehaviour.GetGroupCurveDuration(/* … */);
        // fcmp s0, s2
        if (x8 != 0) goto B44;

    B20:
        UnresolvedCall();
    }

    private float GetSpeedByBPM()
    {
        return Result();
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

}
