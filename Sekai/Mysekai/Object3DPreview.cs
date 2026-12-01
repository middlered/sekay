// Sekai.Mysekai.Object3DPreview
namespace Sekai.Mysekai;

class Object3DPreview
{
    public Object3DPreview()
    {
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask<Texture2D> CreateTextureAsync(CancellationToken ct)
    {
        // Async MoveNext: 1568 bytes, 71 blocks, 23 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x3
        // Async call: Sekai.Mysekai.Object3DPreview.RequestFullMipmapTextures x1
        // Async call: Sekai.Mysekai.Object3DPreview.WaitFullMipmapLoadedAsync x1
        // Async call: Sekai.ScreenShotUtility.ConvertToTexture2DFromRenderTexture x1
        // Generated implementations: 2, 1660 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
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

    private List<Texture2D> RequestFullMipmapTextures()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B52;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;

    B6:
        if (x0 == 0) goto B51;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B51;
        // cmp w8, #1
        if (x19 == 0) goto B31;
        if (ArmCondition.LT) goto B52;
        goto B12;

    B11:
        // cmp w9, w8
        if (ArmCondition.GE) goto B52;

    B12:
        if (x0 == 0) goto B51;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B51;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B17;

    B16:
        // cmp x20, x8
        if (ArmCondition.GE) goto B11;

    B17:
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        goto B21;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B21:
        if (x22 == 0) goto B51;
        UnityEngine.Material.GetTexturePropertyNameIDs(/* … */);
        if (x0 == 0) goto B51;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        goto B26;

    B25:
        // cmp x27, x8
        if (ArmCondition.GE) goto B16;

    B26:
        UnityEngine.Material.GetTexture(/* … */);
        if (x0 == 0) goto B25;
        // cmp x9, x8
        if (ArmCondition.NE) goto B25;
        _ = UnityEngine.Texture2D.streamingMipmaps;
        if (w0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        UnityEngine.Texture2D.set_requestedMipmapLevel(/* … */);
        UnresolvedCall();
        goto B25;

    B31:
        if (ArmCondition.LT) goto B52;
        goto B34;

    B33:
        // cmp w20, w8
        if (ArmCondition.GE) goto B52;

    B34:
        if (x0 == 0) goto B51;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B51;
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;
        goto B39;

    B38:
        // cmp x25, x8
        if (ArmCondition.GE) goto B33;

    B39:
        if (w8 == 0) goto B42;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B38;
        goto B43;

    B42:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B38;

    B43:
        if (x22 == 0) goto B51;
        UnityEngine.Material.GetTexturePropertyNameIDs(/* … */);
        if (x0 == 0) goto B51;
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;
        goto B48;

    B47:
        // cmp x27, x8
        if (ArmCondition.GE) goto B38;

    B48:
        UnityEngine.Material.GetTexture(/* … */);
        if (x0 == 0) goto B47;
        // cmp x9, x8
        if (ArmCondition.NE) goto B47;
        _ = UnityEngine.Texture2D.streamingMipmaps;
        if ((w0 & (1UL << 0)) == 0) goto B47;

    B51:
        UnresolvedCall();

    B52:
        return Result();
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

    private static UniTask<bool> WaitFullMipmapLoadedAsync(List<Texture2D> textures, CancellationToken ct)
    {
        // Async MoveNext: 1668 bytes, 93 blocks, 34 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: Cysharp.Threading.Tasks.UniTask.NextFrame x2
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x2
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x2
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: UnityEngine.Texture2D.IsRequestedMipmapLevelLoaded x1
        // Generated implementations: 2, 1760 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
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
