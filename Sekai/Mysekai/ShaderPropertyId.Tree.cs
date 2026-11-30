// Sekai.Mysekai.ShaderPropertyId.Tree
namespace Sekai.Mysekai;

class ShaderPropertyId.Tree
{
    static Tree()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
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
        Mysekai.Rendering.MysekaiShaderProperty.CreateProperty(/* … */);
        Mysekai.Rendering.MysekaiShaderProperty.CreateProperty(/* … */);
        return Result();
    }

}
