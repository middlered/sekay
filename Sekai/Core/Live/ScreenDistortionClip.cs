// Sekai.Core.Live.ScreenDistortionClip
namespace Sekai.Core.Live;

class ScreenDistortionClip
{
    public ScreenDistortionClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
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
        CallConstructor<Timeline.Common.ReferenceBoolParam>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceVector2Blend>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceVector2Blend>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Core.Live.PostEffectClipBase..ctor);
    }

    public void SetParamType(ScreenDistortionParamType paramType)
    {
        return;
    }

    public ReferenceFloatBlend get_Intensity()
    {
        return Result();
    }

    public Texture2D get_NoiseTexture()
    {
        return Result();
    }

    public ReferenceVector2Blend get_NoiseTextureScale()
    {
        return Result();
    }

    public ReferenceVector2Blend get_NoiseUVScrollSpeed()
    {
        return Result();
    }

    public ReferenceFloatBlend get_Offset()
    {
        return Result();
    }

    public ScreenDistortionParamType get_ParamType()
    {
        return Result();
    }

    public ReferenceFloatBlend get_Scale()
    {
        return Result();
    }

    public ReferenceBoolParam get_UseNoiseTexture()
    {
        return Result();
    }

    public override ClipCaps get_clipCaps()
    {
        return Result();
    }

    private void set_ParamType(ScreenDistortionParamType value)
    {
        return;
    }

}
