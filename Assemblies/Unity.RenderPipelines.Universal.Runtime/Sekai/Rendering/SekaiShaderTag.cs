// Sekai.Rendering.SekaiShaderTag
namespace Sekai.Rendering;

class SekaiShaderTag
{
    public static string GetBeforePostProcessTag(SekaiShaderTagType shaderTagType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #6
        return Result();
    }

    public static string GetTag(SekaiShaderTagType shaderTagType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #7
        if (ArmCondition.HI) goto B4;
        return Result();

    B4:
        return Result();
    }

}
