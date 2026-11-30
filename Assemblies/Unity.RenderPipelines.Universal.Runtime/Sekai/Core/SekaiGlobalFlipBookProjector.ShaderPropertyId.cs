// Sekai.Core.SekaiGlobalFlipBookProjector.ShaderPropertyId
namespace Sekai.Core;

class SekaiGlobalFlipBookProjector.ShaderPropertyId
{
    static ShaderPropertyId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

}
