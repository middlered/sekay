// Sekai.Rendering.SekaiCharacterOutlinePass
namespace Sekai.Rendering;

class SekaiCharacterOutlinePass
{
    public SekaiCharacterOutlinePass()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderPass..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderPass..ctor);
    }

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        TailCall(Sekai.Rendering.SekaiCharacterOutlinePass.UpdateOutline);
    }

    public void Setup(SekaiCharacterOutlinePass.OutlineSettings settings)
    {
        TailCall(Unresolved);
    }

    private void UpdateOutline(Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        _ = UnityEngine.Camera.fieldOfView;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B7;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        if (x8 == 0) goto B11;
        goto B8;

    B7:

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Shader.SetGlobalVector(/* … */);
        TailCall(UnityEngine.Shader.SetGlobalVector);

    B11:
        UnresolvedCall();
    }

}
