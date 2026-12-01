// Sekai.Core.Live.MainCameraUvScrollClip
namespace Sekai.Core.Live;

class MainCameraUvScrollClip
{
    public MainCameraUvScrollClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceVector2Blend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceEnumParam<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceBoolParam>(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Live.PostEffectClipBase>(/* … */);
        return Result();
    }

    public void SetParamType(MainCameraUvScrollParamType paramType)
    {
        return;
    }

    public ReferenceBoolParam get_ApplyToScreenPos()
    {
        return Result();
    }

    public MainCameraUvScrollParamType get_ParamType()
    {
        return Result();
    }

    public ReferenceVector2Blend get_ScrollOffset()
    {
        return Result();
    }

    public ReferenceEnumParam<MainCameraUvScrollWrapMode> get_WrapMode()
    {
        return Result();
    }

    private void set_ParamType(MainCameraUvScrollParamType value)
    {
        return;
    }

}
