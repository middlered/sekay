// Sekai.Rendering.SekaiLegacyDrawUIRendererFeature.UIBlurSettings
namespace Sekai.Rendering;

class SekaiLegacyDrawUIRendererFeature.UIBlurSettings
{
    public UIBlurSettings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.LayerMask.op_Implicit(/* … */);
        UnityEngine.LayerMask.op_Implicit(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Rendering.RenderQueueRange.all;
        TailCall(System.Object..ctor);
    }

}
