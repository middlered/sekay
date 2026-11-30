// Sekai.Core.Live.LegacyDofClip
namespace Sekai.Core.Live;

class LegacyDofClip
{
    public LegacyDofClip()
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

    public void SetParamType(LegacyDofParamType paramType)
    {
        return;
    }

    public ReferenceFloatBlend get_FocalRegion()
    {
        return Result();
    }

    public LegacyDofParamType get_ParamType()
    {
        return Result();
    }

    public ReferenceFloatBlend get_TransitionRange()
    {
        return Result();
    }

    public override ClipCaps get_clipCaps()
    {
        return Result();
    }

    private void set_ParamType(LegacyDofParamType value)
    {
        return;
    }

}
