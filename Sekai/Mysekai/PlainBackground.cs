// Sekai.Mysekai.PlainBackground
namespace Sekai.Mysekai;

class PlainBackground
{
    public PlainBackground()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeTexture(Texture2D texture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x20 == 0) goto B10;
        _ = UnityEngine.Renderer.material;
        if (x0 == 0) goto B10;
        UnityEngine.Material.set_mainTexture(/* … */);
        UnityEngine.Renderer.set_material(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if ((w1 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailCall(Sekai.Mysekai.PlainBackground.SetupVertices);
    }

    private void OnBeginCameraRendering(ScriptableRenderContext context, Camera cam)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B15;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B10:
        if (x19 == 0) goto B25;
        CallIndirect(x9);
        if (w0 == 0) goto B15;
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;
        goto B21;

    B15:
        return;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x21 == 0) goto B25;
        UnityEngine.Material.SetFloat(/* … */);

    B21:
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Transform.forward;
        _ = UnityEngine.Camera.nearClipPlane;
        if (x20 == 0) goto B25;
        TailCall(UnityEngine.Transform.set_position);

    B25:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.RenderPipelineManager.remove_beginCameraRendering(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B6:
        if (w8 == 0) goto B15;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B16:
        return;
    }

    private void OnEnable()
    {
        TailCall(Sekai.Mysekai.PlainBackground.SetupVertices);
    }

    public void Setup(Camera camera)
    {
        if (x0 == 0) goto B2;
        _ = UnityEngine.MeshFilter.mesh;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.Mysekai.PlainBackground.SetupVertices);

    B2:
        UnresolvedCall();
    }

    private void SetupVertices(Mesh mesh)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x1 == 0) goto B14;
        if (w8 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #2
        if (ArmCondition.LS) goto B13;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B13;
        if (x19 == 0) goto B14;
        TailCall(UnityEngine.Mesh.set_vertices);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    private void Start()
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
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.RenderPipelineManager.add_beginCameraRendering(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Renderer.material;
        UnresolvedCall();
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B9:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        return;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B21:
        UnresolvedCall();
    }

}
