// Sekai.Rendering.Mysekai.ParticleBloom
namespace Sekai.Rendering.Mysekai;

class ParticleBloom
{
    public ParticleBloom(int maxPyramidSize)
    {
        // Generated implementations: 2, 208 bytes total.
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ProfilingSampler>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B22;
        if (w8 == 0) goto B23;
        UnityEngine.Rendering.RenderTargetBinding.set_colorLoadActions(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.RenderTargetBinding.set_colorStoreActions(/* … */);
        UnityEngine.Rendering.RenderTargetBinding.set_depthLoadAction(/* … */);
        UnityEngine.Rendering.RenderTargetBinding.set_depthStoreAction(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Linq.Enumerable.Range(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x21 != 0) goto B14;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Range(/* … */);
        if (w8 == 0) goto B17;
        if (x21 != 0) goto B21;
        goto B18;

    B17:
        UnresolvedCall();
        if (x21 != 0) goto B21;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    public void Cleanup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B23;
        if (w9 == 0) goto B24;

    B22:
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        if (x9 != 0) goto B6;
        goto B19;

    B23:
        UnresolvedCall();
        if (w9 != 0) goto B22;

    B24:
        UnresolvedCall();
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        if (x9 == 0) goto B19;

    B6:
        if (x20 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B10;

    B9:
        // cmp x21, w8, sxtw
        if (ArmCondition.GE) goto B12;

    B10:
        if (x0 == 0) goto B9;
        UnityEngine.Rendering.RTHandle.Release(/* … */);
        goto B9;

    B12:
        if (x9 == 0) goto B20;

    B13:
        if (x19 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B17;

    B16:
        // cmp x20, w8, sxtw
        if (ArmCondition.GE) goto B19;

    B17:
        if (x0 == 0) goto B16;
        UnityEngine.Rendering.RTHandle.Release(/* … */);
        goto B16;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public void Render(CommandBuffer cmd, RTHandle source, RenderTextureDescriptor sourceDesc, GraphicsFormat defaultHDRFormat, bool useRGBM, Material uberMaterial)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.Rendering.VolumeManager.instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Rendering.VolumeManager.instance;
        if (x0 == 0) goto B10;

    B6:
        if (x0 == 0) goto B10;
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        UnresolvedCall();
        _ = Rendering.Mysekai.ParticleBloom.IsActive;
        if (w0 == 0) goto B9;
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        Rendering.Mysekai.ParticleBloom.RenderBloom(/* … */);
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
        // cmp w1, #1
        if (ArmCondition.NE) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x19 == 0) goto B9;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RenderBloom(CommandBuffer cmd, RTHandle source, RenderTextureDescriptor sourceDesc, GraphicsFormat defaultHDRFormat, bool useRGBM, Material uberMaterial)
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

    B2:
        if (x8 == 0) goto B139;
        if (x0 == 0) goto B139;
        CallIndirect(x9);
        // fcmp s0, s1
        if ((w8 & (1UL << 0)) != 0) goto B143;
        UnresolvedCall();

    B143:
        if (w8 != 0) goto B145;
        UnresolvedCall();

    B145:
        System.Math.Log(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B147;
        UnresolvedCall();

    B147:
        if (w8 != 0) goto B149;
        UnresolvedCall();

    B149:
        // fcmp s0, s1
        if (x24 == 0) goto B139;
        UnityEngine.Material.set_shaderKeywords(/* … */);
        if (x8 == 0) goto B139;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Rendering.CoreUtils.SetKeyword(/* … */);
        if (x8 == 0) goto B139;
        if (x0 == 0) goto B139;
        CallIndirect(x9);
        if (x8 == 0) goto B139;
        if (x0 == 0) goto B139;
        CallIndirect(x9);
        UnityEngine.Mathf.GammaToLinearSpace(/* … */);
        if (x8 == 0) goto B139;
        if (x0 == 0) goto B139;
        CallIndirect(x9);
        // fcmp s0, s1
        // fcmp s0, #0.0
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x28 == 0) goto B139;
        UnityEngine.Material.SetVector(/* … */);
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        if (x8 == 0) goto B139;
        if (x19 == 0) goto B139;
        if (x8 == 0) goto B139;
        if (w9 == 0) goto B140;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (w8 == 0) goto B140;
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x8 == 0) goto B139;
        if (x8 == 0) goto B139;
        if (x9 == 0) goto B139;
        if (w10 == 0) goto B140;
        if (w10 == 0) goto B140;
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x8 == 0) goto B139;
        if (x8 == 0) goto B139;
        if (w9 == 0) goto B140;
        if (x8 == 0) goto B139;
        if (x9 == 0) goto B139;
        if (w10 == 0) goto B140;
        UnityEngine.Rendering.RenderTargetBinding.set_colorRenderTargets(/* … */);
        if (x8 == 0) goto B139;
        if (x8 == 0) goto B139;
        if (w9 == 0) goto B140;
        if (x8 == 0) goto B139;
        UnityEngine.Rendering.RenderTargetBinding.set_depthRenderTarget(/* … */);
        if (x23 == 0) goto B139;
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        if (x25 == 0) goto B139;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B159;
        UnresolvedCall();

    B159:
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnityEngine.Rendering.Blitter.BlitTexture(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalInt(/* … */);
        if (x8 == 0) goto B139;
        // cmp w8, w22
        // cmp w8, #6
        // cmp w22, #1
        if (x8 == 0) goto B139;
        if (x8 == 0) goto B139;
        if (w9 == 0) goto B140;
        // cmp w22, #2
        if (ArmCondition.LT) goto B67;

    B55:
        if (x8 == 0) goto B139;
        if (x26 == 0) goto B139;
        // cmp x28, x9
        if (ArmCondition.HS) goto B140;
        if (x21 == 0) goto B139;
        if (x8 == 0) goto B139;
        // cmp x28, x9
        if (ArmCondition.HS) goto B140;
        if (w8 != 0) goto B167;
        UnresolvedCall();

    B167:
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x8 == 0) goto B139;
        // cmp x28, x9
        if (ArmCondition.HS) goto B140;
        // cmp x28, x9
        if (ArmCondition.HS) goto B140;
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        Rendering.Mysekai.MysekaiBlitter.Blit(/* … */);
        // cmp x22, x28
        if (ArmCondition.NE) goto B55;

    B67:
        if (ArmCondition.MI) goto B180;
        if (x10 == 0) goto B139;
        if (x8 == 0) goto B139;
        // cmp x9, x11
        if (ArmCondition.HS) goto B140;
        if (x11 == 0) goto B139;
        // cmp x12, x22
        if (ArmCondition.LS) goto B140;
        if (x10 == 0) goto B139;
        // cmp x12, x22
        if (ArmCondition.LS) goto B140;
        if (w8 != 0) goto B176;
        UnresolvedCall();

    B176:
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        Rendering.Mysekai.MysekaiBlitter.Blit(/* … */);
        if (w22 == 0) goto B180;
        goto B80;

    B177:
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        Rendering.Mysekai.MysekaiBlitter.Blit(/* … */);
        // cmp x22, #3
        if (ArmCondition.EQ) goto B180;

    B80:
        if (x9 == 0) goto B139;
        if (x8 == 0) goto B139;
        // cmp x10, x11
        if (ArmCondition.HS) goto B140;
        if (x10 == 0) goto B139;
        // cmp x11, x12
        if (ArmCondition.HS) goto B140;
        if (x9 == 0) goto B139;
        // cmp x11, x12
        if (ArmCondition.HS) goto B140;
        if (w8 != 0) goto B177;
        UnresolvedCall();
        goto B177;

    B180:
        if (x8 == 0) goto B139;
        if (x0 == 0) goto B139;
        CallIndirect(x9);
        // cmp w0, #0
        if (w8 != 0) goto B93;
        UnresolvedCall();

    B93:
        if (x21 == 0) goto B139;
        UnityEngine.Material.SetVector(/* … */);
        if (x8 == 0) goto B139;
        if (x0 == 0) goto B139;
        CallIndirect(x9);
        UnityEngine.Mathf.GammaToLinearSpace(/* … */);
        UnityEngine.Mathf.GammaToLinearSpace(/* … */);
        UnityEngine.Mathf.GammaToLinearSpace(/* … */);
        if (w8 == 0) goto B103;
        UnityEngine.Rendering.ColorUtils.Luminance(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B104;

    B182:
        goto B183;

    B103:
        UnresolvedCall();
        UnityEngine.Rendering.ColorUtils.Luminance(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.GT) goto B182;

    B104:

    B183:
        if (x8 == 0) goto B139;
        if (x0 == 0) goto B139;
        CallIndirect(x9);
        if (w8 != 0) goto B186;
        UnresolvedCall();

    B186:
        UnityEngine.Material.SetVector(/* … */);
        if (x8 == 0) goto B139;
        if (x8 == 0) goto B139;
        if (w9 == 0) goto B140;
        if (x8 == 0) goto B139;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        // cmp w8, #0
        UnityEngine.Material.SetFloat(/* … */);
        if (x8 == 0) goto B139;
        if (x0 == 0) goto B139;
        CallIndirect(x9);
        if (w8 != 0) goto B189;
        UnresolvedCall();

    B189:
        UnityEngine.Material.SetFloat(/* … */);
        if (x8 == 0) goto B139;
        if (x0 == 0) goto B139;
        CallIndirect(x9);
        if (w9 == 0) goto B192;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B123;

    B121:
        _ = UnityEngine.Texture2D.blackTexture;
        goto B126;

    B192:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B121;

    B123:
        if (x8 == 0) goto B139;
        if (x0 == 0) goto B139;
        CallIndirect(x9);

    B126:
        if (x0 == 0) goto B139;
        CallIndirect(x9);
        CallIndirect(x9);
        if (x9 == 0) goto B139;
        if (x0 == 0) goto B139;
        CallIndirect(x9);
        // fcmp s11, s12
        if (ArmCondition.LE) goto B132;
        if (w8 != 0) goto B137;
        goto B136;

    B132:
        // fcmp s12, s11
        if (ArmCondition.LE) goto B196;
        if (w8 != 0) goto B137;
        goto B136;

    B196:
        if (w8 != 0) goto B137;

    B136:
        UnresolvedCall();

    B137:
        UnityEngine.Material.SetVector(/* … */);
        UnityEngine.Material.SetFloat(/* … */);
        UnityEngine.Material.SetTexture(/* … */);
        if (x8 == 0) goto B139;
        // fcmp s8, #0.0
        UnityEngine.Material.EnableKeyword(/* … */);
        return;

    B139:
        UnresolvedCall();

    B140:
        UnresolvedCall();
    }

    private bool get_IsActive()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B10:
        if (x19 == 0) goto B15;
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (w0 == 0) goto B3;
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        // fcmp s0, s1
        return Result();

    B15:
        UnresolvedCall();
    }

}
