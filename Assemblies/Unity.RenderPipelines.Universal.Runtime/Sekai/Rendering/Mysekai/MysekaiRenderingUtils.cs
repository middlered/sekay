// Sekai.Rendering.Mysekai.MysekaiRenderingUtils
namespace Sekai.Rendering.Mysekai;

class MysekaiRenderingUtils
{
    public static bool RTHandleNeedsReAlloc(RTHandle handle, in RenderTextureDescriptor descriptor, FilterMode filterMode, TextureWrapMode wrapMode, bool isShadowMap, int anisoLevel, float mipMapBias, string name, bool scaled)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B45;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B45;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B45;

    B7:
        // cmp w8, #0
        if ((w8 & (1UL << 0)) != 0) goto B45;
        if ((w26 & (1UL << 0)) == 0) goto B41;

    B9:
        if (x0 == 0) goto B47;
        _ = UnityEngine.RenderTexture.descriptor;
        _ = UnityEngine.RenderTextureDescriptor.depthBufferBits;
        _ = UnityEngine.RenderTextureDescriptor.depthBufferBits;
        // cmp w26, w0
        if (ArmCondition.NE) goto B45;
        if (x0 == 0) goto B47;
        _ = UnityEngine.RenderTexture.descriptor;
        _ = UnityEngine.RenderTextureDescriptor.depthBufferBits;
        if (w0 != 0) goto B16;
        if ((w25 & (1UL << 0)) != 0) goto B16;
        if (x0 == 0) goto B47;
        _ = UnityEngine.RenderTexture.descriptor;
        _ = UnityEngine.RenderTextureDescriptor.graphicsFormat;
        _ = UnityEngine.RenderTextureDescriptor.graphicsFormat;
        // cmp w25, w0
        if (ArmCondition.NE) goto B45;

    B16:
        if (x0 == 0) goto B47;
        _ = UnityEngine.RenderTexture.descriptor;
        // cmp w8, w9
        if (ArmCondition.NE) goto B45;
        if (x0 == 0) goto B47;
        _ = UnityEngine.RenderTexture.descriptor;
        _ = UnityEngine.RenderTextureDescriptor.enableRandomWrite;
        _ = UnityEngine.RenderTextureDescriptor.enableRandomWrite;
        // cmp w25, w0
        if (ArmCondition.NE) goto B45;
        if (x0 == 0) goto B47;
        _ = UnityEngine.RenderTexture.descriptor;
        _ = UnityEngine.RenderTextureDescriptor.useMipMap;
        _ = UnityEngine.RenderTextureDescriptor.useMipMap;
        // cmp w25, w0
        if (ArmCondition.NE) goto B45;
        if (x0 == 0) goto B47;
        _ = UnityEngine.RenderTexture.descriptor;
        _ = UnityEngine.RenderTextureDescriptor.autoGenerateMips;
        _ = UnityEngine.RenderTextureDescriptor.autoGenerateMips;
        // cmp w25, w0
        if (ArmCondition.NE) goto B45;
        if (x0 == 0) goto B47;
        _ = UnityEngine.RenderTexture.descriptor;
        // cmp w8, w9
        if (ArmCondition.NE) goto B45;
        if (x0 == 0) goto B47;
        _ = UnityEngine.RenderTexture.descriptor;
        _ = UnityEngine.RenderTextureDescriptor.bindMS;
        _ = UnityEngine.RenderTextureDescriptor.bindMS;
        // cmp w25, w0
        if (ArmCondition.NE) goto B45;
        if (x0 == 0) goto B47;
        _ = UnityEngine.RenderTexture.descriptor;
        _ = UnityEngine.RenderTextureDescriptor.useDynamicScale;
        _ = UnityEngine.RenderTextureDescriptor.useDynamicScale;
        // cmp w25, w0
        if (ArmCondition.NE) goto B45;
        if (x0 == 0) goto B47;
        _ = UnityEngine.RenderTexture.descriptor;
        // cmp w8, w9
        if (ArmCondition.NE) goto B45;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Texture.filterMode;
        // cmp w0, w23
        if (ArmCondition.NE) goto B45;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Texture.wrapMode;
        // cmp w0, w22
        if (ArmCondition.NE) goto B45;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Texture.anisoLevel;
        // cmp w0, w21
        if (ArmCondition.NE) goto B45;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Texture.mipMapBias;
        // fcmp s0, s8
        if (ArmCondition.NE) goto B45;
        System.String.op_Inequality(/* … */);
        goto B46;

    B41:
        if (x0 == 0) goto B47;
        CallIndirect(x9);
        // cmp w0, w8
        if (ArmCondition.NE) goto B45;
        if (x0 == 0) goto B47;
        CallIndirect(x9);
        // cmp w0, w8
        if (ArmCondition.EQ) goto B9;

    B45:

    B46:
        return Result();

    B47:
        UnresolvedCall();
    }

    public static void ReAllocateIfNeeded(ref RTHandle handle, RenderTextureDescriptor desc, FilterMode bilinear, TextureWrapMode clamp, string name)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Rendering.Mysekai.MysekaiRenderingUtils.RTHandleNeedsReAlloc(/* … */);
        if (w0 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        TailCall(Unresolved);

    B6:
        return;
    }

}
