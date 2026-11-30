// Sekai.Core.Streaming.LightRotationBehaviour
namespace Sekai.Core.Streaming;

class LightRotationBehaviour
{
    public LightRotationBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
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

    public float GetPanValue(int lightIndex, double clipTime)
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

    private float GetSpeedByBPM()
    {
        return Result();
    }

    public float GetTiltValue(int lightIndex, double clipTime)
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

    public float GetZoomValue(int lightIndex, double clipTime)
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

}
