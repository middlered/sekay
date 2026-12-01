// Sekai.Mysekai.ScreenshotCaptureCameraState
namespace Sekai.Mysekai;

class ScreenshotCaptureCameraState
{
    public ScreenshotCaptureCameraState(FieldCamera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = ClientConfig.Mysekai.FieldCameraConfigAddDistanceRatio;
        _ = ClientConfig.Mysekai.FieldCameraConfigMoveLookAtRatio;
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<Mysekai.FieldCameraModel>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
    }

    private bool CanSwitchToFpsMode(float value)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        // fcmp s1, s2
        return Result();

    B3:
        UnresolvedCall();
    }

    private PlayerAvatarPresenter GetFollowPlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;

    B4:
        return Result();
    }

    private Vector2 GetInterpolatedTrackingRange(float minAtMinZoom, float minAtMaxZoom, float maxAtMinZoom, float maxAtMaxZoom, float t)
    {
        // fcmp s4, s5
        // fcmp s4, #0.0
        return Result();
    }

    public override void OnDrag(Vector2 pos, Vector2 delta)
    {
        if (x8 == 0) goto B7;
        if (x20 == 0) goto B7;
        UnresolvedCall();
        // fcmp s12, s10
        // fcmp s0, s3
        // fcmp s0, s2
        // fcmp s1, s2
        if (ArmCondition.EQ) goto B13;
        // fcmp s0, s1
        // fcmp s0, #0.0
        if (x8 == 0) goto B7;

    B12:
        // fcmp s0, #0.0
        // fcmp s0, s1
        return;

    B13:
        if (x8 != 0) goto B12;

    B7:
        UnresolvedCall();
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
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x9 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x20 == 0) goto B13;
        Mysekai.PlayerAvatarPresenter.SetVisible(/* … */);
        if (x8 == 0) goto B24;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        if (x19 == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        return;

    B13:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B15:
        if (w8 == 0) goto B23;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (w8 == 0) goto B27;
        TailCall(CP.LogUtility.LogError);

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B23:
        UnresolvedCall();
        goto B16;

    B27:
        UnresolvedCall();
        TailCall(CP.LogUtility.LogError);

    B24:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x9 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
    }

    public override void OnPinch(float distance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        if (x8 == 0) goto B21;
        // fcmp s2, #0.0
        if (ArmCondition.MI) goto B23;
        // fcmp s2, s0
        // fcmp s2, s1
        if (x9 == 0) goto B21;
        // fcmp s2, s0
        if (ArmCondition.EQ) goto B9;
        // fcmp s0, s1
        // fcmp s0, #0.0
        goto B10;

    B23:
        TailCall(Sekai.Mysekai.FieldCamera.ChangeState);

    B9:

    B10:
        UnresolvedCall();
        if (x0 == 0) goto B21;
        // fcmp s9, #0.0
        if (w9 == 0) goto B22;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B22;
        if (x8 == 0) goto B21;
        // cmp w9, #2
        if (ArmCondition.LS) goto B22;
        if (ArmCondition.LT) goto B18;

    B17:
        // fcmp s1, s0
        if (ArmCondition.NE) goto B17;

    B18:
        if (x9 == 0) goto B21;
        if (x9 == 0) goto B21;
        // fcmp s1, s2
        // fcmp s1, s0
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x20 == 0) goto B9;
        _ = UnityEngine.Time.deltaTime;
        if (x8 == 0) goto B18;
        if (x21 == 0) goto B18;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.position;
        // fcmp s3, s4
        // fcmp s3, #0.0

    B9:
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        // fcmp s2, s3
        if (ArmCondition.EQ) goto B19;
        // fcmp s1, s2
        // fcmp s1, #0.0

    B19:
        // fcmp s1, #0.0
        // fcmp s3, s2
        // fcmp s3, s1
        // fcmp s5, s0
        // fcmp s5, s4
        Mysekai.FieldCamera.UpdatePosition(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.LookAt(/* … */);
        TailCall(Sekai.Mysekai.FieldCameraStateBase.UpdateHouseDither);

    B18:
        UnresolvedCall();
    }

    public override void ResetCameraSetting()
    {
        return;
    }

}
