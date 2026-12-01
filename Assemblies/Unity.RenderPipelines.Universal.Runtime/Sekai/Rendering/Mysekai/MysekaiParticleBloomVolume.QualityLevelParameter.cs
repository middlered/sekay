// Sekai.Rendering.Mysekai.MysekaiParticleBloomVolume.QualityLevelParameter
namespace Sekai.Rendering.Mysekai;

class MysekaiParticleBloomVolume.QualityLevelParameter
{
    public QualityLevelParameter(MysekaiParticleBloomVolume.QualityLevel value, bool overrideState = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        CallConstructor<UnityEngine.Rendering.VolumeParameter<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

}
