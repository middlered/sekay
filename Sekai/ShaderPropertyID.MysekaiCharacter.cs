// Sekai.ShaderPropertyID.MysekaiCharacter
namespace Sekai;

class ShaderPropertyID.MysekaiCharacter
{
    static MysekaiCharacter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

}
