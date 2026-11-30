// Sekai.Core.Live.SaturationBlurClip
namespace Sekai.Core.Live;

class SaturationBlurClip
{
    public SaturationBlurClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Core.Live.PostEffectClipBase..ctor);
    }

    public void SetParamType(SaturationBlurParamType paramType)
    {
        return;
    }

    public SaturationBlurParamType get_ParamType()
    {
        return Result();
    }

    public ReferenceFloatBlend get_Sat()
    {
        return Result();
    }

    public ReferenceFloatBlend get_SatAlpha()
    {
        return Result();
    }

    public override ClipCaps get_clipCaps()
    {
        return Result();
    }

    private void set_ParamType(SaturationBlurParamType value)
    {
        return;
    }

}
