// Sekai.Core.Live.DirectionalBlurClip
namespace Sekai.Core.Live;

class DirectionalBlurClip
{
    public DirectionalBlurClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceVector2Blend>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Core.Live.PostEffectClipBase..ctor);
    }

    public void SetParamType(DirectionalBlurParamType paramType)
    {
        return;
    }

    public ReferenceFloatBlend get_DirectionalBlurDirection()
    {
        return Result();
    }

    public ReferenceFloatBlend get_DirectionalBlurStrength()
    {
        return Result();
    }

    public DirectionalBlurParamType get_ParamType()
    {
        return Result();
    }

    public ReferenceVector2Blend get_RadialBlurCenterPosition()
    {
        return Result();
    }

    public ReferenceFloatBlend get_RadialBlurStrength()
    {
        return Result();
    }

    public override ClipCaps get_clipCaps()
    {
        return Result();
    }

    private void set_ParamType(DirectionalBlurParamType value)
    {
        return;
    }

}
