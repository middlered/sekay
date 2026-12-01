// Sekai.Core.Live.IncidentLightClip
namespace Sekai.Core.Live;

class IncidentLightClip
{
    public IncidentLightClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceEnumParam<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceColorBlend>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceVector2Blend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Live.PostEffectClipBase>(/* … */);
        return Result();
    }

    public void SetParamType(IncidentLightOrder paramType)
    {
        return;
    }

    public ReferenceColorBlend get_IncidentLightColor()
    {
        return Result();
    }

    public ReferenceFloatBlend get_IncidentLightLength()
    {
        return Result();
    }

    public ReferenceVector2Blend get_IncidentLightPosition()
    {
        return Result();
    }

    public ReferenceEnumParam<IncidentLightClip.IncidentLight> get_IncidentLightType()
    {
        return Result();
    }

    public IncidentLightOrder get_ParamType()
    {
        return Result();
    }

    public override ClipCaps get_clipCaps()
    {
        return Result();
    }

    private void set_ParamType(IncidentLightOrder value)
    {
        return;
    }

}
