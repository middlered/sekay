// Sekai.Mysekai.EnvironmentSkyView.ShaderPropertyId
namespace Sekai.Mysekai;

class EnvironmentSkyView.ShaderPropertyId
{
    static ShaderPropertyId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.Rendering.MysekaiShaderProperty.CreateProperty(/* … */);
        Mysekai.Rendering.MysekaiShaderProperty.CreateProperty(/* … */);
        Mysekai.Rendering.MysekaiShaderProperty.CreateProperty(/* … */);
        Mysekai.Rendering.MysekaiShaderProperty.CreateProperty(/* … */);
        return Result();
    }

}
