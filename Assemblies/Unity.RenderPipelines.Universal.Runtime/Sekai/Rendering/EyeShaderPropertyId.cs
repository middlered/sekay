// Sekai.Rendering.EyeShaderPropertyId
namespace Sekai.Rendering;

class EyeShaderPropertyId
{
    static EyeShaderPropertyId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

}
