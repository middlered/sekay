// Sekai.Mysekai.FPSCameraState
namespace Sekai.Mysekai;

class FPSCameraState
{
    public FPSCameraState(FieldCamera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        if (x8 == 0) goto B6;
        if (w9 == 0) goto B3;
        return;

    B3:
        if (x9 == 0) goto B6;
        // fcmp s0, s2
        // fcmp s0, #0.0
        // fcmp s1, s2
        // fcmp s1, s4
        if (x8 == 0) goto B6;
        return;

    B6:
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

    B2:
        if (x8 == 0) goto B29;
        Mysekai.FPSCameraState.GetFocusTarget(/* … */);
        if (x0 == 0) goto B29;
        Mysekai.PlayerAvatarPresenter.SetVisible(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.eulerAngles;
        if (x21 == 0) goto B29;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B29;
        // cmp w9, #2
        if (ArmCondition.HI) goto B14;
        if (x8 == 0) goto B29;
        goto B16;

    B14:
        if (x8 == 0) goto B29;

    B16:
        if (x9 == 0) goto B29;
        if (x9 == 0) goto B29;
        Mysekai.FieldCameraStateBase.DoTweenCameraSetting(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 == 0) goto B23;

    B20:
        Mysekai.MysekaiUtility.SetScreenShotMode(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B24;
        goto B29;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B23:
        UnresolvedCall();
        Mysekai.MysekaiUtility.SetScreenShotMode(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;

    B24:
        Mysekai.Site.SiteObjectManager.ShowAll(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        Mysekai.FixtureManager.GetHouseView(/* … */);
        if (x0 == 0) goto B29;
        Mysekai.HouseView.ResetHouseDither(/* … */);
        return;

    B29:
        UnresolvedCall();
    }

    public void OnExit()
    {
        Mysekai.FPSCameraState.GetFocusTarget(/* … */);
        if (x0 == 0) goto B2;
        Mysekai.PlayerAvatarPresenter.SetVisible(/* … */);

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B4:
        TailCall(Sekai.Mysekai.MysekaiUtility.ResetScreenShotMode);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B6:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.ResetScreenShotMode);
    }

    public override void OnPinch(float distance)
    {
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B3;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.FieldCamera.ChangeState);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        Mysekai.FPSCameraState.GetFocusTarget(/* … */);
        if (x0 == 0) goto B14;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        Mysekai.FieldCamera.UpdatePosition(/* … */);
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        UnityEngine.Transform.set_rotation(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.forward;
        UnityEngine.Quaternion.LookRotation(/* … */);
        if (x20 == 0) goto B14;
        TailCall(UnityEngine.Transform.set_rotation);

    B14:
        UnresolvedCall();
    }

    public override void ResetCameraSetting()
    {
        return;
    }

    private void SetActiveUI(bool active)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w19 & (1UL << 0)) == 0) goto B5;

    B2:
        if (w8 == 0) goto B7;
        TailCall(Sekai.Mysekai.MysekaiUtility.ResetScreenShotMode);

    B4:
        UnresolvedCall();
        if ((w19 & (1UL << 0)) != 0) goto B2;

    B5:
        if (w8 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiUtility.SetScreenShotMode);

    B7:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.ResetScreenShotMode);

    B8:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.SetScreenShotMode);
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
