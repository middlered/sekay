// Sekai.Rendering.Components.SaturationBlurTypeParameter
namespace Sekai.Rendering.Components;

class SaturationBlurTypeParameter
{
    public SaturationBlurTypeParameter(SaturationBlurVolumeType value, bool overrideStage = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        CallConstructor<UnityEngine.Rendering.VolumeParameter<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    public override SaturationBlurVolumeType get_value()
    {
        return Result();
    }

    public override void set_value(SaturationBlurVolumeType value)
    {
        return;
    }

}
