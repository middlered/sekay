// Sekai.ModelRenderStudioBase
namespace Sekai;

class ModelRenderStudioBase
{
    static ModelRenderStudioBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

    protected ModelRenderStudioBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CalculateCameraMovePosition(float moveValue)
    {
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.localPosition;
        if (x8 == 0) goto B8;
        // fcmp s2, s0
        // fcmp s2, #0.0
        // fcmp s1, s3
        // fcmp s1, s4
        // fcmp s3, s4
        if (ArmCondition.EQ) goto B5;
        // fcmp s1, s0
        // fcmp s1, #0.0

    B5:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Transform.set_localPosition);

    B8:
        UnresolvedCall();
    }

    private void CalculateCameraZoom(float moveValue, float zoomValue)
    {
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Transform.localPosition;
        if (x8 == 0) goto B6;
        // fcmp s0, s1
        // fcmp s0, #0.0
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // fcmp s11, #0.0
        // fcmp s8, s3
        // fcmp s8, #0.0
        TailCall(UnityEngine.Transform.set_localPosition);

    B6:
        UnresolvedCall();
    }

    public virtual IEnumerator Destroy()
    {
        // Generated implementations: 6, 472 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<ModelRenderStudioBase.<Destroy>d__36>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public void Initialize(ModelRenderStudioConfig.CameraSettingData data)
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
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTextureDescriptor>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B29;
        UnityEngine.Camera.set_targetTexture(/* … */);
        if (x21 == 0) goto B11;
        // cmp x8, x9
        if (ArmCondition.EQ) goto B9;
        // cmp x8, x9
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B29;
        UnityEngine.Camera.set_orthographic(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.Camera.set_fieldOfView(/* … */);
        goto B11;

    B9:
        if (x0 == 0) goto B29;
        UnityEngine.Camera.set_orthographic(/* … */);

    B11:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Core.GraphicsUtility.CreateGlobalSettings(/* … */);
        if (x0 == 0) goto B29;
        Core.GraphicsUtility.CreateDirectionalLight(/* … */);
        Core.GraphicsUtility.CreateCharacterAmbientLight(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        Core.GraphicsUtility.CreateCharacterRimLight(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x22 == 0) goto B29;
        Core.SekaiCharacterRimLight.Setup(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        UnityEngine.Transform.set_localEulerAngles(/* … */);
        if (x21 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        UnityEngine.Transform.set_localEulerAngles(/* … */);
        if (x24 == 0) goto B29;
        Core.GraphicsUtility.CreateGlobalSpotLight(/* … */);
        UnresolvedCall();
        CallConstructor<Scripts.Live.Common.CharacterLightData>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.localPosition;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        UnityEngine.Transform.set_localPosition(/* … */);
        ModelRenderStudioBase.Zoom(/* … */);
        return;

    B29:
        UnresolvedCall();
    }

    public void MoveVertical(float y)
    {
        // fcmp s1, s2
        if (ArmCondition.GE) goto B2;
        TailCall(Sekai.ModelRenderStudioBase.CalculateCameraMovePosition);

    B2:
        return;
    }

    public void Rotate(float x, float y)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B3:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x19 == 0) goto B11;
        TailCall(UnityEngine.Transform.Rotate);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void SetCameraCullingMask(LayerMask mask)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        UnityEngine.LayerMask.op_Implicit(/* … */);
        if (x20 == 0) goto B8;
        TailCall(UnityEngine.Camera.set_cullingMask);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetTextureSize(int width, int height)
    {
        return;
    }

    private void SetupZoom()
    {
        TailCall(Sekai.ModelRenderStudioBase.Zoom);
    }

    public void Tap()
    {
        return;
    }

    protected virtual IEnumerator UnloadModel()
    {
        // Generated implementations: 6, 408 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<ModelRenderStudioBase.<UnloadModel>d__29>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public void Zoom(float zoomValue, float moveValue, bool isSetUp = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        // fcmp s0, s2
        // fcmp s0, #0.0
        // fcmp s1, #0.0
        // ccmp w20, #0, #0, mi
        if (ArmCondition.EQ) goto B7;
        ModelRenderStudioBase.CalculateCameraZoom(/* … */);
        if (x20 == 0) goto B7;
        // cmp x8, x9
        if (ArmCondition.EQ) goto B8;
        // cmp x8, x9
        if (ArmCondition.EQ) goto B10;

    B7:
        return;

    B8:
        if (x0 == 0) goto B16;
        // fcmp s2, s3
        // fcmp s2, #0.0
        // fcmp s3, #0.0
        TailCall(UnityEngine.Camera.set_orthographicSize);

    B10:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.localPosition;
        if (x8 == 0) goto B16;
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s1, #0.0
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.Transform.set_localPosition);

    B16:
        UnresolvedCall();
    }

    protected CharacterLightData get_CharacterLightData()
    {
        return Result();
    }

    public RenderTexture get_RenderTexture()
    {
        return Result();
    }

    public float get_ZoomDurationRatio()
    {
        return Result();
    }

    public float get_ZoomMoveValue()
    {
        return Result();
    }

    private void set_CharacterLightData(CharacterLightData value)
    {
        TailCall(Unresolved);
    }

    private void set_RenderTexture(RenderTexture value)
    {
        TailCall(Unresolved);
    }

    private void set_ZoomDurationRatio(float value)
    {
        return;
    }

}
