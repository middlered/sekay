// Sekai.ScrollCameraBase
namespace Sekai;

class ScrollCameraBase
{
    public ScrollCameraBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AddGestureHandler(EventSystemGestureHandler handler)
    {
        if (x0 == 0) goto B4;
        TailCall(Sekai.EventSystemGestureListener.AddGestureHandler);

    B4:
        UnresolvedCall();
    }

    public void AddGestureHandlers(List<EventSystemGestureHandler> handlers)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        EventSystemGestureListener.AddGestureHandler(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
        goto B17;
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected void AdjustPinchScale()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:

    B3:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Camera.aspect;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        // fcmp s0, s8
        if (ArmCondition.HI) goto B3;

    B6:
        // fcmp s0, s2
        // fcmp s0, s1
        return;

    B7:
        UnresolvedCall();
    }

    protected virtual void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        return;
    }

    protected void CalcScrollLimitArea(float orthoSize, ref Vector2 scrollMin, ref Vector2 scrollMax)
    {
        if (x0 == 0) goto B2;
        _ = UnityEngine.Camera.aspect;
        return;

    B2:
        UnresolvedCall();
    }

    protected float CalcScrollLimitOrthoSize()
    {
        if (x0 == 0) goto B2;
        _ = UnityEngine.Camera.aspect;
        // fcmp s0, s1
        return Result();

    B2:
        UnresolvedCall();
    }

    protected Vector3 ClampPosition(Vector3 pos, float pinch)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = UnityEngine.Camera.aspect;
        return Result();

    B4:
        UnresolvedCall();
    }

    protected void ClampPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = UnityEngine.Camera.aspect;
        return;

    B4:
        UnresolvedCall();
    }

    public virtual void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.ScrollCameraBase.SetupScrollAreaSize);
    }

    protected virtual void LateUpdate()
    {
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Camera.set_orthographicSize);

    B4:
        UnresolvedCall();
    }

    public virtual void OnDrag(PointerGestureData gestureData)
    {
        if (x1 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B6;
        if (w9 == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public virtual void OnPinchScale(PointerGestureData gestureData)
    {
        if (x1 == 0) goto B5;
        // fcmp s0, s2
        // fcmp s0, s1
        return;

    B5:
        UnresolvedCall();
    }

    public void SetPosition(Vector3 position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Camera.aspect;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Transform.set_localPosition);

    B6:
        UnresolvedCall();
    }

    public void SetPosition(Vector3 position, float size)
    {
        TailCall(Sekai.ScrollCameraBase.SetPosition);
    }

    public void SetSize(float size)
    {
        return;
    }

    public void SetSizeWithAdjust(float size)
    {
        TailCall(Sekai.ScrollCameraBase.AdjustPinchScale);
    }

    protected void SetupScrollAreaSize(Vector2 scrollLimitMin, Vector2 scrollLimitMax)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Camera.aspect;
        // fcmp s0, s1
        // fcmp s11, s0
        // fcmp s11, s10
        if (x0 == 0) goto B10;
        UnityEngine.BoxCollider2D.set_size(/* … */);
        if (x20 == 0) goto B10;
        _ = UnityEngine.BoxCollider2D.size;
        TailCall(UnityEngine.BoxCollider2D.set_size);

    B10:
        UnresolvedCall();
    }

    protected virtual void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = UnityEngine.Camera.aspect;
        return;

    B4:
        UnresolvedCall();
    }

    protected void UpdateViewPosition()
    {
        return;
    }

    public bool get_EnabledInputEvent()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B5:
        UnresolvedCall();
    }

    public bool get_EnabledScroll()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B5:
        UnresolvedCall();
    }

    public float get_OrthoSize()
    {
        return Result();
    }

    public Vector3 get_Position()
    {
        return Result();
    }

    public BoxCollider2D get_ScreenCollider()
    {
        return Result();
    }

    public Camera get_ViewCamera()
    {
        return Result();
    }

    public void set_EnabledInputEvent(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void set_EnabledScroll(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

}
