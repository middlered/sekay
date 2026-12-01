// Sekai.Core.VirtualLive.GyroCamera
namespace Sekai.Core.VirtualLive;

class GyroCamera
{
    static GyroCamera()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public GyroCamera()
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.GyroCamera.LockOnParam>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.VirtualLiveGyroController>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<Core.ValueController>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    private Quaternion CalcCameraRotation()
    {
        if (x0 == 0) goto B2;
        Core.VirtualLive.VirtualLiveGyroController.GetRotation(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        TailCall(UnityEngine.Quaternion.Internal_FromEulerRad);

    B2:
        UnresolvedCall();
    }

    public void EndLockOn(GyroCamera.LockOnEndType endType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B64;

    B59:
        // cmp w20, #1
        if (ArmCondition.LE) goto B65;

    B60:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B7;
        // cmp w20, #3
        if (ArmCondition.EQ) goto B7;
        // cmp w20, #4
        if (ArmCondition.NE) goto B18;
        if (x9 == 0) goto B54;
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B19;
        goto B35;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B59;

    B64:
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.GT) goto B60;

    B65:
        if (w20 == 0) goto B74;
        // cmp w20, #1
        if (ArmCondition.NE) goto B18;
        if (x9 == 0) goto B54;
        if (w9 != 0) goto B70;
        UnresolvedCall();

    B70:
        // cmp w8, #2
        if (ArmCondition.NE) goto B19;
        goto B35;

    B7:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B35;

    B19:
        // cmp w8, #1
        if (ArmCondition.NE) goto B30;
        if (x8 == 0) goto B54;
        if (x8 == 0) goto B54;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.Easing.EasingUtils.Get(/* … */);
        if (x20 == 0) goto B54;
        Core.ValueController.Start(/* … */);
        if (x8 == 0) goto B54;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        if (x0 == 0) goto B54;
        Core.VirtualLive.VirtualLiveGyroController.Recenter(/* … */);
        if (x8 == 0) goto B54;
        if (x0 != 0) goto B53;
        goto B54;

    B30:
        return;

    B74:
        if (w9 == 0) goto B8;
        // cmp w8, #2
        if (ArmCondition.NE) goto B19;

    B35:
        if (x8 == 0) goto B54;
        if (x8 == 0) goto B54;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        CP.Easing.EasingUtils.Get(/* … */);
        if (x21 == 0) goto B54;
        Core.ValueController.Start(/* … */);
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        Core.VirtualLive.VirtualLiveGyroController.GetRotation(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        if (x8 == 0) goto B54;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        Core.VirtualLive.VirtualLiveGyroController.Recenter(/* … */);
        if (x8 == 0) goto B54;
        // cmp w20, #1
        if (ArmCondition.NE) goto B51;
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        CP.Easing.EasingUtils.Get(/* … */);
        if (x21 == 0) goto B54;
        TailCall(Sekai.Core.ValueController.Start);

    B51:
        if (x21 == 0) goto B54;

    B53:
        TailCall(Sekai.Core.ValueController.Clear);

    B8:
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B19;
        goto B35;

    B54:
        UnresolvedCall();
    }

    public VirtualLiveCameraType GetCameraType()
    {
        return Result();
    }

    private Vector3 GetCenterAngle()
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        // fcmp s2, s3
        if (ArmCondition.LS) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Quaternion.LookRotation(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        goto B22;

    B10:

    B22:
        return Result();

    B5:
        UnresolvedCall();
    }

    private float GetDefaultZoomRate()
    {
        // fcmp s0, #0.0
        return Result();
    }

    private Vector3 GetGyroEulerAngles()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        return Result();

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B17:
        if (x0 == 0) goto B10;
        Core.VirtualLive.VirtualLiveGyroController.GetRotation(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    private float GetMaxZoomRate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        // fcmp s1, #0.0
        if (ArmCondition.GT) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        // fcmp s1, #0.0
        if (ArmCondition.LE) goto B2;

    B4:
        if (w8 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
        return Result();
    }

    public Transform GetRootTransform()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Component.get_transform);

    B8:
        UnresolvedCall();
    }

    private float GetStartInterpolationEndZoomLate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B16;

