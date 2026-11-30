// Sekai.Rendering.Components.Antialiasing
namespace Sekai.Rendering.Components;

class Antialiasing
{
    public Antialiasing()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<UnityEngine.Rendering.VolumeParameter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<UnityEngine.Rendering.VolumeParameter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.VolumeComponent>(/* … */);
        return Result();
    }

    public override bool IsActive()
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        // cmp w0, #0
        return Result();

    B2:
        UnresolvedCall();
    }

}
