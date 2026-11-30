// Sekai.Rendering.Mysekai.MysekaiParticleBloomVolume
namespace Sekai.Rendering.Mysekai;

class MysekaiParticleBloomVolume
{
    public MysekaiParticleBloomVolume()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.BoolParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ClampedFloatParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.MinFloatParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ClampedFloatParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ColorParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.MinFloatParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.TextureParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.MinFloatParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ClampedIntParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.BoolParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ClampedFloatParameter>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.VolumeComponent>(/* … */);
        TailCall(Unresolved);
    }

    public bool IsActive()
    {
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (w0 == 0) goto B4;
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        // fcmp s0, s1

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool IsTileCompatible()
    {
        return Result();
    }

    public int get_MaxIterationValue()
    {
        return Result();
    }

    public MysekaiParticleBloomVolume.QualityLevel get_QualityLevelValue()
    {
        return Result();
    }

}