    B6:
        Core.ValueController.IsValid(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (x8 == 0) goto B16;
        if (w8 != 0) goto B11;
        goto B13;

    B10:
        if (w8 == 0) goto B13;

    B11:
        if (w8 == 0) goto B14;

    B12:
        goto B15;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B14:
        UnresolvedCall();

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    public void InitVirtualMessageCamera(float offsetY, float zoomRate)
    {
        return;
    }

    public bool IsLockOnActive()
    {
        // cmp w8, #0
        return Result();
    }

    public void OnChangeTarget(LockOnModule.ChangeTargetType changeType, int characterId, UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        // cmp w20, #3
        if (ArmCondition.EQ) goto B16;
        // cmp w20, #2
        if (ArmCondition.NE) goto B17;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        goto B9;

    B16:
        return;

    B17:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:

    B9:
        TailCall(Sekai.Core.VirtualLive.GyroCamera.StartLockOn);
    }

    public void OnExit()
    {
        if (x0 == 0) goto B7;
        TailCall(Sekai.Core.VirtualLive.VirtualLiveGyroController.OnExit);

    B7:
        UnresolvedCall();
    }

    public void OnForceLockOnCenter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B34;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;

    B8:
        UnityEngine.XR.InputTracking.Recenter(/* … */);
        if (x1 == 0) goto B11;
        if (x0 == 0) goto B35;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.GyroCamera.<RecenterCoroutine>d__55>(/* … */);
        if (x21 == 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B35;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        if (x0 == 0) goto B35;
        Core.ValueController.Clear(/* … */);
        Core.VirtualLive.GyroCamera.GetStartInterpolationEndZoomLate(/* … */);
        if (x20 == 0) goto B35;
        Core.VirtualLive.LockOnModule.GetTargetPosition(/* … */);
        if (w0 == 0) goto B34;
        if (x0 == 0) goto B35;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B35;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B35;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B35;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B35;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();

    B56:
        UnityEngine.Quaternion.LookRotation(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        if (x0 == 0) goto B35;
        Core.VirtualLive.VirtualLiveGyroController.GetRotation(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        Core.ValueController.Clear(/* … */);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x20 == 0) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x20 == 0) goto B35;

    B34:
        return;

    B35:
        UnresolvedCall();
    }

    public void OnLostTarget(LockOnModule.ClearTargetType type)
    {
        // cmp w1, #2
        if (ArmCondition.HI) goto B2;
        TailCall(Sekai.Core.VirtualLive.GyroCamera.EndLockOn);

    B2:
        return;
    }

    public void OnPinchScale(float value)
    {
        if (x0 == 0) goto B2;
        Core.ValueController.Clear(/* … */);
        // fcmp s0, s1
        // fcmp s0, #0.0
        TailCall(Sekai.Core.VirtualLive.GyroCamera.UpdateCameraScale);

    B2:
        UnresolvedCall();
    }

    public void OnSetSameTarget()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        // fcmp s8, s0
        if (ArmCondition.GE) goto B13;

    B3:
        if (w9 == 0) goto B17;
        // fcmp s8, s1
        if (ArmCondition.PL) goto B18;

    B5:
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        Core.VirtualLive.GyroCamera.StartLockOn(/* … */);
        if (w8 != 0) goto B43;
        goto B36;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.LT) goto B3;

    B13:
        if (w9 == 0) goto B42;
        // cmp w9, #1
        if (ArmCondition.NE) goto B32;

    B49:
        if (x0 == 0) goto B44;
        TailCall(Sekai.Core.VirtualLive.LockOnModule.RequestClearTarget);

    B17:
        UnresolvedCall();
        // fcmp s8, s1
        if (ArmCondition.MI) goto B5;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B24;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:

    B24:
        // fcmp s0, s8
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        Core.VirtualLive.GyroCamera.StartLockOn(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CP.Easing.EasingUtils.Get(/* … */);
        if (x20 == 0) goto B44;
        goto B30;

    B42:
        UnresolvedCall();
        // cmp w9, #1
        if (ArmCondition.EQ) goto B49;

    B32:
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        Core.VirtualLive.GyroCamera.StartLockOn(/* … */);
        // fcmp s0, #0.0
        if (w8 != 0) goto B43;

    B36:
        UnresolvedCall();

    B43:
        CP.Easing.EasingUtils.Get(/* … */);
        if (x20 == 0) goto B44;

    B30:
        TailCall(Sekai.Core.ValueController.Start);

    B44:
        UnresolvedCall();
    }

