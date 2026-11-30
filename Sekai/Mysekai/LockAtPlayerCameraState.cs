// Sekai.Mysekai.LockAtPlayerCameraState
namespace Sekai.Mysekai;

class LockAtPlayerCameraState
{
    public LockAtPlayerCameraState(FieldCamera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = ClientConfig.Mysekai.FieldCameraConfigAddDistanceRatio;
        _ = ClientConfig.Mysekai.FieldCameraConfigMoveLookAtRatio;
        if (x20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<Mysekai.FieldCameraModel>(/* … */);
        TailCall(Unresolved);

    B4:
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
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        TailCall(Sekai.Mysekai.FieldCameraStateBase.DoTweenCameraSetting);

    B3:
        UnresolvedCall();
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
        Mysekai.LockAtPlayerCameraState.GetFollowTarget(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x8 == 0) goto B14;
        if (x20 == 0) goto B14;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B14;

    B8:
        if (x0 == 0) goto B14;
        Mysekai.FieldCamera.UpdatePosition(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (x19 == 0) goto B14;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.Transform.LookAt);

    B14:
        UnresolvedCall();
    }

    public override void ResetCameraSetting()
    {
        return;
    }

}
