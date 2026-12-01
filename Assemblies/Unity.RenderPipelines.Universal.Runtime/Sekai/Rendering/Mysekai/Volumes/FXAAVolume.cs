// Sekai.Rendering.Mysekai.Volumes.FXAAVolume
namespace Sekai.Rendering.Mysekai.Volumes;

class FXAAVolume
{
    public FXAAVolume()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.BoolParameter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<UnityEngine.Rendering.VolumeParameter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.VolumeComponent>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public bool IsActive()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public bool IsTileCompatible()
    {
        return Result();
    }

}
