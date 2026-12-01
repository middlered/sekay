// Sekai.Core.Live.ChromaticAberrationClip
namespace Sekai.Core.Live;

class ChromaticAberrationClip
{
    public ChromaticAberrationClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceVector2Blend>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceVector2Blend>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceVector2Blend>(/* … */);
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

    public void SetParamType(ChromaticAberrationParamType paramType)
    {
        return;
    }

    public ReferenceVector2Blend get_OffsetB()
    {
        return Result();
    }

    public ReferenceVector2Blend get_OffsetG()
    {
        return Result();
    }

    public ReferenceVector2Blend get_OffsetR()
    {
        return Result();
    }

    public ChromaticAberrationParamType get_ParamType()
    {
        return Result();
    }

    public ReferenceFloatBlend get_ScaleB()
    {
        return Result();
    }

    public ReferenceFloatBlend get_ScaleG()
    {
        return Result();
    }

    public ReferenceFloatBlend get_ScaleR()
    {
        return Result();
    }

    public override ClipCaps get_clipCaps()
    {
        return Result();
    }

    private void set_ParamType(ChromaticAberrationParamType value)
    {
        return;
    }

}
