// Sekai.Mysekai.Rendering.MysekaiShaderProperty
namespace Sekai.Mysekai.Rendering;

class MysekaiShaderProperty
{
    public static int CreateProperty(string name)
    {
        TailCall(UnityEngine.Shader.PropertyToID);
    }

    public static bool TryGetPropertyName(int nameId, out string name)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        return Result();
    }

}
