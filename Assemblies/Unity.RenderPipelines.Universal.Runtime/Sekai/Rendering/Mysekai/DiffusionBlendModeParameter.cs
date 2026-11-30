// Sekai.Rendering.Mysekai.DiffusionBlendModeParameter
namespace Sekai.Rendering.Mysekai;

class DiffusionBlendModeParameter
{
    public DiffusionBlendModeParameter(DiffusionBlendMode value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<UnityEngine.Rendering.VolumeParameter<__Il2CppFullySharedGenericType>>(/* … */);
        TailJumpIndirect(x3);
    }

}
