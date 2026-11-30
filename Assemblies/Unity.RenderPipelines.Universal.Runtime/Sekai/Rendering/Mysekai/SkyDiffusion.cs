// Sekai.Rendering.Mysekai.SkyDiffusion
namespace Sekai.Rendering.Mysekai;

class SkyDiffusion
{
    public SkyDiffusion(int maxPyramidSize)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnityEngine.Shader.Find(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ProfilingSampler>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B20;
        UnresolvedCall();
        System.Linq.Enumerable.Range(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x21 != 0) goto B12;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Range(/* … */);
        if (w8 == 0) goto B15;
        if (x21 != 0) goto B19;
        goto B16;

    B15:
        UnresolvedCall();
        if (x21 != 0) goto B19;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B20:
        UnresolvedCall();
    }

    public void Cleanup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        if (x9 != 0) goto B6;
        goto B19;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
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

    public void Render(CommandBuffer cmd, RTHandle source, RenderTextureDescriptor sourceDesc, Material uberMaterial)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.Rendering.VolumeManager.instance;
        if (x0 != 0) goto B6;
        goto B24;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Rendering.VolumeManager.instance;
        if (x0 == 0) goto B24;

    B6:
        if (x0 == 0) goto B24;
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        UnresolvedCall();
        _ = Rendering.Mysekai.SkyDiffusion.IsActive;
        if ((w0 & (1UL << 0)) == 0) goto B22;
        Rendering.Mysekai.SkyDiffusion.RenderSkyColorDiffusion(/* … */);
        if (x20 == 0) goto B24;
        UnityEngine.Material.EnableKeyword(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        CallIndirect(x10);
        UnityEngine.Material.SetFloat(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        UnityEngine.Material.SetFloat(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        UnityEngine.Material.SetInt(/* … */);
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (w9 == 0) goto B25;
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        if (x19 == 0) goto B24;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        return;

    B22:
        if (x20 == 0) goto B24;
        TailCall(UnityEngine.Material.DisableKeyword);

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

    private void RenderSkyColorDiffusion(CommandBuffer cmd, RTHandle source, RenderTextureDescriptor sourceDesc)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        CallIndirect(x9);
        // fcmp s0, s1
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        if (w8 == 0) goto B74;
        if (w8 == 0) goto B75;

    B6:
        System.Math.Log(/* … */);
        if (w8 == 0) goto B76;
        if (w8 == 0) goto B77;

    B8:
        // fcmp s0, s1
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        CallIndirect(x9);
        // cmp w22, w0
        // cmp w22, #1
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        CallIndirect(x9);
        // fcmp s0, s3
        // fcmp s0, #0.0
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x22 == 0) goto B78;
        UnityEngine.Material.SetFloat(/* … */);
        if (x8 == 0) goto B78;
        if (x26 == 0) goto B78;
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B79;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if (w8 == 0) goto B79;
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x8 == 0) goto B78;
        if (x8 == 0) goto B78;
        if (x9 == 0) goto B78;
        if (w10 == 0) goto B79;
        if (w10 == 0) goto B79;
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x8 == 0) goto B78;
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B79;
        Rendering.Mysekai.MysekaiBlitter.Blit(/* … */);
        // cmp w23, #2
        if (ArmCondition.LT) goto B49;

    B32:
        if (x8 == 0) goto B78;
        if (x27 == 0) goto B78;
        if (x8 == 0) goto B78;
        // cmp x26, x9
        if (ArmCondition.HS) goto B79;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        // cmp x26, x8
        if (ArmCondition.HS) goto B79;
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x8 == 0) goto B78;
        if (x8 == 0) goto B78;
        if (x9 == 0) goto B78;
        // cmp x26, x10
        if (ArmCondition.HS) goto B79;
        // cmp x26, x10
        if (ArmCondition.HS) goto B79;
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x8 == 0) goto B78;
        if (x8 == 0) goto B78;
        // cmp x10, x9
        if (ArmCondition.HS) goto B79;
        // cmp x21, x9
        if (ArmCondition.HS) goto B79;
        Rendering.Mysekai.MysekaiBlitter.Blit(/* … */);
        // cmp x26, x23
        if (ArmCondition.NE) goto B32;

    B49:
        if (ArmCondition.MI) goto B73;
        if (x10 == 0) goto B78;
        if (x8 == 0) goto B78;
        // cmp w9, w11
        if (ArmCondition.HS) goto B79;
        if (x11 == 0) goto B78;
        // cmp x12, x26
        if (ArmCondition.LS) goto B79;
        if (x10 == 0) goto B78;
        // cmp x12, x26
        if (ArmCondition.LS) goto B79;
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        if (x19 == 0) goto B78;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        Rendering.Mysekai.MysekaiBlitter.Blit(/* … */);
        if (w26 == 0) goto B73;

    B62:
        if (x9 == 0) goto B78;
        if (x8 == 0) goto B78;
        // cmp w27, w10
        if (ArmCondition.HS) goto B79;
        if (x10 == 0) goto B78;
        // cmp x11, x12
        if (ArmCondition.HS) goto B79;
        if (x9 == 0) goto B78;
        // cmp x11, x12
        if (ArmCondition.HS) goto B79;
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        if (x19 == 0) goto B78;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        Rendering.Mysekai.MysekaiBlitter.Blit(/* … */);
        // cmp x27, #1
        if (ArmCondition.GT) goto B62;

    B73:
        return;

    B74:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B75:
        UnresolvedCall();
        goto B6;

    B76:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B77:
        UnresolvedCall();
        goto B8;

    B78:
        UnresolvedCall();

    B79:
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
        if (x19 == 0) goto B16;
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B15;
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        // fcmp s0, #0.0
        return Result();

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

}
