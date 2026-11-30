// Sekai.Core.ShaderPropertyDebugID
namespace Sekai.Core;

class ShaderPropertyDebugID
{
    static ShaderPropertyDebugID()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

}
