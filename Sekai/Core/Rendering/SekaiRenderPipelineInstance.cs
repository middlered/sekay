// Sekai.Core.Rendering.SekaiRenderPipelineInstance
namespace Sekai.Core.Rendering;

class SekaiRenderPipelineInstance
{
    public SekaiRenderPipelineInstance(SekaiRenderPipelineAsset asset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        CallConstructor<UnityEngine.Rendering.RenderPipeline>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.Rendering.RenderLightingParameter>(/* … */);
        TailCall(Unresolved);
    }

    protected override void Dispose(bool disposing)
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        if (w20 == 0) goto B15;
        if (x0 == 0) goto B17;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        Core.Rendering.SekaiRenderLoop.Dispose(/* … */);
        goto B6;

    B14:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void Render(ScriptableRenderContext context, Camera[] cameras)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Rendering.RenderPipeline.BeginFrameRendering(/* … */);
        if (x8 == 0) goto B28;
        UnityEngine.Rendering.GraphicsSettings.set_useScriptableRenderPipelineBatching(/* … */);
        Core.Rendering.SekaiRenderPipelineInstance.UpdateLightingParameter(/* … */);
        if (x19 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;

    B6:
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        CallConstructor<Core.Rendering.SekaiRenderLoop>(/* … */);
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B10:
        if (x8 == 0) goto B28;
        if (x23 == 0) goto B13;
        if (w8 != 0) goto B13;
        if (w8 == 0) goto B34;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B21:
        goto B14;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B13:

    B14:
        UnityEngine.Rendering.RenderPipeline.BeginCameraRendering(/* … */);
        Core.Rendering.SekaiRenderPipelineInstance.UpdateCameraShaderProperty(/* … */);
        if (x0 == 0) goto B28;
        Core.Rendering.SekaiRenderLoop.Render(/* … */);
        UnityEngine.Rendering.RenderPipeline.EndCameraRendering(/* … */);
        // cmp x26, x8
        if (ArmCondition.LT) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if (x0 == 0) goto B28;
        UnityEngine.RenderTexture.Release(/* … */);
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Rendering.ScriptableRenderContext.Submit(/* … */);
        UnityEngine.Rendering.RenderPipeline.EndFrameRendering(/* … */);
        return;

    B28:
        UnresolvedCall();
    }

    public void TakeScreenShot(RenderTexture screenShotRenderTexture)
    {
        TailCall(Unresolved);
    }

    private void UpdateCameraShaderProperty(Camera camera, RenderCameraSettings.Data cameraData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Core.Rendering.RenderUtility.GetFlareLightFactor(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Shader.SetGlobalVector(/* … */);
        if (x8 == 0) goto B14;
        UnityEngine.Shader.SetGlobalColor(/* … */);
        if (x19 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 != 0) goto B18;
        goto B12;

    B11:
        if (w8 != 0) goto B18;

    B12:
        UnresolvedCall();

    B18:
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void UpdateLightingParameter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B53;
        UnityEngine.Shader.set_globalMaximumLOD(/* … */);
        if (x8 == 0) goto B53;
        // cmp w8, #1
        if (ArmCondition.NE) goto B56;
        UnityEngine.Shader.EnableKeyword(/* … */);
        if (w8 != 0) goto B7;
        goto B6;

    B56:
        UnityEngine.Shader.DisableKeyword(/* … */);
        if (w8 != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalColor(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalVector(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalVector(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalColor(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalVector(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalColor(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalColor(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalVectorArray(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalVectorArray(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalVectorArray(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalVectorArray(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalFloatArray(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalFloatArray(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalColor(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalVector(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B53;
        // cmp w8, #0
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B53;
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B53;
        // cmp w8, #0
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B53;
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        UnresolvedCall();
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B53;
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B53;
        if (w8 == 0) goto B37;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B38;

    B30:
        if (w8 == 0) goto B48;

    B31:
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        // fcmp s10, #0.0
        if (ArmCondition.LE) goto B50;
        if (w8 == 0) goto B49;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B50;

    B34:
        TailCall(UnityEngine.Shader.EnableKeyword);

    B37:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B30;

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnityEngine.Shader.SetGlobalTexture(/* … */);
        if (x19 == 0) goto B53;
        CallIndirect(x9);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalVector(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();

    B60:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        // fcmp s10, #0.0
        if (ArmCondition.NE) goto B51;
        if (w8 == 0) goto B52;

    B47:
        UnityEngine.Shader.SetGlobalVector(/* … */);
        if (w8 != 0) goto B31;

    B48:
        UnresolvedCall();
        goto B31;

    B49:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B34;

    B50:
        TailCall(UnityEngine.Shader.DisableKeyword);

    B51:
        if (w8 != 0) goto B47;

    B52:
        UnresolvedCall();
        goto B47;

    B53:
        UnresolvedCall();
    }

    public SekaiRenderPipelineAsset get_Asset()
    {
        return Result();
    }

    public RenderLightingParameter get_LightingParameter()
    {
        return Result();
    }

}
