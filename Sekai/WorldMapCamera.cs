// Sekai.WorldMapCamera
namespace Sekai;

class WorldMapCamera
{
    public WorldMapCamera()
    {
        TailCall(Sekai.ScrollCameraBase..ctor);
    }

    public void AddWorldMapContentGestures(List<WorldMapAreaContainer> containers)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B16;
        EventSystemGestureListener.AddGestureHandler(/* … */);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
        goto B17;

    B16:
        UnresolvedCall();

    B17:

    B18:
        UnresolvedCall();
        goto B22;
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void Awake()
    {
        TailCall(Sekai.ScrollCameraBase.Awake);
    }

    public override void Initialize()
    {
        TailCall(Sekai.ScrollCameraBase.Initialize);
    }

    protected override void LateUpdate()
    {
        ScrollCameraBase.LateUpdate(/* … */);
        TailCall(CP.SystemUtility.SafeCallback);
    }

    public void Setup(Vector3 defaultPosition, Vector2 scrollLimitMin, Vector2 scrollLimitMax)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        ScrollCameraBase.SetupScrollAreaSize(/* … */);
        if (x0 == 0) goto B8;
        EventSystemGestureListener.ClearGestureHandler(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B8;
        EventSystemGestureListener.AddGestureHandler(/* … */);
        ScrollCameraBase.SetPosition(/* … */);
        ScrollCameraBase.AdjustPinchScale(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    protected override void Update()
    {
        ScrollCameraBase.ClampPosition(/* … */);
        TailCall(Sekai.ScrollCameraBase.UpdateViewPosition);
    }

    public Action get_OnUpdateViewCamera()
    {
        return Result();
    }

    public void set_OnUpdateViewCamera(Action value)
    {
        TailCall(Unresolved);
    }

}
