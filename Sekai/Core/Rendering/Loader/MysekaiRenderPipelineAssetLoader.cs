// Sekai.Core.Rendering.Loader.MysekaiRenderPipelineAssetLoader
namespace Sekai.Core.Rendering.Loader;

class MysekaiRenderPipelineAssetLoader
{
    public static UniversalRenderPipelineAsset Load()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B4;

    B6:
        System.String.Concat(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Debug.LogError(/* … */);
        return Result();
    }

}
