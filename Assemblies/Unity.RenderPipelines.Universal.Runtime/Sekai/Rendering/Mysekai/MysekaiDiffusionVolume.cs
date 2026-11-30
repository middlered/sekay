// Sekai.Rendering.Mysekai.MysekaiDiffusionVolume
namespace Sekai.Rendering.Mysekai;

class MysekaiDiffusionVolume
{
    public MysekaiDiffusionVolume()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ClampedFloatParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ClampedFloatParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ClampedFloatParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<UnityEngine.Rendering.VolumeParameter<__Il2CppFullySharedGenericType>>(/* … */);
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ClampedIntParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.MinIntParameter>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.VolumeComponent>(/* … */);
        TailCall(Unresolved);
    }

    public bool IsActive()
    {
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B4;
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        // fcmp s0, #0.0
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool IsTileCompatible()
    {
        return Result();
    }

}
