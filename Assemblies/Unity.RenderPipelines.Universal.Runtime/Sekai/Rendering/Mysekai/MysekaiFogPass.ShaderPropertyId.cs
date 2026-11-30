// Sekai.Rendering.Mysekai.MysekaiFogPass.ShaderPropertyId
namespace Sekai.Rendering.Mysekai;

class MysekaiFogPass.ShaderPropertyId
{
    static ShaderPropertyId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

}
