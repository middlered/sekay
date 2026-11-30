// Sekai.Rendering.Mysekai.MysekaiFogFeature
namespace Sekai.Rendering.Mysekai;

class MysekaiFogFeature
{
    public MysekaiFogFeature()
    {
        TailCall(UnityEngine.Rendering.Universal.ScriptableRendererFeature..ctor);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = UnityEngine.Rendering.VolumeManager.instance;
        if (x0 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x19 == 0) goto B11;
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass);

    B11:
        UnresolvedCall();
    }

    public override void Create()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<UnityEngine.Rendering.Universal.ScriptableRenderPass>(/* … */);
        TailCall(Unresolved);
    }

}
