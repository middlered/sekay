// Sekai.AreaCamera
namespace Sekai;

class AreaCamera
{
    public AreaCamera()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.ScrollCameraBase..ctor);
    }

    protected override void Awake()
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
        ScrollCameraBase.Awake(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B7:
        UnresolvedCall();
    }

    public void BackupPosition()
    {
        if (x8 == 0) goto B5;
        TailCall(UnityEngine.Transform.set_localPosition);

    B5:
        UnresolvedCall();
    }

    private void DragQuarterView(PointerGestureData gestureData)
    {
        if (x1 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (w9 == 0) goto B5;
        return;

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

    private void DragSideView(PointerGestureData gestureData)
    {
        if (x1 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (w9 == 0) goto B5;
        return;

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

    private void FinishFocus()
    {
        if (x8 == 0) goto B2;
        CP.SystemUtility.SafeCallback(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void FocusBackup(float delay, float duration, Action onFinish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Transform.position;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        TailCall(Sekai.AreaCamera.StartNextFocus);

    B7:
        UnresolvedCall();
    }

    public void FocusTarget(Vector3 worldPosition, float pinch, float delay, float duration, Action onFinish)
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B11:
        if (x0 != 0) goto B5;
        goto B8;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B14:
        UnresolvedCall();
        if (x0 == 0) goto B8;

    B5:
        _ = UnityEngine.Camera.aspect;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Camera.aspect;
        // fcmp s8, s0
        // fcmp s0, s13
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        TailCall(Sekai.AreaCamera.StartNextFocus);

    B8:
        UnresolvedCall();
    }

    public void ForceStopFocus()
    {
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B3;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        if (x8 == 0) goto B9;

    B3:
        CP.SystemUtility.SafeCallback(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        TailCall(Sekai.AreaCamera.StartNextFocus);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void FreeScroll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B4;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Clear(/* … */);
        TailCall(Sekai.ScrollCameraBase.set_EnabledScroll);

    B4:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        TailCall(Sekai.ScrollCameraBase.Initialize);
    }

    public override void OnDrag(PointerGestureData gestureData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        CallIndirect(x9);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnFinishFocusTween()
    {
        if (x8 == 0) goto B7;
        CP.SystemUtility.SafeCallback(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        TailCall(Sekai.AreaCamera.StartNextFocus);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public override void OnPinchScale(PointerGestureData gestureData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        CallIndirect(x9);
        return;

    B6:
        UnresolvedCall();
    }

    private void PinchScaleQuarterView(PointerGestureData gestureData)
    {
        if (x1 == 0) goto B5;
        // fcmp s0, s2
        // fcmp s0, s1
        return;

    B5:
        UnresolvedCall();
    }

    private void PinchScaleSideView(PointerGestureData gestureData)
    {
        if (x1 == 0) goto B5;
        // fcmp s0, s2
        // fcmp s0, s1
        return;

    B5:
        UnresolvedCall();
    }

    public void RestorePosition()
    {
        ScrollCameraBase.ClampPosition(/* … */);
        ScrollCameraBase.UpdateViewPosition(/* … */);
        TailJumpIndirect(x2);
    }

    public void Setup(AreaViewType viewType, Vector3 defaultPosition, Vector2 scrollLimitMin, Vector2 scrollLimitMax)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w20 == 0) goto B7;
        // cmp w20, #1
        if (ArmCondition.NE) goto B9;
        goto B8;

    B7:

    B8:

    B9:
        ScrollCameraBase.SetupScrollAreaSize(/* … */);
        if (x0 == 0) goto B13;
        EventSystemGestureListener.ClearGestureHandler(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B13;
        EventSystemGestureListener.AddGestureHandler(/* … */);
        ScrollCameraBase.SetPosition(/* … */);
        ScrollCameraBase.AdjustPinchScale(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void StartNextFocus()
    {
        // Generated implementations: 2, 108 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B19;
        UnresolvedCall();
        if (x8 != 0) goto B18;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.localPosition;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;

    B10:
        if (x8 == 0) goto B19;
        ScrollCameraBase.ClampPosition(/* … */);
        if (x0 == 0) goto B13;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B13:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B19;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B19;
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    protected override void Update()
    {
        if (w8 != 0) goto B2;

    B2:
        ScrollCameraBase.ClampPosition(/* … */);
        TailCall(Sekai.ScrollCameraBase.UpdateViewPosition);
    }

    public AreaCamera.ScrollMode get_CurrentScrollMode()
    {
        return Result();
    }

    public int get_FocusQueueCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

}
