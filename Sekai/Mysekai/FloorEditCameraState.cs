// Sekai.Mysekai.FloorEditCameraState
namespace Sekai.Mysekai;

class FloorEditCameraState
{
    public FloorEditCameraState(FieldCamera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = ClientConfig.Mysekai.FieldCameraConfigAddDistanceRatio;
        _ = ClientConfig.Mysekai.FieldCameraConfigMoveLookAtRatio;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<Mysekai.FieldCameraModel>(/* … */);
        if (x8 == 0) goto B7;
        if (x20 == 0) goto B7;
        UnresolvedCall();
        return Result();

    B7:
        UnresolvedCall();
    }

    private bool CanRestoreCameraDistance(LayoutEditEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        if (w8 == 0) goto B6;
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        Mysekai.FixtureManager.GetFixture(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return Result();

    B10:
        if (x19 == 0) goto B12;
        _ = Mysekai.FixtureController.FixtureId;
        if (w9 == 0) goto B17;
        Mysekai.MysekaiFixtureUtility.IsBlock(/* … */);
        return Result();

    B17:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsBlock(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    private Direction ConvertYawToDirection()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        if (w8 == 0) goto B13;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B14;

    B12:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B4;

    B8:
        _ = System.Array.Length;
        // fcmp s8, s0
        // cmp w8, #4
        return Result();

    B13:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B12;

    B14:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B8;

    B4:
        UnresolvedCall();
    }

    private float GetNearestFixedAngle(float angle)
    {
        // fcmp s1, s0
        // fcmp s1, #0.0
        // fcmp s1, s2
        if (ArmCondition.GE) goto B7;
        // fcmp s1, s0
        if (ArmCondition.PL) goto B3;
        return Result();

    B3:
        // fcmp s1, s0
        if (ArmCondition.LS) goto B8;
        // fcmp s1, s0
        if (ArmCondition.LS) goto B9;
        // fcmp s1, s0
        if (ArmCondition.LT) goto B7;
        // fcmp s1, s0

    B7:
        return Result();

    B8:
        return Result();

    B9:
        return Result();
    }

    private Direction GetNextDirection()
    {
        // cmp w8, #4
        return Result();
    }

    private float GetRotationY()
    {
        // cmp x8, #3
        if (ArmCondition.HI) goto B2;

    B2:
        return Result();
    }

    private void OnChangeLookCamera()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B6;
        if (x8 == 0) goto B6;
        Mysekai.FieldCameraStateBase.DoTweenRotate(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public override void OnDrag(Vector2 pos, Vector2 delta)
    {
        if (x8 == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        Mysekai.FieldCameraStateBase.MoveLookAt(/* … */);
        TailCall(Sekai.Mysekai.FieldCameraStateBase.ClampCameraLookAtToFloorBounds);

    B4:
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x10 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (x9 == 0) goto B39;
        if (x10 == 0) goto B39;
        // cmp w10, #1
        // ccmp w10, #0xa, #4, ne
        if (ArmCondition.NE) goto B10;
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s0, s2
        if (ArmCondition.GE) goto B12;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B33;
        goto B12;

    B10:
        // cmp w10, #3
        if (ArmCondition.NE) goto B13;

    B12:
        Mysekai.FloorEditCameraState.ConvertYawToDirection(/* … */);

    B13:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B39;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B39;
        if (x9 == 0) goto B41;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B17;

    B41:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B22;
        goto B39;

    B42:
        CallIndirect(x9);
        if (x0 == 0) goto B39;

    B22:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B39;
        if (x9 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (x9 == 0) goto B39;
        Mysekai.FieldCameraStateBase.DoTweenCameraSetting(/* … */);
        if (x8 == 0) goto B39;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B39;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B39;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B39;
        Mysekai.EventDispatcher.Register(/* … */);
        if (x8 == 0) goto B39;
        return;

    B33:
        // fcmp s0, s1
        if (ArmCondition.LS) goto B37;
        // fcmp s0, s1
        if (ArmCondition.LS) goto B38;
        // fcmp s0, s1
        if (ArmCondition.LT) goto B12;
        // fcmp s0, s1
        goto B12;

    B37:
        goto B12;

    B38:
        goto B12;

    B39:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B6:
        UnresolvedCall();
    }

    private void OnFocusOnLayoutEdit(MysekaiEventDataBase eventDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B5;

    B4:
        return;

    B5:
        Mysekai.FloorEditCameraState.SetZoomSupportIfNeeded(/* … */);
        if (x8 == 0) goto B7;
        TailCall(Sekai.Mysekai.FieldCameraStateBase.DoTweenCameraSetting);

    B7:
        UnresolvedCall();
    }

    private void OnFocusOnTutorialLayoutEdit(MysekaiEventDataBase eventDataBase)
    {
        // Generated implementations: 1, 220 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B25;
        if (x22 == 0) goto B6;
        // cmp x9, x8
        // cmp x9, x8
        UnresolvedCall();
        if (x8 != 0) goto B7;
        goto B24;

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B24;

    B7:
        if (x9 == 0) goto B25;
        if (x10 == 0) goto B25;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B17;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B17;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B17;
        if (x9 == 0) goto B25;
        if (x9 == 0) goto B25;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B17;
        if (x8 == 0) goto B24;
        TailJumpIndirect(x2);

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        _ = ScreenManager.Instance;
        if (x22 == 0) goto B25;
        ScreenManager.DisableTapScreen(/* … */);
        if (x9 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x10 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Mysekai.FieldCameraStateBase.DoTweenCameraSetting);

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    private void OnLayoutAction(MysekaiEventDataBase obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B25;
        // cmp w11, w10
        if (ArmCondition.LO) goto B25;
        // cmp x9, x8
        if (ArmCondition.NE) goto B25;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #0xd
        if (ArmCondition.EQ) goto B16;
        // cmp w8, #0xe
        if (ArmCondition.NE) goto B15;
        TailCall(Sekai.Mysekai.FloorEditCameraState.OnChangeLookCamera);

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        // cmp w9, #3
        if (ArmCondition.HI) goto B20;
        goto B21;

    B9:
        Mysekai.FloorEditCameraState.CanRestoreCameraDistance(/* … */);
        if (w0 == 0) goto B15;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        // fcmp s0, s6
        if (ArmCondition.GE) goto B15;
        if (x9 == 0) goto B25;
        TailCall(Sekai.Mysekai.FieldCameraStateBase.DoTweenCameraSetting);

    B15:
        return;

    B20:

    B21:
        if (x8 == 0) goto B25;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        TailCall(Sekai.Mysekai.FieldCameraStateBase.DoTweenRotate);

    B25:
        UnresolvedCall();
    }

    public override void OnPinch(float distance)
    {
        if (x8 == 0) goto B5;
        if ((w9 & (1UL << 0)) != 0) goto B2;
        if (x8 == 0) goto B5;
        // fcmp s0, s3
        // fcmp s0, s2

    B2:
        return;

    B5:
        UnresolvedCall();
    }

    private void OnRotateCamera()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w9, #3
        if (ArmCondition.HI) goto B4;
        goto B5;

    B4:

    B5:
        if (x8 == 0) goto B9;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(Sekai.Mysekai.FieldCameraStateBase.DoTweenRotate);

    B9:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if (x0 == 0) goto B6;
        Mysekai.FieldCamera.UpdatePosition(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Transform.LookAt);

    B6:
        UnresolvedCall();
    }

    public override void ResetCameraSetting()
    {
        return;
    }

    private void RestoreCameraDistance()
    {
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        // fcmp s0, s6
        if (ArmCondition.GE) goto B5;
        if (x9 == 0) goto B6;
        TailCall(Sekai.Mysekai.FieldCameraStateBase.DoTweenCameraSetting);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void SetZoomSupportIfNeeded(FocusOnLayoutEditEventData eventData)
    {
        if (x1 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        // fcmp s0, s1
        // fcmp s0, s1
        if (ArmCondition.GT) goto B12;
        if (x8 == 0) goto B13;
        // fcmp s0, s2
        // fcmp s0, s1
        goto B11;

    B7:
        if (x8 == 0) goto B13;
        if (x9 == 0) goto B13;
        if (x8 == 0) goto B13;

    B11:

    B12:
        return;

    B13:
        UnresolvedCall();
    }

}
