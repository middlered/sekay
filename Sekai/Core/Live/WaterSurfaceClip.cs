// Sekai.Core.Live.WaterSurfaceClip
namespace Sekai.Core.Live;

class WaterSurfaceClip
{
    public WaterSurfaceClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceVector2Blend>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceVector2Blend>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceVector2Blend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceVector3Blend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceBoolParam>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceBoolParam>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceVector2Blend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Timeline.Common.ReferenceClipBase..ctor);
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        TailCall(UnityEngine.Playables.ScriptPlayable<object>.op_Implicit);
    }

    private void OnDestroy()
    {
        return;
    }

    public ReferenceFloatBlend get_Brightness()
    {
        return Result();
    }

    public ReferenceFloatBlend get_DistortionDistance()
    {
        return Result();
    }

    public ReferenceFloatBlend get_DistortionPower()
    {
        return Result();
    }

    public ReferenceVector3Blend get_LightDir()
    {
        return Result();
    }

    public ReferenceVector2Blend get_NormalNoiseSize()
    {
        return Result();
    }

    public ReferenceFloatBlend get_NormalPower()
    {
        return Result();
    }

    public ReferenceFloatBlend get_PolarCenterMaskFade()
    {
        return Result();
    }

    public ReferenceFloatBlend get_PolarCenterMaskSize()
    {
        return Result();
    }

    public ReferenceVector2Blend get_PolarCenterPos()
    {
        return Result();
    }

    public ReferenceFloatBlend get_RadialScale()
    {
        return Result();
    }

    public ReferenceFloatBlend get_RadialSpreadSpeed()
    {
        return Result();
    }

    public ReferenceFloatBlend get_RotationSpeed()
    {
        return Result();
    }

    public ReferenceFloatBlend get_Smoothness()
    {
        return Result();
    }

    public ReferenceBoolParam get_UsePolarUV()
    {
        return Result();
    }

    public ReferenceBoolParam get_UseSecondaryNormal()
    {
        return Result();
    }

    public ReferenceVector2Blend get_WaveMoveSpeed()
    {
        return Result();
    }

    public ReferenceVector2Blend get_WaveNoiseSize()
    {
        return Result();
    }

    public override ClipCaps get_clipCaps()
    {
        return Result();
    }

}
