// Sekai.Core.Live.SolarizationClip
namespace Sekai.Core.Live;

class SolarizationClip
{
    public SolarizationClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Core.Live.PostEffectClipBase..ctor);
    }

    public void SetParamType(SolarizationParamType paramType)
    {
        return;
    }

    public SolarizationParamType get_ParamType()
    {
        return Result();
    }

    public ReferenceFloatBlend get_Solarization()
    {
        return Result();
    }

    public override ClipCaps get_clipCaps()
    {
        return Result();
    }

    private void set_ParamType(SolarizationParamType value)
    {
        return;
    }

}
