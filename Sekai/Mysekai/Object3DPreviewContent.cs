// Sekai.Mysekai.Object3DPreviewContent
namespace Sekai.Mysekai;

class Object3DPreviewContent
{
    static Object3DPreviewContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public Object3DPreviewContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AdjustTarget(Vector3Int boundsSize, Vector3 position, Quaternion rotation)
    {
        if (x0 == 0) goto B6;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Transform.set_localRotation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x22 == 0) goto B6;
        // fcmp s2, s3
        // fcmp s2, s3
        // fcmp s2, s3
        TailCall(UnityEngine.Transform.set_localScale);

    B6:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B12;
        CallIndirect(x9);

    B12:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x0 == 0) goto B17;
        UnityEngine.RenderTexture.Release(/* … */);
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B17;
        UnityEngine.Camera.set_targetTexture(/* … */);
        TailCall(Sekai.Extensions.TransformExtensions.DestroyAllChildren);

    B17:
        UnresolvedCall();
    }

    private void ReleaseTarget()
    {
        TailCall(Sekai.Extensions.TransformExtensions.DestroyAllChildren);
    }

    public void RemoveTargetRotator()
    {
        TailCall(Unresolved);
    }

    public void ResetRotation()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.Object3DTargetRotator.ResetTarget);

    B2:
        return;
    }

    public void SetCameraDistance(float distance)
    {
        return;
    }

    public void SetCameraForCustomFixture(Vector2 v2)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.set_position);

    B3:
        UnresolvedCall();
    }

    public void SetCameraPositionOffset(Vector2 offset)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.set_localPosition);

    B3:
        UnresolvedCall();
    }

    public void SetTargetParentRotation(Vector3 v3)
    {
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x19 == 0) goto B2;
        TailCall(UnityEngine.Transform.set_localRotation);

    B2:
        UnresolvedCall();
    }

    public void Setup(Rect rect, GameObject obj, Quaternion rotation, float scale, float minLength, IDisposable disposeTarget, Nullable<Vector3> settingPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnityEngine.LayerMask.NameToLayer(/* … */);
        if (x24 == 0) goto B8;
        UnityEngine.Camera.set_cullingMask(/* … */);
        UnresolvedCall();
        Mysekai.Object3DPreviewContent.SetupPreProcess(/* … */);
        if (w0 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.MysekaiUtility.FitObjectToCameraView(/* … */);
        TailCall(Sekai.Mysekai.Object3DPreviewContent.SetupPostProcess);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void SetupPostProcess()
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B12;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B28;
        goto B2;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B2;

    B28:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B2:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B7;
        // cmp w9, #0x3e9
        if (ArmCondition.GE) goto B8;

    B16:
        _ = UnityEngine.Component.transform;
        if (w9 == 0) goto B20;

    B17:
        if (x0 == 0) goto B12;

    B31:
        UnityEngine.Transform.set_position(/* … */);
        return;

    B7:
        UnresolvedCall();
        // cmp w9, #0x3e9
        if (ArmCondition.LT) goto B16;

    B8:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = UnityEngine.Component.transform;
        if (w9 != 0) goto B17;

    B20:
        UnresolvedCall();
        if (x19 != 0) goto B31;

    B12:
        UnresolvedCall();
    }

    private bool SetupPreProcess(Rect rect, GameObject obj)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B6:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;
        goto B14;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B12:
        UnresolvedCall();
        // fcmp s9, s0
        // fcmp s8, s0
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnityEngine.Camera.set_targetTexture(/* … */);

    B14:
        if (x20 == 0) goto B18;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        _ = UnityEngine.GameObject.gameObject;
        UnityEngine.LayerMask.NameToLayer(/* … */);
        Extensions.GameObjectExtensions.SetLayer(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.SetParent(/* … */);

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    public void SetupTargetRotator(RectTransform targetRectTransform)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void Update()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.Object3DTargetRotator.Update);

    B2:
        return;
    }

    public void UpdateCameraZoom(float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Camera.orthographic;
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.Camera.set_orthographicSize);

    B6:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.LogUtility.LogError);

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B18:
        UnresolvedCall();
    }

    public Vector3 get_CameraForward()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.get_forward);

    B3:
        UnresolvedCall();
    }

    public Action get_OnExDispose()
    {
        return Result();
    }

    public RenderTexture get_RenderTexture()
    {
        return Result();
    }

    public void set_OnExDispose(Action value)
    {
        TailCall(Unresolved);
    }

    private void set_RenderTexture(RenderTexture value)
    {
        TailCall(Unresolved);
    }

}
