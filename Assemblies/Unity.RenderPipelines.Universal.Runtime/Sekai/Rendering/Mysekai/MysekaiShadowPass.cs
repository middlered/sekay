// Sekai.Rendering.Mysekai.MysekaiShadowPass
namespace Sekai.Rendering.Mysekai;

class MysekaiShadowPass
{
    static MysekaiShadowPass()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ProfilingSampler>(/* … */);
        TailCall(Unresolved);
    }

    public MysekaiShadowPass()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderPass..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderPass..ctor);
    }

    public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
    {
        UnityEngine.Rendering.Universal.ScriptableRenderPass.Configure(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureTarget(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureClear(/* … */);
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

    B2:
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B43;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;

    B6:
        if (x0 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.NE) goto B43;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B46;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B43;
        if (x0 == 0) goto B46;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B43;
        if (w8 == 0) goto B78;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B13:
        if (w8 == 0) goto B79;

    B77:
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B43;

    B78:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B77;

    B79:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        if (x0 == 0) goto B46;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        Rendering.Mysekai.MysekaiShadowPass.GetViewMatrix(/* … */);
        Rendering.Mysekai.MysekaiShadowPass.GetProjectionMatrix(/* … */);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnityEngine.Matrix4x4.op_Multiply(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalMatrix(/* … */);
        if (x8 == 0) goto B47;
        if (x8 == 0) goto B48;
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B50;
        _ = UnityEngine.Transform.position;
        UnityEngine.Rendering.CommandBuffer.SetGlobalVector(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderPass.CreateDrawingSettings(/* … */);
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        _ = UnityEngine.Rendering.RenderQueueRange.all;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<UnityEngine.Rendering.FilteringSettings>(/* … */);
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.Rendering.ScriptableRenderContext.DrawRenderers(/* … */);

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnityEngine.Rendering.CommandBufferPool.Release(/* … */);

    B43:
        // cmp x9, x8
        if (ArmCondition.NE) goto B45;
        return;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        goto B51;

    B48:
        UnresolvedCall();
        goto B51;

    B49:
        UnresolvedCall();
        goto B51;

    B50:
        UnresolvedCall();

    B51:
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        goto B38;

    B71:
        UnresolvedCall();
        goto B74;
        if (w1 == 0) goto B74;
        UnresolvedCall();

    B74:
        UnresolvedCall();
    }

    private static Matrix4x4 GetProjectionMatrix(MysekaiAreaLight light)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (w8 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        _ = UnityEngine.SystemInfo.graphicsUVStartsAtTop;
        _ = UnityEngine.SystemInfo.usesReversedZBuffer;
        // cmp w0, #0
        // cmp w20, #0
        return Result();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B9:
        UnresolvedCall();
    }

    private static Matrix4x4 GetProjectionMatrix(float viewSizeX, float viewSizeY, float near, float far)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.SystemInfo.graphicsUVStartsAtTop;
        _ = UnityEngine.SystemInfo.usesReversedZBuffer;
        // cmp w0, #0
        // cmp w20, #0
        return Result();
    }

    private static Matrix4x4 GetViewMatrix(MysekaiAreaLight light)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        _ = UnityEngine.Transform.right;
        _ = UnityEngine.Transform.up;
        _ = UnityEngine.Transform.forward;
        _ = UnityEngine.Transform.position;
        CallConstructor<UnityEngine.Matrix4x4>(/* … */);
        _ = UnityEngine.Matrix4x4.inverse;
        return Result();

    B3:
        UnresolvedCall();
    }

    public void Setup(RenderPassEvent passEvent, ShaderTagId shaderTagId, MysekaiAreaLight light, RTHandle depthAttachment)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

}
