// Sekai.VirtualLive.Graphics.VirtualLivePostEffect
namespace Sekai.VirtualLive.Graphics;

class VirtualLivePostEffect
{
    public VirtualLivePostEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Rendering.SekaiVolume>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private ValueTuple<Color, float, Vector2> GetFlareLightFactor(Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B27;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        if (w8 == 0) goto B23;
        if (w8 == 0) goto B24;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B10;
        goto B13;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:

    B13:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.forward;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        UnityEngine.Transform.InverseTransformPoint(/* … */);
        if (w8 == 0) goto B25;
        if (w8 == 0) goto B26;

    B17:
        // fcmp s2, s3
        if (ArmCondition.LE) goto B19;
        goto B22;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:

    B22:
        // fcmp s0, s9
        // fcmp s0, #0.0
        UnresolvedCall();
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B24:
        UnresolvedCall();
        goto B6;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B26:
        UnresolvedCall();
        goto B17;

    B27:
        UnresolvedCall();
    }

    private void OnDisable()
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
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        TailCall(UnityEngine.Screen.SetResolution);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B8:
        return;
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Rendering.RenderPipelineManager.add_beginCameraRendering);
    }

    private void OnRenderCamera(ScriptableRenderContext context, Camera camera)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B27;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B6:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        Rendering.Components.SekaiDof.Disable(/* … */);
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        VirtualLive.Graphics.VirtualLivePostEffect.GetFlareLightFactor(/* … */);
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        CallIndirect(x9);

    B27:
        return;

    B28:
        UnresolvedCall();
    }

    public void Setup(Camera cam, RenderTexture destination)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        VirtualLive.Graphics.VirtualLivePostEffect.SetupTempTextures(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B4;
        TailCall(Sekai.Rendering.SekaiVolume.SetupVolume);

    B4:
        UnresolvedCall();
    }

    public void Setup(Camera camera, VLQuality quality, RenderTexture destination)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        VirtualLive.Graphics.VirtualLivePostEffect.SetupTempTextures(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B4;
        TailCall(Sekai.Rendering.SekaiVolume.SetupVolume);

    B4:
        UnresolvedCall();
    }

    private void SetupRenderTexture(ref RenderTexture renderTexture, int width, int height, int depth = 0)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B9;
        UnityEngine.RenderTexture.Release(/* … */);

    B8:
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    private void SetupTempTextures()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp w8, #0
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Live.LiveConfig.GetRenderTextureSize(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;

    B8:
        if (x0 == 0) goto B12;

    B9:
        TailCall(UnityEngine.Camera.set_targetTexture);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B11:
        UnityEngine.Screen.SetResolution(/* … */);
        if (x0 != 0) goto B9;

    B12:
        UnresolvedCall();
    }

    private void SetupTempTextures(VLQuality quality)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        if (w8 == 0) goto B7;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B8;

    B4:
        if (w20 != 0) goto B10;
        if (w8 == 0) goto B11;
        goto B12;

    B7:
        UnresolvedCall();
        // cmp w20, #2
        if (ArmCondition.NE) goto B4;

    B8:
        if (w8 == 0) goto B11;
        goto B12;

    B10:
        goto B12;

    B11:
        UnresolvedCall();

    B12:
        CP.FramerateUtility.SetFrameRate(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B17;

    B14:
        if (x0 == 0) goto B19;

    B15:
        TailCall(UnityEngine.Camera.set_targetTexture);

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B17:
        if (w8 == 0) goto B20;
        Live.ScreenConfig.DownResolution(/* … */);
        if (x0 != 0) goto B15;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        Live.ScreenConfig.DownResolution(/* … */);
        if (x0 != 0) goto B15;
        goto B19;
    }

}
