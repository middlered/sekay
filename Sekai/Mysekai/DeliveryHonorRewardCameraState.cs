// Sekai.Mysekai.DeliveryHonorRewardCameraState
namespace Sekai.Mysekai;

class DeliveryHonorRewardCameraState
{
    public DeliveryHonorRewardCameraState(FieldCamera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = ClientConfig.Mysekai.DeliveryHonorRewardCameraDistance;
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = ClientConfig.Mysekai.FieldCameraConfigAddDistanceRatio;
        _ = ClientConfig.Mysekai.FieldCameraConfigMoveLookAtRatio;
        if (x20 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<Mysekai.FieldCameraModel>(/* … */);
        UnresolvedCall();
        if (x10 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B8;
        if (x10 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();
    }

    private Sequence CreateAnimationSequence()
    {
        // Generated implementations: 4, 160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        return Result();
    }

    private PlayerAvatarPresenter GetFollowPlayer()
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

    B2:
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B15;
        if (x10 == 0) goto B15;
        if (x8 == 0) goto B15;
        // cmp w8, #0x10
        if (ArmCondition.NE) goto B14;
        Mysekai.DeliveryHonorRewardCameraState.GetFollowPlayer(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x8 == 0) goto B15;
        if (x20 == 0) goto B15;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B15;

    B14:
        Mysekai.DeliveryHonorRewardCameraState.CreateAnimationSequence(/* … */);
        UnresolvedCall();
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B15:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B3;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        TailCall(Unresolved);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public override void OnPinch(float distance)
    {
        return;
    }

    public void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.DeliveryHonorRewardCameraState.GetFollowPlayer(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        _ = UnityEngine.Time.deltaTime;
        if (x8 == 0) goto B16;
        if (x21 == 0) goto B16;
        if (x20 == 0) goto B16;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.position;
        // fcmp s3, s4
        // fcmp s3, #0.0

    B9:
        if (x0 == 0) goto B16;
        Mysekai.FieldCamera.UpdatePosition(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.Transform.LookAt);

    B16:
        UnresolvedCall();
    }

    public override void ResetCameraSetting()
    {
        return;
    }

}
