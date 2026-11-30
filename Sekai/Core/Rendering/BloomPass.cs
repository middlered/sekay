// Sekai.Core.Rendering.BloomPass
namespace Sekai.Core.Rendering;

class BloomPass
{
    static BloomPass()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public BloomPass()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    private Mesh CreateSheetToTextureMesh()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Mesh>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B8;

    B7:

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w25, w8
        if (ArmCondition.GE) goto B32;
        if (x0 == 0) goto B34;

    B13:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B34;
        // cmp x28, x8
        if (ArmCondition.GE) goto B23;
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B34;
        // cmp x28, x9
        if (ArmCondition.HS) goto B35;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B34;
        // cmp x28, x9
        if (ArmCondition.HS) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B13;
        goto B34;

    B23:
        if (x0 == 0) goto B34;

    B25:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B34;
        // cmp x26, x8
        if (ArmCondition.GE) goto B7;
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B34;
        // cmp x26, x9
        if (ArmCondition.HS) goto B35;
        UnresolvedCall();
        if (x0 != 0) goto B25;
        goto B34;

    B32:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 == 0) goto B34;
        UnityEngine.Mesh.set_vertices(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnityEngine.Mesh.set_uv(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnityEngine.Mesh.set_uv2(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnityEngine.Mesh.set_triangles(/* … */);
        return Result();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
    }

    private Mesh CreateTextureToSheetMesh()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Mesh>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x27 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B8;

    B7:

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w25, w8
        if (ArmCondition.GE) goto B35;
        if (x0 == 0) goto B37;
        goto B14;

    B13:
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B37;
        // cmp x22, x8
        if (ArmCondition.GE) goto B24;
        if (x0 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B37;
        // cmp x22, x9
        if (ArmCondition.HS) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B37;
        // cmp x22, x9
        if (ArmCondition.HS) goto B38;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();
        goto B13;

    B24:
        if (x0 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;

    B28:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B37;
        // cmp x28, x8
        if (ArmCondition.GE) goto B7;
        if (x0 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B37;
        // cmp x28, x9
        if (ArmCondition.HS) goto B38;
        UnresolvedCall();
        if (x0 != 0) goto B28;
        goto B37;

    B35:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 == 0) goto B37;
        UnityEngine.Mesh.set_vertices(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnityEngine.Mesh.set_uv(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnityEngine.Mesh.set_uv2(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnityEngine.Mesh.set_triangles(/* … */);
        return Result();

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
    }

    public override void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B3:
        if (w8 == 0) goto B13;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B5:
        if (w8 == 0) goto B17;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B7:
        UnityEngine.RenderTexture.ReleaseTemporary(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.DestroyImmediate(/* … */);
        if (w8 != 0) goto B4;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Object.DestroyImmediate(/* … */);
        if (w8 != 0) goto B6;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B18:
        return;
    }

    private void DrawBloomSheet(ScriptableRenderContext context, Camera camera, CommandBuffer commandBuffer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        UnityEngine.Rendering.RenderTargetIdentifier.op_Implicit(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Rendering.CommandBuffer.SetViewProjectionMatrices(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Rendering.CommandBuffer.DrawMesh(/* … */);
        if (x20 == 0) goto B13;
        _ = UnityEngine.Camera.worldToCameraMatrix;
        _ = UnityEngine.Camera.projectionMatrix;
        UnityEngine.Rendering.CommandBuffer.SetViewProjectionMatrices(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void DrawBloomTexture(ScriptableRenderContext context, Camera camera, CommandBuffer commandBuffer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B32;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B32;
        // cmp w9, #6
        if (ArmCondition.LS) goto B33;
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        if (w8 == 0) goto B11;
        // cmp w22, #1
        if (ArmCondition.LT) goto B16;
        // cmp w22, #1
        if (ArmCondition.NE) goto B17;
        goto B20;

    B11:
        if (w8 != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        // cmp w25, w8
        if (ArmCondition.GE) goto B22;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        goto B12;

    B16:
        goto B22;

    B17:

    B18:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w25, w24
        if (ArmCondition.NE) goto B18;
        // cmp w22, w24
        if (ArmCondition.EQ) goto B22;

    B20:

    B21:
        UnresolvedCall();
        // cmp w22, w24
        if (ArmCondition.NE) goto B21;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnityEngine.Rendering.CommandBuffer.SetViewProjectionMatrices(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.Rendering.CommandBuffer.DrawMesh(/* … */);
        if (x20 == 0) goto B32;
        _ = UnityEngine.Camera.worldToCameraMatrix;
        _ = UnityEngine.Camera.projectionMatrix;
        UnityEngine.Rendering.CommandBuffer.SetViewProjectionMatrices(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        return;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
    }

    private void DrawBlur(ScriptableRenderContext context, Camera camera, CommandBuffer commandBuffer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        UnityEngine.Rendering.CommandBuffer.Blit(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        UnityEngine.Rendering.CommandBuffer.Blit(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public override void Execute(ScriptableRenderContext context, Camera camera, RenderPassData renderPassData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B2:
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        if (x8 == 0) goto B11;

    B3:
        Core.Rendering.BloomPass.SetupMaterial(/* … */);
        Core.Rendering.BloomPass.SetupTexture(/* … */);
        if (w8 == 0) goto B21;
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B6:
        if (w8 == 0) goto B16;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;
        goto B20;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        if (x8 != 0) goto B3;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.DestroyImmediate(/* … */);
        if (w8 != 0) goto B7;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.DestroyImmediate(/* … */);

    B20:
        Core.Rendering.BloomPass.CreateTextureToSheetMesh(/* … */);
        UnresolvedCall();
        Core.Rendering.BloomPass.CreateSheetToTextureMesh(/* … */);
        UnresolvedCall();

    B21:
        Core.Rendering.BloomPass.DrawBloomSheet(/* … */);
        Core.Rendering.BloomPass.DrawBlur(/* … */);
        Core.Rendering.BloomPass.DrawBloomTexture(/* … */);
        Core.Rendering.BloomPass.ReleaseTextures(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        TailCall(UnityEngine.Rendering.CommandBufferPool.Release);
    }

    private void ReleaseTextures(ScriptableRenderContext context, Camera camera, CommandBuffer commandBuffer)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B3:
        if (x19 == 0) goto B12;

    B4:
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Rendering.CommandBuffer.ReleaseTemporaryRT(/* … */);
        UnityEngine.Rendering.CommandBuffer.ReleaseTemporaryRT(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        return;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B11:
        UnityEngine.RenderTexture.ReleaseTemporary(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B4;

    B12:
        UnresolvedCall();
    }

    public override void Setup()
    {
        TailCall(Sekai.Core.Rendering.BloomPass.SetupMaterial);
    }

    private void SetupMaterial()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B3:
        if (w8 == 0) goto B11;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;

    B5:
        if (w8 == 0) goto B13;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B7:
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B10:
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B5;

    B12:
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B14:
        return;
    }

    private void SetupTexture(ScriptableRenderContext context, Camera camera, CommandBuffer commandBuffer, RenderPassData renderPassData)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp w20, w8
        if (ArmCondition.NE) goto B7;
        // cmp w25, w8
        if (ArmCondition.NE) goto B8;
        goto B22;

    B7:

    B8:
        if (x21 == 0) goto B96;
        UnresolvedCall();
        if (w0 == 0) goto B12;
        // cmp w2, #1
        if (ArmCondition.LT) goto B13;
        System.Array.Clear(/* … */);
        goto B13;

    B12:

    B13:
        if (w8 != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        // cmp w23, w9
        if (ArmCondition.GE) goto B21;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        if (x0 == 0) goto B96;
        // fcmp s1, s2
        // fcmp s0, s2
        UnresolvedCall();
        if (w8 != 0) goto B15;
        goto B14;

    B21:

    B22:
        CallConstructor<UnityEngine.RenderTextureDescriptor>(/* … */);
        UnityEngine.RenderTextureDescriptor.set_useMipMap(/* … */);
        UnityEngine.RenderTextureDescriptor.set_autoGenerateMips(/* … */);
        UnityEngine.RenderTexture.GetTemporary(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B96;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x8 == 0) goto B96;
        // cmp w9, #6
        if (ArmCondition.LS) goto B97;
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        if (x8 == 0) goto B96;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B97;
        UnityEngine.Rendering.RenderTargetIdentifier.op_Implicit(/* … */);
        UnityEngine.Rendering.CommandBuffer.Blit(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        if (x8 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        CallConstructor<UnityEngine.RenderTextureDescriptor>(/* … */);
        UnityEngine.Rendering.CommandBuffer.GetTemporaryRT(/* … */);
        UnityEngine.Rendering.CommandBuffer.GetTemporaryRT(/* … */);
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        if (w8 == 0) goto B95;
        if (x21 == 0) goto B96;
        UnresolvedCall();
        if (w0 == 0) goto B41;
        // cmp w2, #1
        if (ArmCondition.LT) goto B42;
        System.Array.Clear(/* … */);
        goto B42;

    B41:

    B42:
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        if (x8 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<Core.Rendering.BloomPass.BloomTextureInfo>(/* … */);
        if (x0 == 0) goto B96;
        UnresolvedCall();
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<Core.Rendering.BloomPass.BloomTextureInfo>(/* … */);
        if (x0 == 0) goto B96;
        UnresolvedCall();
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<Core.Rendering.BloomPass.BloomTextureInfo>(/* … */);
        if (x0 == 0) goto B96;
        UnresolvedCall();
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<Core.Rendering.BloomPass.BloomTextureInfo>(/* … */);
        if (x0 == 0) goto B96;
        UnresolvedCall();
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<Core.Rendering.BloomPass.BloomTextureInfo>(/* … */);
        if (x0 == 0) goto B96;
        UnresolvedCall();
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<Core.Rendering.BloomPass.BloomTextureInfo>(/* … */);
        if (x0 == 0) goto B96;
        UnresolvedCall();

    B95:
        return;

    B96:
        UnresolvedCall();

    B97:
        UnresolvedCall();
    }

}
