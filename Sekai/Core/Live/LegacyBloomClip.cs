// Sekai.Core.Live.LegacyBloomClip
namespace Sekai.Core.Live;

class LegacyBloomClip
{
    public LegacyBloomClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceBoolParam>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Core.Live.PostEffectClipBase..ctor);
    }

    public void SetParamType(LegacyBloomParamType paramType)
    {
        return;
    }

    public ReferenceFloatBlend get_Intensity()
    {
        return Result();
    }

    public ReferenceBoolParam get_NewBloomBlend()
    {
        return Result();
    }

    public LegacyBloomParamType get_ParamType()
    {
        return Result();
    }

    public ReferenceFloatBlend get_Scatter()
    {
        return Result();
    }

    public override ClipCaps get_clipCaps()
    {
        return Result();
    }

    private void set_ParamType(LegacyBloomParamType value)
    {
        return;
    }

}
