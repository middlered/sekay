// Sekai.Rendering.BloomExtension
namespace Sekai.Rendering;

class BloomExtension
{
    static BloomExtension()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public BloomExtension(RTHandle sourceHandle, RTHandle destHandle, int postBlurWidth, int postBlurHeight, Material material)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B20;
        UnityEngine.Shader.PropertyToID(/* … */);
        CallConstructor<UnityEngine.RenderTextureDescriptor>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B20;
        if (w9 == 0) goto B21;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        if (x23 == 0) goto B20;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B12:
        if (w8 == 0) goto B21;
        UnresolvedCall();
        if (x8 == 0) goto B20;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B21;
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        if (x22 == 0) goto B20;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B18:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B21;
        UnresolvedCall();
        Rendering.BloomExtension.AllocTempBufferHandle(/* … */);
        Rendering.BloomExtension.SetupSizeInfo(/* … */);
        return Result();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void AllocBloomBufferHandles(int blurWidth, int blurHeight, bool requireReAllocate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B38:
        CallConstructor<UnityEngine.RenderTextureDescriptor>(/* … */);
        if (w21 == 0) goto B16;
        if (x20 == 0) goto B33;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B33;
        if (w9 == 0) goto B34;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 == 0) goto B34;
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x8 == 0) goto B33;
        if (x9 == 0) goto B33;
        // tst w10, #0xfffffffe
        if (ArmCondition.EQ) goto B34;
        // tst w10, #0xfffffffe
        if (ArmCondition.EQ) goto B34;
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        return;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x8 == 0) goto B33;
        if (w9 == 0) goto B34;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        if (x20 == 0) goto B33;
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B25:
        if (w8 == 0) goto B34;
        UnresolvedCall();
        if (x8 == 0) goto B33;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B34;
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        if (x19 == 0) goto B33;
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B31:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B34;
        UnresolvedCall();
        return;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void AllocTempBufferHandle(int width, int height, bool requireReAllocate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        CallConstructor<UnityEngine.RenderTextureDescriptor>(/* … */);
        UnityEngine.RenderTextureDescriptor.set_useMipMap(/* … */);
        UnityEngine.RenderTextureDescriptor.set_autoGenerateMips(/* … */);
        if (w20 == 0) goto B6;
        if (w8 == 0) goto B9;
        if (w8 == 0) goto B10;

    B5:
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        return;

    B6:
        if (w8 == 0) goto B11;
        if (w8 == 0) goto B12;

    B8:
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        UnresolvedCall();
        return;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B10:
        UnresolvedCall();
        goto B5;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B12:
        UnresolvedCall();
        goto B8;
    }

    private Mesh CreateSheetToTextureMesh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B35;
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

    B35:
        UnresolvedCall();
        CallConstructor<UnityEngine.Mesh>(/* … */);
        if (x20 == 0) goto B32;
        UnityEngine.Object.set_hideFlags(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        // cmp w25, w8
        if (ArmCondition.GE) goto B33;
        if (x0 == 0) goto B32;

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B32;
        // cmp x28, x8
        if (ArmCondition.GE) goto B24;
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B32;
        // cmp x28, x9
        if (ArmCondition.HS) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B32;
        // cmp x28, x9
        if (ArmCondition.HS) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B14;
        goto B32;

    B24:
        if (x0 == 0) goto B32;

    B26:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B32;
        // cmp x26, x8
        if (ArmCondition.GE) goto B8;
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B32;
        // cmp x26, x9
        if (ArmCondition.HS) goto B34;
        UnresolvedCall();
        if (x0 != 0) goto B26;

    B32:
        UnresolvedCall();

    B33:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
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
    }

    private Mesh CreateTextureToSheetMesh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B37;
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

    B37:
        UnresolvedCall();
        CallConstructor<UnityEngine.Mesh>(/* … */);
        if (x20 == 0) goto B34;
        UnityEngine.Object.set_hideFlags(/* … */);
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
        goto B9;

    B8:

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        // cmp w25, w8
        if (ArmCondition.GE) goto B35;
        if (x0 == 0) goto B34;

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B34;
        // cmp x26, x8
        if (ArmCondition.GE) goto B24;
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B34;
        // cmp x26, x9
        if (ArmCondition.HS) goto B36;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B34;
        // cmp x26, x9
        if (ArmCondition.HS) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B14;
        goto B34;

    B24:
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;

    B28:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B34;
        // cmp x28, x8
        if (ArmCondition.GE) goto B8;
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B34;
        // cmp x28, x9
        if (ArmCondition.HS) goto B36;
        UnresolvedCall();
        if (x0 != 0) goto B28;

    B34:
        UnresolvedCall();

    B35:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnityEngine.Mesh.set_vertices(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnityEngine.Mesh.set_uv(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnityEngine.Mesh.set_uv2(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnityEngine.Mesh.set_triangles(/* … */);
        return Result();

    B36:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        if (w8 == 0) goto B11;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B7:
        TailCall(Sekai.Rendering.BloomExtension.DisposeBloomHandles);

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        TailCall(Sekai.Rendering.BloomExtension.DisposeBloomHandles);
    }

    private void DisposeBloomHandles()
    {
        if (x0 == 0) goto B2;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B4;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B4:
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B15;

    B17:
        // cmp x20, x9
        if (ArmCondition.GE) goto B14;
        if (x0 == 0) goto B19;
        UnityEngine.Rendering.RTHandle.Release(/* … */);
        if (x8 == 0) goto B13;

    B19:
        // cmp x20, x9
        if (ArmCondition.HS) goto B16;
        UnresolvedCall();
        if (x8 != 0) goto B17;

    B13:
        UnresolvedCall();

    B14:
        TailCall(Unresolved);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void DrawBloomSheet(Camera camera, CommandBuffer commandBuffer)
    {
        if (x8 == 0) goto B11;
        if (w9 == 0) goto B12;
        if (x8 == 0) goto B11;
        if (x2 == 0) goto B11;
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        if (x8 == 0) goto B11;
        UnityEngine.Rendering.RenderTargetIdentifier.op_Implicit(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Rendering.CommandBuffer.SetViewProjectionMatrices(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Rendering.CommandBuffer.DrawMesh(/* … */);
        if (x20 == 0) goto B11;
        _ = UnityEngine.Camera.worldToCameraMatrix;
        _ = UnityEngine.Camera.projectionMatrix;
        UnityEngine.Rendering.CommandBuffer.SetViewProjectionMatrices(/* … */);
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    private void DrawBloomTexture(Camera camera, CommandBuffer cmd)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        if (x19 == 0) goto B29;
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        if (w8 == 0) goto B7;
        // cmp w22, #1
        if (ArmCondition.LT) goto B12;
        // cmp w22, #1
        if (ArmCondition.NE) goto B32;
        goto B34;

    B7:
        if (w8 != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        // cmp w24, w8
        if (ArmCondition.GE) goto B18;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        goto B8;

    B12:
        goto B18;

    B32:

    B33:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w24, w23
        if (ArmCondition.NE) goto B33;
        // cmp w22, w23
        if (ArmCondition.EQ) goto B18;

    B34:

    B35:
        UnresolvedCall();
        // cmp w22, w23
        if (ArmCondition.NE) goto B35;

    B18:
        if (x8 == 0) goto B29;
        if (w9 == 0) goto B30;
        if (x8 == 0) goto B29;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.Rendering.CommandBuffer.SetViewProjectionMatrices(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Rendering.CommandBuffer.DrawMesh(/* … */);
        if (x20 == 0) goto B29;
        _ = UnityEngine.Camera.worldToCameraMatrix;
        _ = UnityEngine.Camera.projectionMatrix;
        UnityEngine.Rendering.CommandBuffer.SetViewProjectionMatrices(/* … */);
        return;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
    }

    private void DrawBlur(CommandBuffer commandBuffer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (w9 == 0) goto B10;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B10;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        if (x8 == 0) goto B11;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B10;
        TailCall(UnityEngine.Rendering.Blitter.BlitCameraTexture);

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public void Execute(CommandBuffer commandBuffer, Camera camera, Material material, int postWidth, int postHeight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();

    B25:
        Rendering.BloomExtension.SetupTexture(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B10;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B24;

    B10:
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B12:
        if (w8 == 0) goto B19;

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;
        goto B23;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        if (w8 != 0) goto B13;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);

    B23:
        Rendering.BloomExtension.CreateTextureToSheetMesh(/* … */);
        UnresolvedCall();
        Rendering.BloomExtension.CreateSheetToTextureMesh(/* … */);
        UnresolvedCall();

    B24:
        Rendering.BloomExtension.DrawBloomSheet(/* … */);
        Rendering.BloomExtension.DrawBlur(/* … */);
        TailCall(Sekai.Rendering.BloomExtension.DrawBloomTexture);
    }

    public void SetupBloom(RTHandle sourceHandle, RTHandle destHandle)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void SetupSizeInfo(int postWidth, int postHeight, out int blurWidth, out int blurHeight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B91:
        CallConstructor<Rendering.BloomExtension.Size>(/* … */);
        Rendering.BloomExtension.Size.IsEqual(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B3:
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B80;
        if (x22 == 0) goto B88;
        UnresolvedCall();
        if (w0 == 0) goto B17;
        // cmp w2, #1
        if (ArmCondition.LT) goto B18;
        System.Array.Clear(/* … */);
        goto B18;

    B13:
        if (x22 == 0) goto B88;
        UnresolvedCall();
        if (w0 == 0) goto B93;
        // cmp w2, #1
        if (ArmCondition.LT) goto B82;
        System.Array.Clear(/* … */);
        goto B82;

    B93:

    B82:
        if (w8 != 0) goto B84;

    B94:
        UnresolvedCall();

    B84:
        // cmp w22, w8
        if (ArmCondition.GE) goto B3;
        UnresolvedCall();
        // fcmp s1, s3
        // fcmp s0, s3
        CallConstructor<Rendering.BloomExtension.Size>(/* … */);
        if (x23 == 0) goto B88;
        UnresolvedCall();
        if (w8 != 0) goto B84;
        goto B94;

    B17:

    B18:
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x8 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<Rendering.BloomExtension.BloomTextureInfo>(/* … */);
        if (x0 == 0) goto B88;
        UnresolvedCall();
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<Rendering.BloomExtension.BloomTextureInfo>(/* … */);
        if (x0 == 0) goto B88;
        UnresolvedCall();
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<Rendering.BloomExtension.BloomTextureInfo>(/* … */);
        if (x0 == 0) goto B88;
        UnresolvedCall();
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<Rendering.BloomExtension.BloomTextureInfo>(/* … */);
        if (x0 == 0) goto B88;
        UnresolvedCall();
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<Rendering.BloomExtension.BloomTextureInfo>(/* … */);
        if (x0 == 0) goto B88;
        UnresolvedCall();
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<Rendering.BloomExtension.BloomTextureInfo>(/* … */);
        if (x0 == 0) goto B88;
        UnresolvedCall();
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<Rendering.BloomExtension.BloomTextureInfo>(/* … */);
        if (x0 == 0) goto B88;
        UnresolvedCall();

    B80:
        return;

    B88:
        UnresolvedCall();
    }

    private void SetupTexture(CommandBuffer commandBuffer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<Rendering.BloomExtension.Size>(/* … */);
        Rendering.BloomExtension.AllocTempBufferHandle(/* … */);
        Rendering.BloomExtension.SetupSizeInfo(/* … */);
        Rendering.BloomExtension.AllocBloomBufferHandles(/* … */);
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        if (x19 == 0) goto B6;
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public int get_DestPropertyId()
    {
        return Result();
    }

}
