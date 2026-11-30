// Sekai.Rendering.SekaiRendererData
namespace Sekai.Rendering;

class SekaiRendererData
{
    public SekaiRendererData()
    {
        TailCall(UnityEngine.Rendering.Universal.UniversalRendererData..ctor);
    }

    protected override ScriptableRenderer Create()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Rendering.SekaiRenderer>(/* … */);
        return Result();
    }

}
