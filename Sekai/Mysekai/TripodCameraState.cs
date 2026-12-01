// Sekai.Mysekai.TripodCameraState
namespace Sekai.Mysekai;

class TripodCameraState
{
    public TripodCameraState(FieldCamera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<Mysekai.FieldCameraStateBase>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<Mysekai.FieldCameraModel>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private float GetCameraPosY()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiUtility.GetPlayerPos(/* … */);
        return Result();
    }

    public override void OnDrag(Vector2 pos, Vector2 delta)
    {
        return;
    }

    public override void OnDuoDrag(Vector2 pos, Vector2 delta)
    {
        return;
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B20;
        if (x20 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.MysekaiUtility.GetPlayerPos(/* … */);
        Mysekai.FieldCamera.UpdatePositionFixedY(/* … */);
        if (x0 == 0) goto B20;
        Mysekai.FieldCamera.UpdateLookAt(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x19 == 0) goto B20;
        Mysekai.FieldCamera.SetNearClipPlane(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        TailCall(Sekai.Mysekai.FixtureManager.HideObstacleListIfNeeded);

    B20:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        Mysekai.FieldCamera.ResetNearClipPlane(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        Mysekai.Site.SiteObjectManager.ShowAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.FixtureManager.ShowAll);

    B6:
        UnresolvedCall();
    }

    public override void OnPinch(float distance)
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Camera.fieldOfView;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        // fcmp s0, s2
        // fcmp s0, s1
        TailCall(UnityEngine.Camera.set_fieldOfView);

    B5:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

    public override void ResetCameraSetting()
    {
        return;
    }

}
