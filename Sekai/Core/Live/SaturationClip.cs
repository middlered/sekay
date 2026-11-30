// Sekai.Core.Live.SaturationClip
namespace Sekai.Core.Live;

class SaturationClip
{
    public SaturationClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Core.Live.PostEffectClipBase..ctor);
    }

    public void SetParamType(SaturationParamType paramType)
    {
        return;
    }

    public SaturationParamType get_ParamType()
    {
        return Result();
    }

    public ReferenceFloatBlend get_Saturation()
    {
        return Result();
    }

    public override ClipCaps get_clipCaps()
    {
        return Result();
    }

    private void set_ParamType(SaturationParamType value)
    {
        return;
    }

}
