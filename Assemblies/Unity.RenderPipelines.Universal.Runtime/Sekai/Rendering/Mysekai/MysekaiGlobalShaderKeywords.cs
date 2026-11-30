// Sekai.Rendering.Mysekai.MysekaiGlobalShaderKeywords
namespace Sekai.Rendering.Mysekai;

class MysekaiGlobalShaderKeywords
{
    static MysekaiGlobalShaderKeywords()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<UnityEngine.Rendering.GlobalKeyword>(/* … */);
        UnresolvedCall();
        return Result();
    }

}
