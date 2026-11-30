// Sekai.Core.Live.FadeOutClip
namespace Sekai.Core.Live;

class FadeOutClip
{
    public FadeOutClip()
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
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Core.Live.PostEffectClipBase..ctor);
    }

    public void SetParamType(FadeOutParamType paramType)
    {
        return;
    }

    public ReferenceFloatBlend get_FadeOut()
    {
        return Result();
    }

    public ReferenceFloatBlend get_FadeOutBeforeProp()
    {
        return Result();
    }

    public ReferenceFloatBlend get_FadeOutBeforePropLerp()
    {
        return Result();
    }

    public ReferenceFloatBlend get_FadeOutLerp()
    {
        return Result();
    }

    public FadeOutParamType get_ParamType()
    {
        return Result();
    }

    public override ClipCaps get_clipCaps()
    {
        return Result();
    }

    private void set_ParamType(FadeOutParamType value)
    {
        return;
    }

}
