// Sekai.Rendering.Mysekai.MysekaiBlitter.ShaderPropertyIDs
namespace Sekai.Rendering.Mysekai;

class MysekaiBlitter.ShaderPropertyIDs
{
    static ShaderPropertyIDs()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

}
