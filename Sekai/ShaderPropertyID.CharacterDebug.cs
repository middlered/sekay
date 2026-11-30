// Sekai.ShaderPropertyID.CharacterDebug
namespace Sekai;

class ShaderPropertyID.CharacterDebug
{
    static CharacterDebug()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

}
