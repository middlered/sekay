// Sekai.Mysekai.ScreenshotCaptureFPSCameraState
namespace Sekai.Mysekai;

class ScreenshotCaptureFPSCameraState
{
    public ScreenshotCaptureFPSCameraState(FieldCamera camera)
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
        if (x20 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    private PlayerAvatarPresenter GetFocusTarget()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        // cmp w0, #0
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public override void OnDrag(Vector2 pos, Vector2 delta)
    {
        if (x8 == 0) goto B5;
        if ((w9 & (1UL << 0)) != 0) goto B2;
        if (x9 == 0) goto B5;
        // fcmp s0, s2
        // fcmp s0, #0.0
        // fcmp s1, s2
        // fcmp s1, s4
        if (x8 == 0) goto B5;

    B2:
        return;

    B5:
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
        if (x8 == 0) goto B32;
        Mysekai.ScreenshotCaptureFPSCameraState.GetFocusTarget(/* … */);
        if (x0 == 0) goto B14;
        Mysekai.PlayerAvatarPresenter.SetVisible(/* … */);
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B32;
        _ = UnityEngine.Transform.eulerAngles;
        if (x21 == 0) goto B32;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B32;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B32;
        // cmp w9, #2
        if (ArmCondition.HI) goto B22;
        if (x8 == 0) goto B32;
        goto B24;

    B14:
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B16:
        if (w8 == 0) goto B30;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        TailCall(CP.LogUtility.LogError);

    B22:
        if (x8 == 0) goto B32;

    B24:
        if (x9 == 0) goto B32;
        if (x9 == 0) goto B32;
        Mysekai.FieldCameraStateBase.DoTweenCameraSetting(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        Mysekai.Site.SiteObjectManager.ShowAll(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        Mysekai.FixtureManager.GetHouseView(/* … */);
        if (x0 == 0) goto B32;
        Mysekai.HouseView.ResetHouseDither(/* … */);
        return;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B32:
        UnresolvedCall();
    }

    public void OnExit()
    {
        return;
    }

    public override void OnPinch(float distance)
    {
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B7;
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.FieldCamera.ChangeState);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        Mysekai.ScreenshotCaptureFPSCameraState.GetFocusTarget(/* … */);
        if (x0 == 0) goto B10;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B10;
        Mysekai.FieldCamera.UpdatePosition(/* … */);
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        UnityEngine.Transform.set_rotation(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.forward;
        UnityEngine.Quaternion.LookRotation(/* … */);
        if (x20 == 0) goto B10;
        TailCall(UnityEngine.Transform.set_rotation);

    B10:
        UnresolvedCall();
    }

    public override void ResetCameraSetting()
    {
        return;
    }

    private void SetupMinPitch()
    {
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B6;
        // cmp w9, #2
        if (ArmCondition.HI) goto B4;
        if (x8 == 0) goto B6;
        return;

    B4:
        if (x8 == 0) goto B6;
        return;

    B6:
        UnresolvedCall();
    }

}
