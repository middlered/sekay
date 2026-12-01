// Sekai.Rendering.SekaiUIBuffer.ShaderPropertyId
namespace Sekai.Rendering;

class SekaiUIBuffer.ShaderPropertyId
{
    static ShaderPropertyId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Shader.PropertyToID(/* … */);
        TailCall(Unresolved);
    }

}
