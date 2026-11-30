// Sekai.Rendering.PlanarReflectionPass
namespace Sekai.Rendering;

class PlanarReflectionPass
{
    public PlanarReflectionPass()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<UnityEngine.Rendering.ShaderTagId>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ProfilingSampler>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<UnityEngine.Rendering.Universal.ScriptableRenderPass>(/* … */);
        return Result();
    }

    private void CalculateReflectionMatrix(ref Matrix4x4 reflectionMat, PlanarReflectionPass.Plane plane)
    {
        return;
    }

    private PlanarReflectionPass.Plane CameraSpacePlane(Matrix4x4 worldToCameraMatrix, Vector3 pos, Vector3 normal, float sideSign)
    {
        UnityEngine.Matrix4x4.MultiplyPoint(/* … */);
        UnityEngine.Matrix4x4.MultiplyVector(/* … */);
        if (w8 == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        // fcmp s2, s0
        if (ArmCondition.LE) goto B4;
        goto B7;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:

    B7:
        return Result();

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        goto B2;
    }

    public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
    {
        if (w8 == 0) goto B2;
        UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureTarget(/* … */);
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureClear);

    B2:
        return;
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B2:
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Rendering.RTHandle.Release);

    B4:
        return;
    }

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B60;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B60;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B60;

    B7:
        if (w8 == 0) goto B60;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        if (x0 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x0 == 0) goto B62;
        _ = UnityEngine.Transform.localToWorldMatrix;
        if (x19 == 0) goto B63;
        UnityEngine.Rendering.CommandBuffer.DrawMesh(/* … */);
        goto B12;

    B24:

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B67;
        // cmp w23, #6
        if (ArmCondition.EQ) goto B28;
        if (w23 != 0) goto B52;

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        if (x19 == 0) goto B68;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if (w8 == 0) goto B43;
        if (w8 == 0) goto B44;

    B33:
        if (x23 == 0) goto B45;

    B34:
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = UnityEngine.Transform.up;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnityEngine.Matrix4x4.Scale(/* … */);
        UnityEngine.Matrix4x4.op_Multiply(/* … */);
        if (x22 == 0) goto B69;
        _ = UnityEngine.Camera.worldToCameraMatrix;
        UnityEngine.Matrix4x4.op_Multiply(/* … */);
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        Rendering.PlanarReflectionPass.CameraSpacePlane(/* … */);
        UnityEngine.Camera.CalculateObliqueMatrix(/* … */);
        UnityEngine.Matrix4x4.op_Multiply(/* … */);
        UnityEngine.Camera.set_cullingMatrix(/* … */);
        UnityEngine.Camera.TryGetCullingParameters(/* … */);
        UnityEngine.Camera.ResetCullingMatrix(/* … */);
        UnityEngine.Rendering.ScriptableRenderContext.Cull(/* … */);
        if (w8 == 0) goto B46;
        goto B47;

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B44:
        UnresolvedCall();
        if (x23 != 0) goto B34;

    B45:
        UnresolvedCall();
        goto B70;

    B46:

    B47:
        UnityEngine.Rendering.Universal.ScriptableRenderPass.CreateDrawingSettings(/* … */);
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        _ = UnityEngine.Rendering.RenderQueueRange.all;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<UnityEngine.Rendering.FilteringSettings>(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetViewProjectionMatrices(/* … */);
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        UnityEngine.Rendering.ScriptableRenderContext.DrawRenderers(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.Universal.CameraData.GetViewMatrix(/* … */);
        UnityEngine.Rendering.Universal.CameraData.GetProjectionMatrix(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetViewProjectionMatrices(/* … */);

    B52:
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x0 != 0) goto B66;
        // cmp w23, #9
        if (ArmCondition.EQ) goto B55;
        if (w23 != 0) goto B60;

    B55:
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        UnityEngine.Rendering.CommandBufferPool.Release(/* … */);

    B60:
        // cmp x9, x8
        if (ArmCondition.NE) goto B64;
        return;

    B62:
        UnresolvedCall();
        goto B70;

    B63:
        UnresolvedCall();
        goto B70;

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();
        goto B70;

    B66:
        UnresolvedCall();
        goto B70;

    B67:
        UnresolvedCall();
        goto B70;

    B68:
        UnresolvedCall();
        goto B70;

    B69:
        UnresolvedCall();

    B70:
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;

    B104:
        goto B117;

    B106:
        UnresolvedCall();
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;

    B113:
        // cmp w22, #1
        if (ArmCondition.NE) goto B116;
        UnresolvedCall();
        UnresolvedCall();
        goto B25;

    B116:
        UnresolvedCall();

    B117:
        // cmp w22, #1
        if (ArmCondition.NE) goto B120;
        UnresolvedCall();
        UnresolvedCall();
        goto B52;

    B120:
        UnresolvedCall();
        goto B106;
        if (w1 == 0) goto B106;
        UnresolvedCall();
    }

    public void SetPass(Material drawStencilMaterial, PlanarReflectionInfo info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        // cmp w21, #2
        // cmp w9, #2
        if (w8 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        TailCall(UnityEngine.Shader.SetGlobalTexture);

    B6:
        return;
    }

    public void SetShaderEnableKeyword(bool enablePlanarReflection)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B4;
        TailCall(UnityEngine.Shader.EnableKeyword);

    B4:
        TailCall(UnityEngine.Shader.DisableKeyword);
    }

    public bool get_EnableObjectTransparentSorting()
    {
        return Result();
    }

    public bool get_EnablePlanarReflection()
    {
        return Result();
    }

    public static PlanarReflectionPass get_Instance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B4:
        UnresolvedCall();
        CallConstructor<Rendering.PlanarReflectionPass>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public List<Mesh> get_Meshes()
    {
        return Result();
    }

    public Transform get_TargetTransform()
    {
        return Result();
    }

    public void set_EnableObjectTransparentSorting(bool value)
    {
        return;
    }

    public void set_EnablePlanarReflection(bool value)
    {
        return;
    }

    public void set_Meshes(List<Mesh> value)
    {
        TailCall(Unresolved);
    }

    public void set_TargetTransform(Transform value)
    {
        TailCall(Unresolved);
    }

}
