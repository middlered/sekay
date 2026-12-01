// Sekai.Core.Live.MeshFlareParaClip
namespace Sekai.Core.Live;

class MeshFlareParaClip
{
    public MeshFlareParaClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceEnumParam<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceColorBlend>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceVector3Blend>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceVector2Blend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceVector2Blend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceBoolParam>(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Live.PostEffectClipBase>(/* … */);
        return Result();
    }

    public void SetParamType(MeshFlareParaOrder paramType)
    {
        return;
    }

    public ReferenceEnumParam<MeshFlareParaClip.MeshBlendMode> get_MeshFlareParaBlendMode()
    {
        return Result();
    }

    public ReferenceColorBlend get_MeshFlareParaColor()
    {
        return Result();
    }

    public ReferenceVector3Blend get_MeshFlareParaPosition()
    {
        return Result();
    }

    public ReferenceVector2Blend get_MeshFlareParaRadius()
    {
        return Result();
    }

    public ReferenceFloatBlend get_MeshFlareParaTheta()
    {
        return Result();
    }

    public ReferenceVector2Blend get_MeshFlareParaTiling()
    {
        return Result();
    }

    public ReferenceBoolParam get_MeshFlareParaZTest()
    {
        return Result();
    }

    public MeshFlareParaOrder get_ParamType()
    {
        return Result();
    }

    public override ClipCaps get_clipCaps()
    {
        return Result();
    }

    private void set_ParamType(MeshFlareParaOrder value)
    {
        return;
    }

}
