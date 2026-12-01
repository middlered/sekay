// Sekai.Core.CharacterShadowBase
namespace Sekai.Core;

class CharacterShadowBase
{
    protected CharacterShadowBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnBeforeRendering(ScriptableRenderContext context, Camera[] cameras)
    {
        TailJumpIndirect(x2);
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
        TailCall(UnityEngine.Rendering.RenderPipelineManager.remove_beginFrameRendering);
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
        TailCall(UnityEngine.Rendering.RenderPipelineManager.add_beginFrameRendering);
    }

    protected virtual void OnSetup()
    {
        return;
    }

    protected virtual void OnUpdateShadow()
    {
        return;
    }

    public void ReSetup(Transform targetTransform, CharacterModel characterModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        if (x20 == 0) goto B7;
        UnityEngine.MeshFilter.set_sharedMesh(/* … */);
        CallIndirect(x9);
        if (x20 == 0) goto B7;
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        CallIndirect(x9);
        return;

    B7:
        UnresolvedCall();
    }

    public void SetDrawEnable(bool enable)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Renderer.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void Setup(Transform targetTransform, CharacterModel characterModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        if (x20 == 0) goto B7;
        UnityEngine.MeshFilter.set_sharedMesh(/* … */);
        CallIndirect(x9);
        if (x20 == 0) goto B7;
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        TailJumpIndirect(x2);

    B7:
        UnresolvedCall();
    }

    protected CharacterModel get_CharacterModel()
    {
        return Result();
    }

    protected MeshFilter get_Filter()
    {
        return Result();
    }

    protected virtual Material get_Material()
    {
        return Result();
    }

    protected virtual Mesh get_Mesh()
    {
        return Result();
    }

    protected MeshRenderer get_Renderer()
    {
        return Result();
    }

    protected Transform get_TargetTransform()
    {
        return Result();
    }

    private void set_CharacterModel(CharacterModel value)
    {
        TailCall(Unresolved);
    }

    private void set_Filter(MeshFilter value)
    {
        TailCall(Unresolved);
    }

    private void set_Renderer(MeshRenderer value)
    {
        TailCall(Unresolved);
    }

    private void set_TargetTransform(Transform value)
    {
        TailCall(Unresolved);
    }

}
