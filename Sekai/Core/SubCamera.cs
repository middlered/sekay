// Sekai.Core.SubCamera
namespace Sekai.Core;

class SubCamera
{
    public SubCamera()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.SubCamera.StateCache>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.SubCamera.StateCache>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ApplyCulling(int cullingMask)
    {
        _ = Core.SubCamera.CurrentCamera;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Camera.set_cullingMask);

    B2:
        UnresolvedCall();
    }

    private void DisableFrustumCulling(Camera targetCamera)
    {
        _ = UnityEngine.Matrix4x4.zero;
        if (x19 == 0) goto B2;
        UnityEngine.Camera.set_cullingMatrix(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B41;

    B40:
        if (x0 != 0) goto B42;
        goto B39;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B40;

    B41:
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B39;

    B42:
        Core.SubCamera.StateCache.HasSameValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        _ = Core.SubCamera.CurrentCamera;
        UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(/* … */);
        if (w21 == 0) goto B13;
        if (x0 == 0) goto B39;
        goto B14;

    B13:
        if (x0 == 0) goto B39;

    B14:

    B15:
        _ = Core.SubCamera.CurrentCamera;
        if (w8 == 0) goto B18;
        if (x0 == 0) goto B39;
        goto B20;

    B18:
        if (x0 == 0) goto B39;

    B20:
        UnityEngine.Camera.set_backgroundColor(/* … */);
        _ = Core.SubCamera.CurrentCamera;
        Core.SubCamera.UpdateProjectionMatrix(/* … */);
        if (w8 == 0) goto B22;
        Core.SubCamera.SetObjectPosition(/* … */);

    B22:
        Core.SubCamera.UpdateFrustumCulling(/* … */);
        if (w8 == 0) goto B28;
        _ = Core.SubCamera.CurrentCamera;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x20 == 0) goto B39;
        UnityEngine.Transform.LookAt(/* … */);

    B28:
        if (w8 == 0) goto B32;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Transform.localPosition;
        _ = Core.SubCamera.CurrentCamera;
        if (x0 == 0) goto B39;
        UnityEngine.Camera.set_fieldOfView(/* … */);

    B32:
        _ = Core.SubCamera.CurrentCamera;
        // cmp w8, #1
        if (ArmCondition.NE) goto B34;
        goto B35;

    B34:
        _ = UnityEngine.Time.frameCount;
        // cmp w8, #1

    B35:
        if (x20 == 0) goto B39;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B39;
        TailCall(Sekai.Core.SubCamera.StateCache.Copy);

    B39:
        UnresolvedCall();
    }

    private void RecalculateFrustumCulling(Camera targetCamera, bool enableCulling)
    {
        if (w2 == 0) goto B3;
        if (x19 == 0) goto B5;
        TailCall(UnityEngine.Camera.ResetCullingMatrix);

    B3:
        _ = UnityEngine.Matrix4x4.zero;
        if (x19 == 0) goto B5;
        UnityEngine.Camera.set_cullingMatrix(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void SetObjectPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Live.Model.MusicVideoModel.IsExistInstance;
        if (w0 == 0) goto B39;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B43;
        if (x20 == 0) goto B39;
        _ = Live.Model.MusicVideoCharacterModel.CharacterCount;
        if (x8 == 0) goto B43;
        if (ArmCondition.LT) goto B40;
        goto B11;

    B10:
        // cmp x26, x21
        if (ArmCondition.EQ) goto B40;

    B11:
        Live.Model.MusicVideoCharacterModel.GetCharacterModelByIndex(/* … */);
        if (x8 == 0) goto B43;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Transform.right;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Transform.forward;
        if (x23 == 0) goto B43;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B43;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B43;
        if (x9 == 0) goto B43;
        // cmp x21, x10
        if (ArmCondition.HS) goto B44;
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;
        goto B34;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B34;

    B26:
        if (w8 == 0) goto B34;
        if (x0 == 0) goto B43;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B43;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Transform.position;
        if (x9 == 0) goto B43;
        // cmp x21, x8
        if (ArmCondition.HS) goto B44;
        goto B10;

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x23 == 0) goto B43;
        // cmp x21, x8
        if (ArmCondition.HS) goto B44;
        goto B10;

    B39:
        return;

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnityEngine.Shader.SetGlobalVectorArray(/* … */);
        TailCall(UnityEngine.Shader.SetGlobalVectorArray);

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
    }

    public void Setup(int defaultRendererIndex)
    {
        if (x8 == 0) goto B10;
        _ = Core.SubCamera.CurrentCamera;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Camera.backgroundColor;
        if (x8 == 0) goto B10;
        _ = Core.SubCamera.CurrentCamera;
        UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(/* … */);
        if (w20 == 0) goto B8;
        if (x0 == 0) goto B10;
        _ = Core.SubCamera.CurrentCamera;
        if (x0 == 0) goto B10;
        UnityEngine.Camera.set_backgroundColor(/* … */);
        _ = Core.SubCamera.CurrentCamera;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Camera.orthographic;
        return;

    B8:
        if (x0 == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
    }

    private void UpdateCameraColor(Camera targetCamera, bool isRenderManyCharacter)
    {
        if (w2 == 0) goto B3;
        if (x1 == 0) goto B5;
        TailCall(UnityEngine.Camera.set_backgroundColor);

    B3:
        if (x1 == 0) goto B5;
        TailCall(UnityEngine.Camera.set_backgroundColor);

    B5:
        UnresolvedCall();
    }

    private static void UpdateCameraRenderer(Camera camera, bool isRenderManyCharacter, int defaultRendererIndex)
    {
        UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(/* … */);
        if (w20 == 0) goto B3;
        if (x0 == 0) goto B5;
        return;

    B3:
        if (x0 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    private void UpdateFrustumCulling(ref bool needCalculate)
    {
        if (w8 == 0) goto B7;
        _ = Core.SubCamera.CurrentCamera;
        if (w21 == 0) goto B4;
        _ = UnityEngine.Matrix4x4.zero;
        if (x20 == 0) goto B8;
        UnityEngine.Camera.set_cullingMatrix(/* … */);
        goto B6;

    B4:
        if (x20 == 0) goto B8;
        UnityEngine.Camera.ResetCullingMatrix(/* … */);

    B6:

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void UpdateProjectionMatrix(Camera targetCamera, bool renderManyCharacter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w21 & (1UL << 0)) == 0) goto B13;
        _ = Live.Model.MusicVideoModel.IsExistInstance;
        if (w0 == 0) goto B12;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B15;
        _ = Live.Model.MusicVideoCharacterModel.CharacterCount;
        if (w0 == 0) goto B18;
        if (x8 == 0) goto B22;
        UnityEngine.Matrix4x4.Ortho(/* … */);
        if (x19 == 0) goto B22;
        UnityEngine.Camera.set_projectionMatrix(/* … */);
        UnityEngine.Camera.set_orthographic(/* … */);

    B12:
        return;

    B13:
        if (x19 == 0) goto B22;
        UnityEngine.Camera.set_orthographic(/* … */);
        TailCall(UnityEngine.Camera.ResetProjectionMatrix);

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        goto B21;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:

    B21:
        TailCall(UnityEngine.Debug.LogError);

    B22:
        UnresolvedCall();
    }

    public Camera get_CurrentCamera()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public bool get_IsRenderManyCharacter()
    {
        return Result();
    }

    public RenderingQuality get_Quality()
    {
        return Result();
    }

    public void set_Quality(RenderingQuality value)
    {
        return;
    }

}
