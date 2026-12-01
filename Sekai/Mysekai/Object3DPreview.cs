// Sekai.Mysekai.Object3DPreview
namespace Sekai.Mysekai;

class Object3DPreview
{
    public Object3DPreview()
    {
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask<Texture2D> CreateTextureAsync()
    {
        // Async MoveNext: 716 bytes, 28 blocks, 9 conditional branches.
        // Async call: Sekai.ScreenShotUtility.ConvertToTexture2DFromRenderTexture x1
        // Generated implementations: 2, 808 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public Texture GetTexture()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public void HideLoadingCircle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.UIPartsLoadingCircle.set_Enable);

    B6:
        UnresolvedCall();
    }

    public void HidePreviewImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Mysekai.Object3DPreview.Release);
    }

    private void OnPinchScale(PointerGestureData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B7:
        if (x20 == 0) goto B12;
        // fcmp s1, s2
        if (ArmCondition.LS) goto B11;
        // fcmp s0, s1
        // fcmp s0, s2
        if (x0 == 0) goto B12;
        TailCall(Sekai.Mysekai.Object3DPreviewContent.UpdateCameraZoom);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void Release()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (w9 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B19;
        TailCall(UnityEngine.Object.Destroy);

    B19:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B13:
        UnresolvedCall();
    }

    public void ResetRotation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.Object3DTargetRotator.ResetTarget);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void SetCameraDistance(float distance)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetCameraForCustomFixture(Vector2 v2)
    {
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Transform.set_position);

    B4:
        UnresolvedCall();
    }

    public void SetCameraPositionOffset(Vector3 offset)
    {
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Transform.set_localPosition);

    B4:
        UnresolvedCall();
    }

    public void SetExDisposeCallback(Action onDispose)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void SetIsRotatorActive(bool isActive)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w20 == 0) goto B10;
        if (x0 == 0) goto B12;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x21 == 0) goto B12;
        TailCall(Sekai.Mysekai.Object3DPreviewContent.SetupTargetRotator);

    B10:
        if (x21 == 0) goto B12;
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    public void SetTargetParentRotation(Vector3 v3)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x8 == 0) goto B9;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x19 == 0) goto B9;
        TailCall(UnityEngine.Transform.set_localRotation);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void Setup(GameObject obj, bool isNeedRotator, float scale = 1, float minLength = 0, IDisposable disposeTarget, Nullable<Vector3> settingPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.Object3DPreview.SetupPreProcess(/* … */);
        if (w0 == 0) goto B12;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        Mysekai.MysekaiMaterialUtility.SetupFor3DPreview(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B20;
        _ = UnityEngine.RectTransform.rect;
        if (x25 == 0) goto B20;
        Mysekai.Object3DPreviewContent.Setup(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if (w9 == 0) goto B24;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B19;

    B12:
        return;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B14:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B20;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);

    B19:
        TailCall(Sekai.Mysekai.Object3DPreview.SetupPostProcess);

    B20:
        UnresolvedCall();
    }

    private void SetupPostProcess(GameObject obj, bool isNeedRotator)
    {
        if (x1 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x0 == 0) goto B19;
        UIPartsLoadingCircle.set_Enable(/* … */);

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);

    B16:
        if (w20 == 0) goto B18;
        TailCall(Sekai.Mysekai.Object3DPreview.SetupTargetRotator);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private bool SetupPreProcess(GameObject obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.Object3DPreview.Release(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x0 == 0) goto B30;
        UIPartsLoadingCircle.set_Enable(/* … */);

    B13:
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B17;

    B15:
        return Result();

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Debug.LogWarning(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        if (x0 == 0) goto B30;
        UIPartsLoadingCircle.set_Enable(/* … */);

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        return Result();

    B30:
        UnresolvedCall();
    }

    private void SetupTargetRotator()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B9;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x19 == 0) goto B9;
        TailCall(Sekai.Mysekai.Object3DPreviewContent.SetupTargetRotator);

    B9:
        UnresolvedCall();
    }

    public void ShowLoadingCircle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.UIPartsLoadingCircle.set_Enable);

    B6:
        UnresolvedCall();
    }

    public void ShowPreviewImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    private void UpdatePinch(float zoomValue)
    {
        // fcmp s0, s1
        // fcmp s0, s2
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.Object3DPreviewContent.UpdateCameraZoom);

    B5:
        UnresolvedCall();
    }

    public Vector3 get_CameraForward()
    {
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Transform.get_forward);

    B4:
        UnresolvedCall();
    }

    public Vector3 get_CameraPosition()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.get_position);

    B3:
        UnresolvedCall();
    }

    public float get_PreviewSize()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B3;
        _ = UnityEngine.RectTransform.rect;
        return Result();

    B3:
        UnresolvedCall();
    }

}
