// Sekai.Rendering.SekaiCharacterOutlinePass.PropertyId
namespace Sekai.Rendering;

class SekaiCharacterOutlinePass.PropertyId
{
    static PropertyId()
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
