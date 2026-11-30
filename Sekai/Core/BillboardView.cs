// Sekai.Core.BillboardView
namespace Sekai.Core;

class BillboardView
{
    public BillboardView()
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

    private void Start()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B3:
        _ = UnityEngine.Component.transform;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B6:
        return;
    }

    private void UpdateCamera(ScriptableRenderContext context, Camera camera)
    {
        if (x2 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x19 == 0) goto B3;
        TailCall(UnityEngine.Transform.LookAt);

    B3:
        UnresolvedCall();
    }

}
