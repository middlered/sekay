// Sekai.Core.Rendering.RenderConfig
namespace Sekai.Core.Rendering;

class RenderConfig
{
    static RenderConfig()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.RenderPipelineManager.add_beginCameraRendering(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnityEngine.Rendering.RenderPipelineManager.add_endCameraRendering(/* … */);
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        UnityEngine.Canvas.GetDefaultCanvasMaterial(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.Material.set_shader(/* … */);
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Font.material;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Material.set_shader);

    B8:
        UnresolvedCall();
    }

    public static void ApplyMysekaiRP(LogFilterType type = (LogFilterType)32768)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        if (w8 == 0) goto B12;
        _ = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset;
        if (x0 == 0) goto B18;

    B8:
        UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset.DestroySekaiRenderers(/* … */);

    B18:
        Core.Rendering.Loader.MysekaiRenderPipelineAssetLoader.Load(/* … */);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;

    B11:
        return;

    B12:
        UnresolvedCall();
        _ = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset;
        if (x0 != 0) goto B8;
        goto B18;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.QualitySettings.set_renderPipeline(/* … */);
        TailCall(Sekai.Core.Rendering.RenderConfig.SetDefaultCanvasShader);
    }

    public static void ApplySekaiRP(LogFilterType type)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        if (w8 == 0) goto B17;
        _ = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset;
        if (x0 == 0) goto B9;

    B8:
        UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset.DestroySekaiRenderers(/* … */);

    B9:
        UnityEngine.Resources.Load(/* … */);
        if (x0 == 0) goto B11;
        // cmp w11, w10
        if (ArmCondition.HS) goto B19;

    B11:
        if (w8 == 0) goto B20;

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B13:
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B16:
        UnresolvedCall();
        goto B29;

    B17:
        UnresolvedCall();
        _ = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset;
        if (x0 != 0) goto B8;
        goto B9;

    B19:
        // cmp x9, x8
        if (w8 != 0) goto B12;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B13;

    B21:
        if (x19 == 0) goto B24;
        // cmp w11, w10
        if (ArmCondition.LO) goto B24;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B34;

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnityEngine.QualitySettings.set_renderPipeline(/* … */);
        TailCall(Sekai.Core.Rendering.RenderConfig.SetDefaultCanvasShader);

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B28:
        if (w8 == 0) goto B16;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        TailCall(CP.LogUtility.LogError);

    B34:
        return;
    }

    public static void ApplyURP(LogFilterType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.QualitySettings.renderPipeline;
        if (x0 == 0) goto B4;
        // cmp w11, w10
        if (ArmCondition.HS) goto B9;

    B4:
        if (w8 == 0) goto B10;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B6:
        if (x19 == 0) goto B13;
        UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset.DestroySekaiRenderers(/* … */);
        if (w8 != 0) goto B12;

    B8:
        UnresolvedCall();
        goto B12;

    B9:
        // cmp x9, x8
        if (w8 != 0) goto B5;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B11:
        if (w8 == 0) goto B8;

    B12:
        UnityEngine.QualitySettings.set_renderPipeline(/* … */);
        Core.Rendering.RenderConfig.SetDefaultCanvasShader(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private static void BeginCameraRenderingInRP(ScriptableRenderContext context, Camera camera)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if (w10 == 0) goto B9;

    B3:
        if (w9 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x19 == 0) goto B11;

    B6:
        TailCall(UnityEngine.Material.set_shader);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w10 != 0) goto B3;

    B9:
        if (w9 == 0) goto B12;
        if (x19 != 0) goto B6;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if (x19 != 0) goto B6;
        goto B11;
    }

    public static void DestroySekaiRenderers(bool requireDisposeUIBlurTexHandle)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset;
        if (x0 == 0) goto B6;

    B3:
        TailCall(UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset.DestroySekaiRenderers);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset;
        if (x0 != 0) goto B3;

    B6:
        return;
    }

    private static void EndCameraRenderingInRP(ScriptableRenderContext context, Camera camera)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        TailCall(UnityEngine.Material.set_shader);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private static void SetDefaultCanvasShader(Shader canvasShader)
    {
        // Generated implementations: 1, 28 bytes total.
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

    B2:
        UnityEngine.Canvas.GetDefaultCanvasMaterial(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.Material.set_shader(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.UI.StencilMaterial.ClearAll(/* … */);
        if (w8 == 0) goto B14;
        UnityEngine.Object.FindObjectsOfType<object>(/* … */);
        if (w8 == 0) goto B15;

    B7:
        if (x20 == 0) goto B16;

    B8:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;

    B9:
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B21;

    B14:
        UnresolvedCall();
        UnityEngine.Object.FindObjectsOfType<object>(/* … */);
        if (w8 != 0) goto B7;

    B15:
        UnresolvedCall();
        if (x20 != 0) goto B8;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B9;

    B19:
        UnresolvedCall();

    B20:

    B21:
        CallIndirect(x8);

    B22:
        if (x19 == 0) goto B49;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if (x19 == 0) goto B50;
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);
        if (x0 == 0) goto B51;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B22;

    B39:
        if (x20 == 0) goto B47;

    B40:
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);

    B47:
        if (x19 != 0) goto B53;
        return;

    B49:
        UnresolvedCall();
        goto B52;

    B50:
        UnresolvedCall();
        goto B52;

    B51:
        UnresolvedCall();

    B52:

    B53:
        UnresolvedCall();
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B40;
        goto B47;

    B62:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void SwitchOverrideRenderPipeline(RenderPipelineAsset overrideRenderPipelineAsset)
    {
        TailCall(UnityEngine.QualitySettings.set_renderPipeline);
    }

    public static bool get_UseSekaiRP()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

}
