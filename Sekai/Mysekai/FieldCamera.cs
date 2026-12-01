// Sekai.Mysekai.FieldCamera
namespace Sekai.Mysekai;

class FieldCamera
{
    public FieldCamera()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CancelShake()
    {
        if (x0 == 0) goto B4;
        // cmp w9, #1
        if (ArmCondition.NE) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        if (x9 == 0) goto B5;
        TailCall(Unresolved);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void ChangeState(CameraStateType nextType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w19
        if (ArmCondition.EQ) goto B7;
        if (x21 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void ForceChangeState(CameraStateType nextType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public Vector3 GetPosition(float pitch, float yaw, Vector3 lookAt, Vector3 offset, float distance)
    {
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        return Result();
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B16;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Update(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.forward;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.up;
        if (x20 == 0) goto B16;
        if (x0 == 0) goto B16;
        CriWare.CriAtomEx3dListener.SetPosition(/* … */);
        if (x0 == 0) goto B16;
        CriWare.CriAtomEx3dListener.SetOrientation(/* … */);
        if (x0 == 0) goto B16;
        TailCall(CriWare.CriAtomEx3dListener.Update);

    B16:
        UnresolvedCall();
    }

    public void OnDrag(Vector2 pos, Vector2 delta)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B7;

    B6:
        return;

    B7:
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    public void OnDuoDrag(Vector2 pos, Vector2 delta)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B7;

    B6:
        return;

    B7:
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    public void OnPinch(float distance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B7;

    B6:
        return;

    B7:
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    public Vector3 PredictionUpdatePosition()
    {
        if (x8 == 0) goto B2;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    public void ResetCameraSetting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B7;

    B6:
        return;

    B7:
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    public void ResetFarClipPlane()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Camera.set_farClipPlane);

    B5:
        UnresolvedCall();
    }

    public void ResetNearClipPlane()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Camera.set_nearClipPlane);

    B5:
        UnresolvedCall();
    }

    public void ResetRotation()
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.set_rotation);

    B5:
        UnresolvedCall();
    }

    public void SetFarClipPlane(float farClipPlane)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Camera.set_farClipPlane);

    B5:
        UnresolvedCall();
    }

    public void SetLock(bool isLock)
    {
        return;
    }

    public void SetNearClipPlane(float nearClipPlane)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Camera.set_nearClipPlane);

    B5:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<Mysekai.FieldCameraModel>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.FieldCameraStateMachine>(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    private void SetupModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.FieldCameraModel>(/* … */);
        TailCall(Unresolved);
    }

    public void ShakeCamera(float shakeRange, float duration, int vibrato, bool fadeOut = false)
    {
        // Generated implementations: 3, 76 bytes total.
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
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        if (x8 == 0) goto B10;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        DG.Tweening.DOTween.Shake(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B10:
        UnresolvedCall();
    }

    public void UpdateAngle(float x, float y)
    {
        if (x19 == 0) goto B2;
        UnresolvedCall();
        // fcmp s12, s10
        // fcmp s1, s3
        // fcmp s1, s2
        return;

    B2:
        UnresolvedCall();
    }

    public void UpdateFOV()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Camera.set_fieldOfView);

    B3:
        UnresolvedCall();
    }

    public void UpdateLookAt()
    {
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.LookAt);

    B3:
        UnresolvedCall();
    }

    public void UpdatePosition()
    {
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B4;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (x19 == 0) goto B4;
        TailCall(UnityEngine.Transform.set_position);

    B4:
        UnresolvedCall();
    }

    public void UpdatePosition(float distance, float yaw, float pitch, Vector3 offset)
    {
        if (x8 == 0) goto B4;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.transform;
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (x19 == 0) goto B4;
        TailCall(UnityEngine.Transform.set_position);

    B4:
        UnresolvedCall();
    }

    public void UpdatePositionFixedY(float y)
    {
        Mysekai.FieldCamera.UpdatePosition(/* … */);
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        _ = UnityEngine.Transform.position;
        TailCall(UnityEngine.Transform.set_position);

    B3:
        UnresolvedCall();
    }

    public void UpdateRotation(Quaternion quaternion)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.set_rotation);

    B3:
        UnresolvedCall();
    }

    public CameraParam get_CameraParam()
    {
        return Result();
    }

    public CameraStateType get_CurrentState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public IState get_CurrentStateInstance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public Vector3 get_Forward()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.get_forward);

    B3:
        UnresolvedCall();
    }

    public bool get_IsLock()
    {
        return Result();
    }

    public Vector3 get_LockAt()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public FieldCameraModel get_Model()
    {
        return Result();
    }

    public float get_Pitch()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Vector3 get_Position()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.get_position);

    B3:
        UnresolvedCall();
    }

    public CameraStateType get_PrevState()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Vector3 get_Right()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.get_right);

    B3:
        UnresolvedCall();
    }

    public CameraSetting get_Setting()
    {
        return Result();
    }

    public Camera get_ViewCamera()
    {
        return Result();
    }

    public float get_Yaw()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
