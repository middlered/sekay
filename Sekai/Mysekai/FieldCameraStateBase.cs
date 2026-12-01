// Sekai.Mysekai.FieldCameraStateBase
namespace Sekai.Mysekai;

class FieldCameraStateBase
{
    public FieldCameraStateBase(FieldCamera owner)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = ClientConfig.Mysekai.FieldCameraConfigAddDistanceRatio;
        _ = ClientConfig.Mysekai.FieldCameraConfigMoveLookAtRatio;
        return Result();
    }

    protected void AddDistance(float delta)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        // fcmp s0, s3
        // fcmp s0, s2
        return;

    B3:
        UnresolvedCall();
    }

    protected void ClampCameraLookAtToFloorBounds()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B16;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        if (x9 == 0) goto B18;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B7;

    B18:
        UnresolvedCall();
        CallIndirect(x9);
        if (x8 != 0) goto B12;
        goto B16;

    B19:
        CallIndirect(x9);
        if (x8 == 0) goto B16;

    B12:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        Mysekai.MysekaiSiteModel.ClampToFloorBounds(/* … */);
        if (x21 == 0) goto B16;
        return;

    B16:
        UnresolvedCall();
    }

    private Vector2 ConvertAngle180(Vector2 angle)
    {
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s10, s3
        // fcmp s2, s5
        // fcmp s0, s3
        // fcmp s0, s5
        return Result();
    }

    protected void DoMoveAndRotate(Vector3 to, Vector2 toRotate, float duration)
    {
        // Generated implementations: 3, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        Mysekai.FieldCameraStateBase.KillTween(/* … */);

    B7:
        if (x8 == 0) goto B12;
        if (x21 == 0) goto B12;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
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
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    protected void DoTweenCameraSetting(Vector3 to, Vector2 toRotate, float toFov, float distance, float duration, Action onCompleted)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        Mysekai.FieldCameraStateBase.KillTween(/* … */);

    B7:
        if (x8 == 0) goto B17;
        if (x9 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Camera.fieldOfView;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s15, s3
        // fcmp s2, s5
        // fcmp s0, s3
        // fcmp s0, s5
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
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
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        TailCall(Unresolved);

    B17:
        UnresolvedCall();
    }

    protected void DoTweenCameraSetting(Vector3 to, Vector2 toRotate, float toFov, float distance, float duration, Ease animationCurve, Action onCompleted)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        Mysekai.FieldCameraStateBase.KillTween(/* … */);

    B7:
        if (x8 == 0) goto B17;
        if (x9 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Camera.fieldOfView;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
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
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        TailCall(Unresolved);

    B17:
        UnresolvedCall();
    }

    protected void DoTweenRotate(Vector2 rotation, float duration)
    {
        // Generated implementations: 1, 8 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        Mysekai.FieldCameraStateBase.KillTween(/* … */);

    B6:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s10, s14
        // fcmp s1, s15
        // fcmp s0, s14
        // fcmp s0, s15
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s10, s14
        // fcmp s1, s15
        // fcmp s0, s14
        // fcmp s0, s15
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if (x21 == 0) goto B12;
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    private Vector2 GetToRotation(Vector2 from, Vector2 to)
    {
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s12, s3
        // fcmp s2, s5
        // fcmp s0, s3
        // fcmp s0, s5
        return Result();
    }

    private void KillTween()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B7;
        // cmp w9, #1
        if (ArmCondition.NE) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(Unresolved);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void MoveCameraToDesiredPosition(Vector3 desiredCameraPosition)
    {
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B7;
        // fcmp s4, s5
        // fcmp s4, #0.0
        TailCall(UnityEngine.Transform.set_position);

    B7:
        UnresolvedCall();
    }

    protected void MoveLookAt(Vector2 delta)
    {
        if (x8 == 0) goto B17;
        if (x20 == 0) goto B17;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Transform.forward;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        // fcmp s2, s1
        if (ArmCondition.LE) goto B22;
        goto B10;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:

    B10:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Transform.right;
        if (x9 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x9 == 0) goto B17;
        return;

    B17:
        UnresolvedCall();
    }

    protected void ResetHouseDither(bool forceReset = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        Mysekai.FixtureManager.GetHouseView(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.HouseView.ResetHouseDither(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    protected void SetRotate(Vector2 value)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    protected void UpdateCameraCollision(float modelMinDistance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        // fcmp s11, s0
        if (ArmCondition.LE) goto B45;
        goto B17;

    B45:
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:

    B17:
        UnityEngine.LayerMask.NameToLayer(/* … */);
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnityEngine.Physics.Raycast(/* … */);
        if (w0 == 0) goto B49;
        _ = UnityEngine.RaycastHit.transform;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        _ = UnityEngine.GameObject.layer;
        UnityEngine.LayerMask.NameToLayer(/* … */);
        // cmp w20, w0
        if (ArmCondition.NE) goto B50;
        _ = UnityEngine.RaycastHit.distance;
        // fcmp s0, s1
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B36;
        // fcmp s6, s7
        // fcmp s6, #0.0
        UnityEngine.Transform.set_position(/* … */);
        goto B52;

    B49:
        goto B51;

    B50:

    B51:
        Mysekai.FieldCameraStateBase.MoveCameraToDesiredPosition(/* … */);

    B52:
        return;

    B36:
        UnresolvedCall();
    }

    protected void UpdateHouseDither()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        Mysekai.FixtureManager.GetHouseView(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x8 == 0) goto B10;
        if (x20 == 0) goto B10;
        TailCall(Sekai.Mysekai.HouseView.UpdateDitherAlpha);

    B10:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 16.
}
