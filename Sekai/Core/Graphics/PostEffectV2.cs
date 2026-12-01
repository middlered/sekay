// Sekai.Core.Graphics.PostEffectV2
namespace Sekai.Core.Graphics;

class PostEffectV2
{
    static PostEffectV2()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if ((w22 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        return Result();
    }

    public PostEffectV2()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<Rendering.SekaiVolume>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ApplySekaiDoF()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        TailCall(UnityEngine.Shader.SetGlobalVector);

    B26:
        UnresolvedCall();
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B225;
        if (w8 == 0) goto B11;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B3:
        if (x0 == 0) goto B224;
        _ = UnityEngine.Transform.localPosition;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Core.SekaiCameraAspect.CalculateVerticalFov(/* … */);
        if (x20 == 0) goto B224;
        UnityEngine.Camera.set_fieldOfView(/* … */);
        if (x0 == 0) goto B224;
        _ = UnityEngine.Transform.localScale;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B13;

    B9:
        _ = UnityEngine.Time.frameCount;
        // tst w0, #1
        goto B14;

    B225:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B12:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;

    B13:

    B14:
        if (x20 == 0) goto B224;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (w8 != 0) goto B228;
        UnresolvedCall();

    B228:
        UnityEngine.Shader.SetGlobalVector(/* … */);
        UnityEngine.Shader.SetGlobalInt(/* … */);
        UnityEngine.Shader.SetGlobalInt(/* … */);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x9 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x9 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x9 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x9 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x9 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (w8 == 0) goto B135;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B136;
        goto B165;

    B135:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B165;

    B136:
        if (x8 == 0) goto B224;
        if (x9 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x9 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x9 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x9 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x9 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x9 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x9 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);

    B165:
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (w0 == 0) goto B202;
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        // fcmp s0, s1
        if (ArmCondition.GT) goto B201;
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        // fcmp s0, s1
        if (ArmCondition.GT) goto B201;
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        // fcmp s0, s1
        if (ArmCondition.LE) goto B202;

    B201:
        Core.Graphics.PostEffectV2.ApplySekaiDoF(/* … */);

    B202:
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        CallIndirect(x9);
        if (x8 == 0) goto B224;
        if (x8 == 0) goto B224;
        if (x0 == 0) goto B224;
        TailJumpIndirect(x2);

    B224:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Rendering.SekaiVolume.Dispose);

