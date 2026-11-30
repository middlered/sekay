// Sekai.Core.Live.LightOverlayClip
namespace Sekai.Core.Live;

class LightOverlayClip
{
    public LightOverlayClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceColorBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceColorBlend>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceVector2Blend>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceVector2Blend>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Core.Live.PostEffectClipBase..ctor);
    }

    public void SetParamType(LightOverlayParamType paramType)
    {
        return;
    }

    public ReferenceColorBlend get_BrightColor()
    {
        return Result();
    }

    public ReferenceVector2Blend get_BrightPosition()
    {
        return Result();
    }

    public ReferenceColorBlend get_DarkColor()
    {
        return Result();
    }

    public ReferenceVector2Blend get_DarkPosition()
    {
        return Result();
    }

    public LightOverlayParamType get_ParamType()
    {
        return Result();
    }

    public override ClipCaps get_clipCaps()
    {
        return Result();
    }

    private void set_ParamType(LightOverlayParamType value)
    {
        return;
    }

}
