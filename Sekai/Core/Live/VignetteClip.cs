// Sekai.Core.Live.VignetteClip
namespace Sekai.Core.Live;

class VignetteClip
{
    public VignetteClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceColorBlend>(/* … */);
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
        TailCall(Sekai.Core.Live.PostEffectClipBase..ctor);
    }

    public void SetParamType(VignetteParamType paramType)
    {
        return;
    }

    public ReferenceFloatBlend get_CenterX()
    {
        return Result();
    }

    public ReferenceFloatBlend get_CenterY()
    {
        return Result();
    }

    public ReferenceColorBlend get_Color()
    {
        return Result();
    }

    public ReferenceFloatBlend get_Intensity()
    {
        return Result();
    }

    public VignetteParamType get_ParamType()
    {
        return Result();
    }

    public ReferenceFloatBlend get_Roundness()
    {
        return Result();
    }

    public ReferenceFloatBlend get_Smoothness()
    {
        return Result();
    }

    public override ClipCaps get_clipCaps()
    {
        return Result();
    }

    public void set_CenterX(ReferenceFloatBlend value)
    {
        TailCall(Unresolved);
    }

    public void set_CenterY(ReferenceFloatBlend value)
    {
        TailCall(Unresolved);
    }

    public void set_Color(ReferenceColorBlend value)
    {
        TailCall(Unresolved);
    }

    public void set_Intensity(ReferenceFloatBlend value)
    {
        TailCall(Unresolved);
    }

    private void set_ParamType(VignetteParamType value)
    {
        return;
    }

    public void set_Roundness(ReferenceFloatBlend value)
    {
        TailCall(Unresolved);
    }

    public void set_Smoothness(ReferenceFloatBlend value)
    {
        TailCall(Unresolved);
    }

}
