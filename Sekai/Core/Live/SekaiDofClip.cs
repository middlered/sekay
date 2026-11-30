// Sekai.Core.Live.SekaiDofClip
namespace Sekai.Core.Live;

class SekaiDofClip
{
    public SekaiDofClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceBoolParam>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Core.Live.PostEffectClipBase..ctor);
    }

    public void SetParamType(SekaiDofParamType paramType)
    {
        return;
    }

    public ReferenceFloatBlend get_Aperture()
    {
        return Result();
    }

    public ReferenceBoolParam get_DisableForeBokeh()
    {
        return Result();
    }

    public ReferenceFloatBlend get_FocalLength()
    {
        return Result();
    }

    public SekaiDofParamType get_ParamType()
    {
        return Result();
    }

    public override ClipCaps get_clipCaps()
    {
        return Result();
    }

    private void set_ParamType(SekaiDofParamType value)
    {
        return;
    }

}
