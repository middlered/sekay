// Sekai.Rendering.Mysekai.MysekaiDitherFeature
namespace Sekai.Rendering.Mysekai;

class MysekaiDitherFeature
{
    public MysekaiDitherFeature()
    {
        TailCall(UnityEngine.Rendering.Universal.ScriptableRendererFeature..ctor);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        if (x8 == 0) goto B5;
        if (x1 == 0) goto B5;
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass);

    B5:
        UnresolvedCall();
    }

    public override void Create()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Rendering.Mysekai.MysekaiDitherPass>(/* … */);
        TailCall(Unresolved);
    }

}
