// Sekai.Rendering.Mysekai.FastDofVolume
namespace Sekai.Rendering.Mysekai;

class FastDofVolume
{
    public FastDofVolume()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ClampedFloatParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.FloatParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.FloatParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.FloatParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.FloatParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ClampedFloatParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.MinFloatParameter>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.VolumeComponent>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        return Result();

    B7:
        UnresolvedCall();
    }

    private void ClampedFloatParameterWithChanged(float min, float max, FloatParameter value, ref float prevValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        CallIndirect(x9);
        if (w8 == 0) goto B6;
        // fcmp s0, s1
        if (ArmCondition.GT) goto B11;

    B5:
        return;

    B6:
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.LE) goto B5;

    B11:
        CallIndirect(x9);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        System.Math.Min(/* … */);
        System.Math.Max(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        return;

    B8:
        UnresolvedCall();
    }

    public bool IsActive()
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        // fcmp s0, #0.0
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool IsTileCompatible()
    {
        return Result();
    }

    public override void Override(VolumeComponent state, float interpFactor)
    {
        UnityEngine.Rendering.VolumeComponent.Override(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        Rendering.Mysekai.FastDofVolume.ClampedFloatParameterWithChanged(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        Rendering.Mysekai.FastDofVolume.ClampedFloatParameterWithChanged(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        Rendering.Mysekai.FastDofVolume.ClampedFloatParameterWithChanged(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        TailCall(Sekai.Rendering.Mysekai.FastDofVolume.ClampedFloatParameterWithChanged);

    B7:
        UnresolvedCall();
    }

    public void SetDofRangeParameter(float nearStartDistance, float nearEndDistance, float farStartDistance, float farEndDistance)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        System.Math.Max(/* … */);
        if (x20 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        System.Math.Max(/* … */);
        if (x20 == 0) goto B17;

    B6:
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        System.Math.Max(/* … */);
        if (x20 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        System.Math.Max(/* … */);
        if (x20 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        System.Math.Max(/* … */);
        if (x20 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        return;

    B17:
        UnresolvedCall();
    }

    public float get_FarBokehEndDistance()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public float get_FarBokehStartDistance()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public float get_NearBokehEndDistance()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public float get_NearBokehStatDistance()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

}
