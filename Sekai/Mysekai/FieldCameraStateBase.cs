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
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B12;
        goto B16;

    B11:
        CallIndirect(x8);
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
        // fcmp s11, s13
        // fcmp s1, s14
        // fcmp s0, s13
        // fcmp s0, s14
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s11, s13
        // fcmp s1, s14
        // fcmp s0, s13
        // fcmp s0, s14
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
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
        // fcmp s9, s3
        // fcmp s2, s5
        // fcmp s0, s3
        // fcmp s0, s5
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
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
        if (x19 == 0) goto B12;
        if (x21 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s13, s3
        // fcmp s2, s5
        // fcmp s0, s3
        // fcmp s0, s5
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        // fcmp s0, s15
        // fcmp s0, s8
        UnresolvedCall();
        // fcmp s0, s15
        // fcmp s0, s8
        UnresolvedCall();
        // fcmp s0, s15
        // fcmp s0, s8
        UnresolvedCall();
        // fcmp s0, s15
        // fcmp s0, s8
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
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
        if (x0 == 0) goto B7;
        if (w8 == 0) goto B7;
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
        if (w8 == 0) goto B15;
        if (w8 == 0) goto B16;

    B5:
        // fcmp s2, s1
        if (ArmCondition.LE) goto B7;
        goto B10;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:

    B10:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Transform.right;
        if (x9 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x9 == 0) goto B17;
        return;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B16:
        UnresolvedCall();
        goto B5;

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
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 == 0) goto B31;
        if (w8 == 0) goto B32;

    B12:
        // fcmp s11, s0
        if (ArmCondition.LE) goto B14;
        goto B17;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:

    B17:
        UnityEngine.LayerMask.NameToLayer(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Physics.Raycast(/* … */);
        if (w0 == 0) goto B30;
        _ = UnityEngine.RaycastHit.transform;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        _ = UnityEngine.GameObject.layer;
        UnityEngine.LayerMask.NameToLayer(/* … */);
        // cmp w20, w0
        if (ArmCondition.NE) goto B33;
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
        goto B35;

    B30:
        goto B34;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B32:
        UnresolvedCall();
        goto B12;

    B33:

    B34:
        Mysekai.FieldCameraStateBase.MoveCameraToDesiredPosition(/* … */);

    B35:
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
