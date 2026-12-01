// Sekai.Rendering.Mysekai.Volumes.FXAAVolume.QualityLevelParameter
namespace Sekai.Rendering.Mysekai.Volumes;

class FXAAVolume.QualityLevelParameter
{
    public QualityLevelParameter(FXAAVolume.QualityLevel value, bool overrideState = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        CallConstructor<UnityEngine.Rendering.VolumeParameter<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

}