    B2:
        return;
    }

    public void Reset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        Core.Graphics.PostEffectV2.ResetMainCameraUvScroll(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;
        goto B15;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x20 == 0) goto B20;
        UnityEngine.Transform.set_localPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x20 == 0) goto B20;
        UnityEngine.Transform.set_localScale(/* … */);

    B15:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (w0 == 0) goto B19;
        TailCall(Sekai.Core.Graphics.PostEffectV2.ApplySekaiDoF);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void ResetMainCameraUvScroll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w9 == 0) goto B6;
        goto B7;

    B6:
        UnresolvedCall();

    B7:
        UnityEngine.Shader.SetGlobalVector(/* … */);
        UnityEngine.Shader.SetGlobalInt(/* … */);
        TailCall(UnityEngine.Shader.SetGlobalInt);
    }

    public void SetAntiAliasing(AntialiasingMode mode)
    {
        return;
    }

    public void SetAperture(float aperture)
    {
        return;
    }

    public void SetBackLutBlend(float backLutBlend)
    {
        return;
    }

    public void SetBackLutPoint(Vector2 backLutPoint)
    {
        return;
    }

    public void SetBackLutTex(Texture3D backLut)
    {
        TailCall(Unresolved);
    }

    public void SetBackNonLutPoint(Vector2 backNonLutPoint)
    {
        return;
    }

    public void SetBloomIntensity(float intensity)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        return;
    }

    public void SetBloomScatter(float scatter)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        return;
    }

    public void SetBloomUseBlend(bool useBlend)
    {
        return;
    }

    public void SetChromaticAberrationOffsetB(Vector2 offset)
    {
        return;
    }

    public void SetChromaticAberrationOffsetG(Vector2 offset)
    {
        return;
    }

    public void SetChromaticAberrationOffsetR(Vector2 offset)
    {
        return;
    }

    public void SetChromaticAberrationParamType(int type)
    {
        return;
    }

    public void SetChromaticAberrationSceleRgb(Vector3 scale)
    {
        return;
    }

    public void SetDirectionalBlurDirection(float direction)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        return;
    }

    public void SetDirectionalBlurParamType(int type)
    {
        return;
    }

    public void SetDirectionalBlurStrength(float strength)
    {
        return;
    }

    public void SetDisableForeBokeh(bool disableForeBokeh)
    {
        return;
    }

    public void SetDistortionIntensity(float value)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetDistortionNoiseTextureScale(Vector2 scale)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetDistortionNoiseUVScrollSpeed(Vector2 speed)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetDistortionOffset(float value)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetDistortionScale(float value)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetDistortionTexture(Texture texture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.Shader.SetGlobalTexture);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;
    }

    public void SetDistortionTime(float time)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetDistortionUseNoiseTexture(bool value)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetEnableSekaiDof(bool enable)
    {
        return;
    }

    public void SetFadeOut(float value)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        return;
    }

    public void SetFadeOutBeforeProp(float value)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        return;
    }

    public void SetFadeOutBeforePropLerp(float value)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        return;
    }

    public void SetFadeOutLerp(float value)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        return;
    }

    public void SetFocalLength(float focalLength)
    {
        return;
    }

    public void SetFocalRegion(float focalRegion)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        return;
    }

    public void SetFrontLutBlend(float frontLutBlend)
    {
        return;
    }

    public void SetFrontLutPoint(Vector2 frontLutPoint)
    {
        return;
    }

    public void SetFrontLutTex(Texture3D frontLut)
    {
        TailCall(Unresolved);
    }

    public void SetFrontNonLutPoint(Vector2 frontNonLutPoint)
    {
        return;
    }

    public void SetIncidentLight(int order, int incidentLightType, Color color, Vector2 position, float length)
    {
        return;
    }

    public void SetLightOverlayBrightColor(Color brightColor)
    {
        return;
    }

    public void SetLightOverlayBrightPosition(Vector2 brightPosition)
    {
        return;
    }

    public void SetLightOverlayDarkColor(Color darkColor)
    {
        return;
    }

    public void SetLightOverlayDarkPosition(Vector2 darkPosition)
    {
        return;
    }

    public void SetMainCameraUvScrollApplyToScreenPos(bool enable)
    {
        return;
    }

    public void SetMainCameraUvScrollOffset(Vector2 offset)
    {
        return;
    }

    public void SetMainCameraUvScrollWrapMode(MainCameraUvScrollWrapMode wrapMode)
    {
        return;
    }

    public void SetRadialBlurCenterPosition(Vector2 centerPosition)
    {
        return;
    }

    public void SetRadialBlurStrength(float strength)
    {
        return;
    }

    public void SetSat(float sat)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        return;
    }

    public void SetSatAlpha(float satAlpha)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        return;
    }

    public void SetSaturationModuleSaturation(float saturation)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        return;
    }

    public void SetSolarization(float solarization)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        return;
    }

    public void SetTransitionRange(float transitionRange)
    {
        // fcmp s0, s1
        // fcmp s0, s2
        return;
    }

    public void SetVignetteCenterX(float value)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetVignetteCenterY(float value)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetVignetteColor(Color value)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetVignetteIntensity(float value)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetVignetteRoundness(float value)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetVignetteSmoothness(float value)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void Setup(PostEffectInfo postEffectInfo, RenderingQuality quality = (RenderingQuality)1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B7;
        Rendering.SekaiVolume.SetupVolume(/* … */);
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailJumpIndirect(x3);

    B7:
        UnresolvedCall();
    }

    public int get_CullingMask()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Camera.get_cullingMask);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public RenderingQuality get_Quality()
    {
        return Result();
    }

    public Camera get_currentCamera()
    {
        return Result();
    }

    public void set_Quality(RenderingQuality value)
    {
        return;
    }

    private void set_currentCamera(Camera value)
    {
        TailCall(Unresolved);
    }

}
