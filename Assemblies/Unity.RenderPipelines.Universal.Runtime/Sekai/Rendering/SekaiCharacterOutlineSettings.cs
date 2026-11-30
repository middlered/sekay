// Sekai.Rendering.SekaiCharacterOutlineSettings
namespace Sekai.Rendering;

class SekaiCharacterOutlineSettings
{
    static SekaiCharacterOutlineSettings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

    public SekaiCharacterOutlineSettings()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Rendering.RenderPipelineManager.remove_beginCameraRendering);
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Rendering.RenderPipelineManager.add_beginCameraRendering);
    }

    private void OnRenderingCamera(ScriptableRenderContext context, Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        _ = UnityEngine.Camera.fieldOfView;
        if (x0 == 0) goto B7;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        if (w8 != 0) goto B6;

    B5:
        UnresolvedCall();

    B6:
        UnityEngine.Shader.SetGlobalVector(/* … */);
        TailCall(UnityEngine.Shader.SetGlobalVector);

    B7:
        if (w8 != 0) goto B6;
        goto B5;

    B9:
        UnresolvedCall();
    }

}
