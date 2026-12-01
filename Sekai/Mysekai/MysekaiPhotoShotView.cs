// Sekai.Mysekai.MysekaiPhotoShotView
namespace Sekai.Mysekai;

class MysekaiPhotoShotView
{
    static MysekaiPhotoShotView()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public MysekaiPhotoShotView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private static bool CheckNPCPositionBoundingBox(Camera viewCamera, NPCAvatarPresenter npc, float horizontalRange, float verticalRange)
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

    B2:
        if (x20 == 0) goto B47;
        Mysekai.NPCAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B47;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B62;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        if (x20 == 0) goto B46;

    B8:
        if (x0 == 0) goto B47;
        _ = UnityEngine.Renderer.bounds;
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B8;

    B10:
        if (x20 == 0) goto B47;
        if (w8 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B69:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B41;
        if (w8 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B39;
        // cmp w8, #2
        if (ArmCondition.LS) goto B35;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B40;
        // cmp w8, #4
        if (ArmCondition.LS) goto B36;
        // cmp w8, #5
        if (ArmCondition.EQ) goto B38;
        // cmp w8, #6
        if (ArmCondition.LS) goto B37;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B43;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        if (x19 == 0) goto B44;
        goto B32;

    B31:
        // cmp x25, x8
        if (ArmCondition.GE) goto B13;

    B32:
        UnityEngine.Camera.WorldToViewportPoint(/* … */);
        // fcmp s0, s9
        if (ArmCondition.HI) goto B31;
        // fcmp s2, #0.0
        if (ArmCondition.LE) goto B31;

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B63;

    B35:
        UnresolvedCall();
        goto B45;

    B36:
        UnresolvedCall();
        goto B45;

    B37:
        UnresolvedCall();
        goto B45;

    B38:
        UnresolvedCall();
        goto B45;

    B39:
        UnresolvedCall();
        goto B45;

    B40:
        UnresolvedCall();
        goto B45;

    B41:
        UnresolvedCall();
        goto B45;

    B42:
        UnresolvedCall();
        goto B45;

    B43:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:

    B46:
        if (x0 != 0) goto B48;

    B47:
        UnresolvedCall();

    B48:
        _ = UnityEngine.Renderer.bounds;
        UnresolvedCall();
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;

    B60:
        // cmp w1, #1
        if (ArmCondition.NE) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B64;

    B62:

    B63:
        return Result();

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.Destroy(/* … */);
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private List<NPCAvatarPresenter> GetVisibleNPC()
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B32:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        Mysekai.MysekaiPhotoShotView.CheckNPCPositionBoundingBox(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x19 == 0) goto B22;
        UnresolvedCall();
        goto B9;

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Hide()
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B4:
        UnresolvedCall();
    }

    private void OnAdjustDof(float value)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    private void OnCallCharacter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask OnCallCharacterAsync()
    {
        // Async MoveNext: 952 bytes, 57 blocks, 24 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiPhotoShotView.PlayCallCharacterEffectAsync x1
        // Async call: Sekai.Mysekai.MysekaiPhotoShotView.SetNpcPhotoMode x1
        // Generated implementations: 2, 964 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnEmptyPhotoShot()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Mysekai.MysekaiPhotoShotUtility.ShowMysekaiPhotoFilmEmptyDialog);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiPhotoShotUtility.ShowMysekaiPhotoFilmEmptyDialog);
    }

    private void OnPhotoShot()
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
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if (x0 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        CallIndirect(x9);

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiScreenShotCreator>(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.RectTransform.rect;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Canvas.scaleFactor;
        if (x20 == 0) goto B19;
        // fcmp s1, s2
        // fcmp s0, s2
        Mysekai.MysekaiScreenShotCreator.CaptureScreenShot(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.ChangeGameStateEventData>(/* … */);
        if (x22 == 0) goto B19;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x8 == 0) goto B24;
        CallIndirect(x9);

    B24:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnSelectedAvatarMotion(int motionId)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    private void OnShowsSelectPhotoEffectDialog()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void OnSwitchEditMode(bool isEditAvatarMode)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    private void OpenAvatarMotionSelector()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    private UniTask PlayCallCharacterEffectAsync()
    {
        // Async MoveNext: 2244 bytes, 150 blocks, 53 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x4
        // Async call: Coffee.UIExtensions.UIParticle.Play x1
        // Async call: Coffee.UIExtensions.UIParticle.Stop x2
        // Async call: Cysharp.Threading.Tasks.EnumerableAsyncExtensions.Select<__Il2CppFullySharedGenericType> x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x2
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x2
        // Async call: Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Extensions.UIParticleExtensions.PlayAsync x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.Component.get_gameObject x4
        // Async call: UnityEngine.GameObject.SetActive x4
        // Generated implementations: 4, 2612 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void RefreshDofAdjustSlider()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = Rendering.Mysekai.MysekaiCameraCaptureBridge.DofIntensity;
        if (x19 == 0) goto B6;

    B3:
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = Rendering.Mysekai.MysekaiCameraCaptureBridge.DofIntensity;
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void RefreshSwitchEditModeToggle(bool isEditAvatarMode)
    {
        if (x0 == 0) goto B5;
        // cmp w1, #0
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    private void SetNpcPhotoMode()
    {
        // Generated implementations: 1, 288 bytes total.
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
        UnresolvedCall();

    B2:
        Mysekai.MysekaiPhotoShotView.GetVisibleNPC(/* … */);
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        if (x1 != 0) goto B39;
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B39:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B23;
        Mysekai.NPCAvatarPresenter.ForceChangePhotoMode(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.PhotoShotCallCharacterEventData>(/* … */);
        if (x20 == 0) goto B24;
        Mysekai.EventDispatcher.Publish(/* … */);
        Mysekai.NPCAvatarPresenter.SetBlinkEnabled(/* … */);
        goto B12;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
        goto B25;

    B24:
        UnresolvedCall();

    B25:

    B26:
        UnresolvedCall();
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B22;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(AssetBundleLoader assetBundleLoader, bool isEditAvatarMode, Action<bool> onSwitchEditMode, Action<int> onSelectAvatarMotion, Action onShowsSelectPhotoEffectDialog, Action onShowPhotoAlbum, Action<float> onAdjustDof, Action<Texture2D> onPhotoShot, bool enableCallCharacterTutorialGuide)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        Mysekai.MysekaiPhotoShotView.SetupImages(/* … */);
        Mysekai.MysekaiPhotoShotView.SetupSwitchEditModeToggle(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B7;
        Mysekai.PhotoShotPlayerHeadUpDisplay.Setup(/* … */);
        Mysekai.MysekaiPhotoShotView.SetupAvatarMotionSelector(/* … */);
        Mysekai.MysekaiPhotoShotView.SetupDofAdjustSlider(/* … */);
        TailCall(Sekai.Mysekai.MysekaiPhotoShotView.UpdateRemainFilmCount);

    B7:
        UnresolvedCall();
    }

    private void SetupAvatarMotionSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void SetupCallCharacterWaveParticle(AssetBundleLoader assetBundleLoader)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B43;

    B4:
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
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B43;

    B6:
        UnresolvedCall();
        CallIndirect(x8);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B15;
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B9:
        if (w8 == 0) goto B37;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B43;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B43;
        UnityEngine.Transform.set_position(/* … */);
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B30;
        if (x8 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B24:
        if (w8 == 0) goto B41;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        CP.LogUtility.LogError(/* … */);
        return;

    B30:
        if (x0 == 0) goto B43;
        Coffee.UIExtensions.UIParticle.Clear(/* … */);
        if (x0 == 0) goto B43;
        Coffee.UIExtensions.UIParticle.Stop(/* … */);
        if (x0 == 0) goto B43;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B43;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B43:
        UnresolvedCall();
    }

    private void SetupDofAdjustSlider()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Rendering.Mysekai.MysekaiCameraCaptureBridge.set_DofIntensity(/* … */);
        if (x8 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Rendering.Mysekai.MysekaiCameraCaptureBridge.set_DofIntensity(/* … */);
        if (x8 == 0) goto B8;

    B6:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B8:
        UnresolvedCall();
    }

    private void SetupImages(AssetBundleLoader assetBundleLoader)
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
        if (x19 == 0) goto B55;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B56;
        UnityEngine.UI.Image.set_sprite(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B56;
        UnityEngine.UI.Image.set_sprite(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B56;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B56;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B56;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();

    B60:
        if (x0 == 0) goto B56;
        UnityEngine.Transform.set_localPosition(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B56;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B56;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        Mysekai.MysekaiPhotoShotView.SetupCallCharacterWaveParticle(/* … */);
        if (x26 == 0) goto B56;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B56;
        UnityEngine.UI.Image.set_sprite(/* … */);
        // cmp w27, w8
        if (ArmCondition.LT) goto B22;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B56;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B56;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B56;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B56;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x26 == 0) goto B56;
        // cmp w8, #1
        if (ArmCondition.LT) goto B39;

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B56;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        // cmp w27, w8
        if (ArmCondition.LT) goto B35;

    B39:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B56;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x26 == 0) goto B56;
        // cmp w8, #1
        if (ArmCondition.LT) goto B49;

    B45:
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B56;
        UnityEngine.UI.Image.set_sprite(/* … */);
        // cmp w27, w8
        if (ArmCondition.LT) goto B45;

    B49:
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B56;
        UnityEngine.UI.Image.set_sprite(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B56;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B56;
        UnityEngine.UI.RawImage.set_texture(/* … */);

    B55:
        return;

    B56:
        UnresolvedCall();
    }

    private void SetupSwitchEditModeToggle(bool isEditAvatarMode)
    {
        // Generated implementations: 2, 116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        // cmp w20, #0
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public void Show()
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B4:
        UnresolvedCall();
    }

    public void ShowCallCharacterTutorialGuide()
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B50;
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
        UnresolvedCall();

    B50:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPhotoShotView.<>c__DisplayClass63_0>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B7:
        if (w8 == 0) goto B30;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        goto B47;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B43;
        ScreenManager.GetLayerObject(/* … */);
        if (x0 == 0) goto B43;
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B43;
        _ = UnityEngine.GameObject.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x20 == 0) goto B43;
        UnresolvedCall();
        if (w9 == 0) goto B48;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B33;

    B21:
        if (x8 == 0) goto B38;
        if ((w8 & (1UL << 0)) == 0) goto B39;

    B23:
        if (w8 == 0) goto B40;

    B24:
        if ((w8 & (1UL << 0)) == 0) goto B41;

    B25:
        if (w8 == 0) goto B49;

    B26:

    B47:
        TailCall(CP.LogUtility.LogError);

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B48:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B21;

    B33:
        if (x0 == 0) goto B43;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B43;
        TailCall(Sekai.TutorialGuide.SetupTapNavigate);

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B41:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B49:
        UnresolvedCall();
        goto B26;

    B43:
        UnresolvedCall();
    }

    private void SwitchAvatarMotionSelector(bool isAvatarMode)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void SwitchEditMode(bool isEditAvatarMode)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void SwitchPlayerHeadUpDisplay(bool show)
    {
        if (w1 == 0) goto B3;
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B3:
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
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
        if (x20 == 0) goto B12;
        _ = UnityEngine.Transform.position;
        if (x19 == 0) goto B12;
        TailJumpIndirect(x2);

    B12:
        UnresolvedCall();
    }

    public void UpdateRemainFilmCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiPhotoShotUtility.GetMysekaiPhotoFilmCount(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B12;
        UI.CustomTextMesh.SetNumericReplaceIfExceedsThreshold(/* … */);
        if (x0 == 0) goto B12;
        // cmp w20, #1
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B12;
        // cmp w20, #0
        TailCall(UnityEngine.Behaviour.set_enabled);

    B12:
        UnresolvedCall();
    }

}
