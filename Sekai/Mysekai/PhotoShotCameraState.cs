// Sekai.Mysekai.PhotoShotCameraState
namespace Sekai.Mysekai;

class PhotoShotCameraState
{
    public PhotoShotCameraState(FieldCamera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = ClientConfig.Mysekai.FieldCameraConfigAddDistanceRatio;
        _ = ClientConfig.Mysekai.FieldCameraConfigMoveLookAtRatio;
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (x8 == 0) goto B16;
        // fcmp s2, s3
        // fcmp s2, #0.0
        // fcmp s0, s3
        // fcmp s0, s1
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        UnityEngine.Transform.set_rotation(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.forward;
        if (x8 == 0) goto B16;
        if (x9 == 0) goto B16;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B16;
        _ = UnityEngine.Transform.eulerAngles;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        TailCall(Sekai.Mysekai.FixtureManager.HideObstacleListIfNeeded);

    B16:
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

    B2:
        if (x8 == 0) goto B18;
        Mysekai.PhotoShotCameraState.GetFocusTarget(/* … */);
        if (x0 == 0) goto B18;
        Mysekai.PlayerAvatarPresenter.SetVisible(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        if (x21 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.forward;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        if (x21 == 0) goto B18;
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x21 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x9 == 0) goto B18;
        if (x10 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.Camera.set_fieldOfView(/* … */);
        if (w8 != 0) goto B86;
        UnresolvedCall();

    B86:
        if (x21 == 0) goto B18;
        if (x8 == 0) goto B18;
        UnityEngine.Camera.set_nearClipPlane(/* … */);
        if (x8 == 0) goto B18;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        if (x8 == 0) goto B18;
        if (x9 == 0) goto B18;
        if (x9 == 0) goto B18;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        UnityEngine.AI.NavMesh.Raycast(/* … */);
        if (w0 == 0) goto B90;
        _ = UnityEngine.AI.NavMeshHit.position;
        if ((w8 & (1UL << 0)) == 0) goto B57;
        if (w8 == 0) goto B30;

    B27:
        if (x20 != 0) goto B31;
        goto B18;

    B57:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B30:
        UnresolvedCall();
        if (x20 == 0) goto B18;

    B31:

    B90:
        if (x8 == 0) goto B18;
        if (x9 == 0) goto B18;
        // cmp w9, #0xf
        if (x9 == 0) goto B18;
        if (x8 == 0) goto B18;
        Mysekai.FieldCameraStateBase.DoTweenCameraSetting(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        Mysekai.FixtureManager.HideObstacleListIfNeeded(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B96;
        UnresolvedCall();

    B96:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        Mysekai.FixtureManager.GetHouseView(/* … */);
        if (x0 == 0) goto B18;
        Mysekai.HouseView.ResetHouseDither(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.PhotoShotCameraState.GetFocusTarget(/* … */);
        if (x0 == 0) goto B12;
        Mysekai.PlayerAvatarPresenter.SetVisible(/* … */);

    B12:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UnityEngine.Camera.set_nearClipPlane(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        Mysekai.Site.SiteObjectManager.ShowAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.FixtureManager.ShowAll);

    B8:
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
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiUtility.GetPlayerPos(/* … */);
        if (x20 != 0) goto B20;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiUtility.GetPlayerPos(/* … */);
        if (x20 == 0) goto B8;

    B20:
        Mysekai.FieldCamera.UpdatePosition(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.position;
        UnityEngine.Transform.set_position(/* … */);
        if (x19 == 0) goto B8;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Transform.LookAt);

    B8:
        UnresolvedCall();
    }

    public override void ResetCameraSetting()
    {
        return;
    }

}
