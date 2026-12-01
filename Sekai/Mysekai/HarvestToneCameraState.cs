// Sekai.Mysekai.HarvestToneCameraState
namespace Sekai.Mysekai;

class HarvestToneCameraState
{
    public HarvestToneCameraState(FieldCamera camera)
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
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
    }

    private GameObject GetFollowTarget()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return Result();

    B6:
        if (x19 == 0) goto B9;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Component.get_gameObject);

    B9:
        UnresolvedCall();
    }

    private void InheritPreCameraModel()
    {
        if (x9 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x9 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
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
        UnresolvedCall();

    B2:
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        if (x8 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<Mysekai.FieldCameraModel>(/* … */);
        UnresolvedCall();
        if (x9 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x9 == 0) goto B14;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        TailJumpIndirect(x2);

    B14:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        UnresolvedCall();
    }

    private void OnFinishToneCameraAnimation()
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public override void OnPinch(float distance)
    {
        return;
    }

    public void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();

    B30:
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        Mysekai.HarvestToneCameraState.GetFollowTarget(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        if (x8 == 0) goto B29;
        if (x21 == 0) goto B29;
        if (x20 == 0) goto B29;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        // fcmp s0, #0.0

    B32:
        _ = UnityEngine.Time.deltaTime;
        // cmp w8, #0
        // fcmp s0, s1
        if (ArmCondition.GE) goto B34;
        if (w8 != 0) goto B19;
        if (w8 == 0) goto B37;

    B33:
        CP.Easing.Quint.EaseInOutQuad(/* … */);
        if (x0 != 0) goto B21;
        goto B29;

    B34:
        if ((w8 & (1UL << 0)) == 0) goto B36;
        if (x8 == 0) goto B29;

    B17:
        return;

    B19:
        if (w8 != 0) goto B33;
        goto B37;

    B36:
        if (w8 != 0) goto B33;

    B37:
        UnresolvedCall();
        CP.Easing.Quint.EaseInOutQuad(/* … */);
        if (x0 == 0) goto B29;

    B21:
        if (x8 == 0) goto B29;
        // fcmp s0, s3
        // fcmp s0, #0.0
        Mysekai.FieldCamera.UpdatePosition(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x9 == 0) goto B29;
        if (x0 == 0) goto B29;
        TailCall(UnityEngine.Transform.LookAt);

    B29:
        UnresolvedCall();
    }

    public override void ResetCameraSetting()
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B7;
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Mysekai.FieldCameraStateBase.DoTweenCameraSetting);

    B7:
        UnresolvedCall();
    }

}
