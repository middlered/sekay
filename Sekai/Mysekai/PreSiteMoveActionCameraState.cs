// Sekai.Mysekai.PreSiteMoveActionCameraState
namespace Sekai.Mysekai;

class PreSiteMoveActionCameraState
{
    public PreSiteMoveActionCameraState(FieldCamera camera)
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

    private Vector2 GetInterpolatedTrackingRange(float minAtMinZoom, float minAtMaxZoom, float maxAtMinZoom, float maxAtMaxZoom, float t)
    {
        // fcmp s4, s5
        // fcmp s4, #0.0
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
        return;
    }

    public void OnExit()
    {
        return;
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
        Mysekai.PreSiteMoveActionCameraState.GetFollowPlayer(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x8 == 0) goto B14;
        if (x21 == 0) goto B14;
        if (x20 == 0) goto B14;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.position;

    B9:
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        // fcmp s2, s3
        if (ArmCondition.EQ) goto B15;
        // fcmp s1, s2
        // fcmp s1, #0.0

    B15:
        // fcmp s1, #0.0
        // fcmp s3, s2
        // fcmp s3, s1
        // fcmp s5, s0
        // fcmp s5, s4
        TailCall(Sekai.Mysekai.FieldCamera.UpdatePosition);

    B14:
        UnresolvedCall();
    }

    public override void ResetCameraSetting()
    {
        return;
    }

}