    public void OnSetTarget()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.Core.VirtualLive.GyroCamera.StartLockOn);
    }

    public void OnSwitch()
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B12;
        Core.VirtualLive.VirtualLiveGyroController.OnSwitch(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B12;
        UnityEngine.Camera.set_fieldOfView(/* … */);
        // fcmp s0, #0.0
        if (x8 == 0) goto B12;
        UnresolvedCall();
        Core.VirtualLive.GyroCamera.Recenter(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        Core.VirtualLive.VirtualLiveGyroController.GetRotation(/* … */);
        if (x20 == 0) goto B12;
        TailCall(UnityEngine.Transform.set_localRotation);

    B12:
        UnresolvedCall();
    }

    private void Recenter()
    {
        UnityEngine.XR.InputTracking.Recenter(/* … */);
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B14;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.GyroCamera.<RecenterCoroutine>d__55>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        // cmp w8, #3
        if (ArmCondition.EQ) goto B10;
        if (w8 != 0) goto B9;
        Core.VirtualLive.GyroCamera.GetCenterAngle(/* … */);
        Core.VirtualLive.GyroCamera.CalcCameraRotation(/* … */);

    B9:
        return;

    B10:
        Core.VirtualLive.GyroCamera.GetCenterAngle(/* … */);
        Core.VirtualLive.GyroCamera.CalcCameraRotation(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        Core.ValueController.Clear(/* … */);
        if (x8 == 0) goto B14;
        return;

    B14:
        UnresolvedCall();
    }

    private IEnumerator RecenterCoroutine()
    {
        // Generated implementations: 6, 324 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.GyroCamera.<RecenterCoroutine>d__55>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();
    }

    public void ResetCamera()
    {
        if (x0 == 0) goto B5;
        Core.VirtualLive.LockOnModule.IsLockOnMode(/* … */);
        if (w0 == 0) goto B26;
        if (x0 == 0) goto B5;
        Core.VirtualLive.LockOnModule.ForceLockOnCenter(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        return;

    B26:
        TailCall(Sekai.Core.VirtualLive.GyroCamera.Recenter);

    B5:
        UnresolvedCall();
    }

    public void RotateCamera(Vector2 delta)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B4:
        return;

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B8:
        if (w8 == 0) goto B20;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B21;
        // cmp w8, #3
        if (ArmCondition.NE) goto B4;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;

    B20:
        _ = Core.VirtualLive.GyroCamera.ZoomRate;
        // fcmp s0, s1
        // fcmp s0, #0.0
        return;

    B21:
        _ = Core.VirtualLive.GyroCamera.ZoomRate;
        if (x8 == 0) goto B18;
        // fcmp s0, s1
        // fcmp s0, #0.0
        return;

    B18:
        UnresolvedCall();
    }

    public void Set(LockOnModule lockOnModule)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        if (x20 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 != 0) goto B8;

    B6:
        UnresolvedCall();

    B7:

    B8:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
    }

    public void SetTargetOffset(Vector3 targetOffset)
    {
        return;
    }

    public void SetupCamera(VirtualLiveCameraManager manager)
    {
        TailCall(Unresolved);
    }

    public void ShakeVertical(float amount, int count, float duration)
    {
        // Generated implementations: 4, 32 bytes total.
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
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        // cmp w19, #1
        if (ArmCondition.LT) goto B13;
        goto B9;

    B8:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        // cmp w28, w19
        if (ArmCondition.GT) goto B13;

    B9:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w19, w28
        if (w8 != 0) goto B8;
        UnresolvedCall();
        goto B8;

    B13:
        TailCall(DG.Tweening.TweenExtensions.Play<object>);
    }

    private void StartLockOn(Vector3 targetPosition, bool isStartSwipeZoomRateSave, bool isGyroControllerReset, float time, EasingFunction easingFunction, EasingMode easingMode)
    {
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x24 != 0) goto B6;
        goto B18;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x24 == 0) goto B18;

    B6:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.Easing.EasingUtils.Get(/* … */);
        if (x24 == 0) goto B18;
        Core.ValueController.Start(/* … */);
        if (x8 == 0) goto B18;
        if (w21 == 0) goto B14;

    B14:
        if (w20 == 0) goto B17;
        if (x0 == 0) goto B18;
        Core.VirtualLive.VirtualLiveGyroController.Recenter(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public void StartLockOn(Transform lockOnObjectTransform, float time, EasingFunction easingFunction = (EasingFunction)1, EasingMode easingMode = (EasingMode)2)
    {
        if (x0 == 0) goto B15;
        Core.ValueController.Clear(/* … */);
        // cmn w24, #3
        if (ArmCondition.HI) goto B3;
        // cmp w8, #3
        goto B4;

    B3:
        Core.VirtualLive.GyroCamera.EndLockOn(/* … */);

    B4:
        if (x19 == 0) goto B15;
        // cmn w24, #2
        _ = UnityEngine.Transform.position;
        Core.VirtualLive.GyroCamera.StartLockOn(/* … */);
        if (x0 == 0) goto B49;
        Core.VirtualLive.LockOnModule.ClearTarget(/* … */);

    B49:
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
    }

    public void StartLockOn(float time, EasingFunction easingFunction = (EasingFunction)1, EasingMode easingMode = (EasingMode)2)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B6:
        if (x0 == 0) goto B14;
        Core.ValueController.Clear(/* … */);
        // cmn w24, #3
        if (ArmCondition.HI) goto B9;
        // cmp w8, #3
        goto B10;

    B9:
        Core.VirtualLive.GyroCamera.EndLockOn(/* … */);

    B10:
        Core.VirtualLive.GyroCamera.GetStartInterpolationEndZoomLate(/* … */);
        if (x23 == 0) goto B14;
        Core.VirtualLive.LockOnModule.GetTargetPosition(/* … */);
        if (w0 == 0) goto B13;
        // cmn w24, #2
        Core.VirtualLive.GyroCamera.StartLockOn(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void StartLockOnPreProcess(out bool isStartSwipeZoomRateSave, out bool isGyroControllerReset)
    {
        if (x0 == 0) goto B6;
        Core.ValueController.Clear(/* … */);
        // cmn w9, #3
        if (ArmCondition.HI) goto B5;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B4;

    B4:
        return;

    B5:
        TailCall(Sekai.Core.VirtualLive.GyroCamera.EndLockOn);

    B6:
        UnresolvedCall();
    }

    public void UpdateCamera()
    {
        // Generated implementations: 1, 1212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B82;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B82;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B82;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B82;

    B10:
        if (x0 == 0) goto B83;
        Core.VirtualLive.VirtualLiveGyroController.Update(/* … */);
        if (x0 == 0) goto B83;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B83;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B83;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B83;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B83;
        _ = UnityEngine.Transform.position;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B83;
        Core.ValueController.IsValid(/* … */);
        if (w0 == 0) goto B86;
        if (x0 == 0) goto B83;
        Core.ValueController.Update(/* … */);
        if (x0 == 0) goto B83;
        Core.ValueController.IsInterpolation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B86;
        if (x0 == 0) goto B83;
        Core.ValueController.Clear(/* … */);

    B86:
        // cmp w8, #1
        if (ArmCondition.GT) goto B90;
        if (w8 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.NE) goto B75;
        Core.VirtualLive.GyroCamera.<UpdateCamera>g__CalcTargetPosition|49_0(/* … */);
        if (w0 == 0) goto B64;
        if (x8 == 0) goto B83;
        if (x8 == 0) goto B83;
        if (w8 != 0) goto B89;
        UnresolvedCall();

    B89:
        if ((w8 & (1UL << 0)) != 0) goto B34;
        if (x0 == 0) goto B83;
        Core.VirtualLive.VirtualLiveGyroController.Recenter(/* … */);

    B34:
        if (x0 == 0) goto B83;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B83;
        _ = UnityEngine.Transform.position;
        UnresolvedCall();
        UnityEngine.Quaternion.LookRotation(/* … */);
        UnresolvedCall();
        Core.VirtualLive.GyroCamera.GetGyroEulerAngles(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B83;
        Core.ValueController.Update(/* … */);
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B83;
        Core.ValueController.IsInterpolation(/* … */);
        if (w0 == 0) goto B69;
        if (x8 == 0) goto B83;
        if (x8 == 0) goto B83;
        UnityEngine.Quaternion.Slerp(/* … */);
        if (x21 == 0) goto B83;
        if (w9 != 0) goto B46;
        UnresolvedCall();
        if (x8 == 0) goto B83;

    B46:
        goto B75;

    B90:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B93;
        // cmp w8, #3
        if (ArmCondition.NE) goto B75;
        if (x8 == 0) goto B83;
        Core.VirtualLive.GyroCamera.CalcCameraRotation(/* … */);
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B83;
        Core.ValueController.Update(/* … */);
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B83;
        Core.ValueController.IsInterpolation(/* … */);
        if (w0 == 0) goto B65;
        if (x8 == 0) goto B83;
        if (x9 == 0) goto B83;
        UnityEngine.Quaternion.Slerp(/* … */);
        goto B63;

    B25:
        Core.VirtualLive.GyroCamera.CalcCameraRotation(/* … */);
        goto B63;

    B93:
        Core.VirtualLive.GyroCamera.<UpdateCamera>g__CalcTargetPosition|49_0(/* … */);
        if (w0 == 0) goto B64;
        if (x0 == 0) goto B83;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B83;
        _ = UnityEngine.Transform.position;
        UnresolvedCall();
        UnityEngine.Quaternion.LookRotation(/* … */);
        if (x8 == 0) goto B83;
        if (x8 == 0) goto B83;
        UnresolvedCall();
        Core.VirtualLive.GyroCamera.GetGyroEulerAngles(/* … */);
        if (x8 == 0) goto B83;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);

    B63:
        goto B75;

    B64:
        Core.VirtualLive.GyroCamera.EndLockOn(/* … */);
        goto B75;

    B65:
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B83;
        Core.ValueController.Clear(/* … */);
        if (x8 == 0) goto B83;
        goto B75;

    B69:
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B83;
        Core.ValueController.Clear(/* … */);
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        if (x21 == 0) goto B83;

    B75:
        if (x0 == 0) goto B83;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B83;
        UnityEngine.Transform.set_localRotation(/* … */);
        if (x0 == 0) goto B83;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B83;
        _ = UnityEngine.Transform.localEulerAngles;
        if (x0 == 0) goto B83;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B83;
        UnityEngine.Transform.set_localEulerAngles(/* … */);
        Core.VirtualLive.GyroCamera.UpdateCameraScale(/* … */);

    B82:
        return;

    B83:
        UnresolvedCall();
    }

    private void UpdateCameraScale()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B24;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B24;

    B6:
        UnityEngine.Camera.set_fieldOfView(/* … */);
        if (x20 == 0) goto B24;
        _ = UnityEngine.Camera.fieldOfView;
        if (x8 == 0) goto B24;
        UnityEngine.Camera.set_fieldOfView(/* … */);
        _ = Core.VirtualLive.GyroCamera.ZoomRate;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        // fcmp s9, s8
        if (ArmCondition.NE) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B21;
        return;

    B21:
        if (x8 == 0) goto B23;
        CallIndirect(x9);

    B23:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    public VirtualLiveGyroController get_GyroController()
    {
        return Result();
    }

    public bool get_IsEnableEyeGuidance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public Action<float> get_OnUpdateZoom()
    {
        return Result();
    }

    public float get_SwipeZoomRate()
    {
        return Result();
    }

    public float get_ZoomRate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Camera.fieldOfView;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 == 0) goto B11;
        goto B12;

    B11:
        UnresolvedCall();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public void set_OnUpdateZoom(Action<float> value)
    {
        TailCall(Unresolved);
    }

    private void set_SwipeZoomRate(float value)
    {
        return;
    }

}
