// Sekai.UIParts3DViewerBase
namespace Sekai;

class UIParts3DViewerBase
{
    protected UIParts3DViewerBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        return;
    }

    private float CalculatePinchCenterY()
    {
        if (x8 == 0) goto B3;
        _ = UnityEngine.Screen.height;
        if (x8 == 0) goto B3;
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s3, s1
        // fcmp s3, #0.0
        // fcmp s2, s1
        // fcmp s2, #0.0
        return Result();

    B3:
        UnresolvedCall();
    }

    public virtual IEnumerator Destroy()
    {
        // Generated implementations: 6, 608 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void HideModelTexture()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void Initialize(Model3DViewerType viewerType, bool isResizeScreenContentSize = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        if (x22 == 0) goto B29;
        Live.ModelRenderStudioConfig.GetCameraSettings(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        if (w0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B29;
        UnresolvedCall();
        if (w20 == 0) goto B23;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        // fcmp s0, s1
        // fcmp s0, s2
        if (x0 == 0) goto B29;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B29;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.localScale;
        if (x20 == 0) goto B29;
        UnityEngine.Transform.set_localScale(/* … */);

    B23:
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        return;

    B29:
        UnresolvedCall();
    }

    private void OnDownloadFailed(AssetManager.BundleElement element)
    {
        // Generated implementations: 1, 40 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (w8 == 0) goto B10;
        _ = UnityEngine.Application.internetReachability;
        if (w0 == 0) goto B11;

    B9:
        TailJumpIndirect(x3);

    B10:
        UnresolvedCall();
        _ = UnityEngine.Application.internetReachability;
        if (w0 != 0) goto B9;

    B11:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B15;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    public void OnDrag(PointerGestureData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B6:
        if (x20 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.GT) goto B16;
        if (x8 == 0) goto B17;
        if (w9 == 0) goto B18;
        // cmp w9, #1
        if (ArmCondition.NE) goto B20;
        if (x0 == 0) goto B17;
        ModelRenderStudioBase.Rotate(/* … */);

    B20:
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if (x0 == 0) goto B17;
        TailCall(Sekai.ModelRenderStudioBase.MoveVertical);

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    private void OnFinishDownload(AssetManager.BundleElement element)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        // cmp w8, #8
        if (ArmCondition.NE) goto B7;
        if (x9 == 0) goto B14;
        // cmp w8, w9
        if (ArmCondition.LT) goto B9;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        goto B9;

    B7:
        if (x0 == 0) goto B14;
        UnityEngine.CanvasGroup.set_alpha(/* … */);

    B9:
        if (x9 == 0) goto B14;
        // cmp w8, w9
        if (ArmCondition.LT) goto B12;
        // cmp w8, w9
        if (ArmCondition.NE) goto B13;

    B12:
        return;

    B13:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B14:
        UnresolvedCall();
    }

    public void OnPinchScale(PointerGestureData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B10;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B7:
        if (x19 == 0) goto B11;
        // fcmp s1, s2
        if (ArmCondition.LS) goto B10;
        TailCall(Sekai.UIParts3DViewerBase.UpdatePinch);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnPinchScaleEnd()
    {
        return;
    }

    public void OnPointerClick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B9;
        TailCall(Sekai.ModelRenderStudioBase.Tap);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void OnPointerDown(PointerEventData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B15;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B3:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        // cmp x9, x8
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (x19 == 0) goto B19;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B16:
        return;

    B21:
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B19:
        UnresolvedCall();
    }

    public void OnPointerUp(PointerEventData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B15;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B3:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B19;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        // cmp x9, x8
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (x20 == 0) goto B19;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.RectTransform.sizeDelta;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B16:
        return;

    B21:
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B19:
        UnresolvedCall();
    }

    public void RotateX(float x)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ModelRenderStudioBase.Rotate);

    B5:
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
        if (x0 == 0) goto B8;
        TailCall(Sekai.ModelRenderStudioBase.SetCameraCullingMask);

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

    public void SetupExtentionColliderParent(RectTransform parent)
    {
        TailCall(Unresolved);
    }

    public void ShowModelTexture()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    protected void StartDownload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        AssetManager.DownloadAssetBundle(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdatePinch(float zoomValue, PointerGestureData data)
    {
        if (x0 == 0) goto B22;
        _ = EventSystemGestureListener.TouchCount;
        // fcmp s8, #0.0
        // ccmp w0, w8, #4, mi
        if (ArmCondition.EQ) goto B9;
        if (x8 == 0) goto B22;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B9;
        if (x20 == 0) goto B22;
        if (x8 == 0) goto B22;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B23;
        if (w9 == 0) goto B23;
        goto B24;

    B9:
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B24;
        if (x8 == 0) goto B22;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B24;

    B24:
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;

    B15:
        if (x0 == 0) goto B22;
        goto B20;

    B17:
        if (x8 == 0) goto B22;
        _ = UnityEngine.Screen.height;
        if (x0 == 0) goto B22;
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s3, s1
        // fcmp s3, #0.0
        // fcmp s2, s1
        // fcmp s2, #0.0

    B20:
        ModelRenderStudioBase.Zoom(/* … */);
        if (x0 == 0) goto B22;
        _ = EventSystemGestureListener.TouchCount;
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    private void UpdatePinchCenter(PointerGestureData data)
    {
        if (x1 == 0) goto B5;
        if (x8 == 0) goto B5;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B6;
        if (w9 == 0) goto B6;
        return;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    protected ModelRenderStudioConfig.CameraSettingData get_CameraSettingData()
    {
        return Result();
    }

    public EventSystemGestureHandler get_ColliderHandler()
    {
        return Result();
    }

    protected ModelRenderStudioConfig get_Config()
    {
        return Result();
    }

    public UIParts3DViewerBase.Status get_CurrentStatus()
    {
        return Result();
    }

    public bool get_EnableDragRotate()
    {
        return Result();
    }

    public bool get_EnablePinch()
    {
        return Result();
    }

    public bool get_EnableTap()
    {
        return Result();
    }

    public bool get_IsError()
    {
        // cmp w8, #7
        return Result();
    }

    public bool get_IsShow()
    {
        // cmp w8, #6
        return Result();
    }

    public Color get_ShadowColor()
    {
        return Result();
    }

    public bool get_VisibleShadow()
    {
        return Result();
    }

    private void set_CameraSettingData(ModelRenderStudioConfig.CameraSettingData value)
    {
        TailCall(Unresolved);
    }

    public void set_ColliderHandler(EventSystemGestureHandler value)
    {
        TailCall(Unresolved);
    }

    private void set_Config(ModelRenderStudioConfig value)
    {
        TailCall(Unresolved);
    }

    public void set_EnableDragRotate(bool value)
    {
        return;
    }

    public void set_EnablePinch(bool value)
    {
        return;
    }

    public void set_EnableTap(bool value)
    {
        return;
    }

    public void set_ShadowColor(Color value)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public void set_VisibleShadow(bool value)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

}
