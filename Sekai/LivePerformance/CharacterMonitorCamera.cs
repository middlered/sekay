// Sekai.LivePerformance.CharacterMonitorCamera
namespace Sekai.LivePerformance;

class CharacterMonitorCamera
{
    static CharacterMonitorCamera()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public CharacterMonitorCamera()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private Vector3 CalcTargetPosition(float zoomRate, Vector3 cameraTargetPosition)
    {
        // fcmp s0, s4
        // fcmp s0, #0.0
        // fcmp s15, s0
        if (ArmCondition.LT) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if (w8 == 0) goto B6;

    B3:
        // fcmp s1, s0
        if (ArmCondition.LE) goto B27;

    B4:
        goto B30;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        // fcmp s1, s0
        if (ArmCondition.GT) goto B4;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:

    B30:

    B11:
        // fcmp s15, s0
        if (ArmCondition.LT) goto B38;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        // fcmp s1, s0
        if (ArmCondition.LE) goto B36;
        goto B37;

    B36:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:

    B37:
        // fcmp s10, s2
        // fcmp s10, #0.0

    B38:
        return Result();
    }

    private float CalculateZoomRate(float fov)
    {
        // fcmp s0, s1
        // fcmp s0, s2
        return Result();
    }

    public static CharacterMonitorCamera Create(string key, Transform parent, int width, int height, Transform stageRoot, Transform characterRoot)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp x24, #0
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x24 == 0) goto B9;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.Camera.set_clearFlags(/* … */);
        UnityEngine.Camera.set_backgroundColor(/* … */);
        UnityEngine.Camera.set_allowMSAA(/* … */);
        UnityEngine.LayerMask.NameToLayer(/* … */);
        UnityEngine.Camera.set_cullingMask(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B9;
        LivePerformance.CharacterMonitorCamera.Setup(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        UnityEngine.Transform.set_parent(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.RenderTexture.Release);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private Transform FindCharacter(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B14;
        goto B5;

    B4:
        if (x0 == 0) goto B14;

    B5:
        _ = UnityEngine.Transform.childCount;
        // cmp w21, w0
        if (ArmCondition.GE) goto B12;
        if (x0 == 0) goto B14;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B4;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        goto B13;

    B12:

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private Vector3 GetCharacterPosition(int characterId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B31;
        LivePerformance.CharacterMonitorCamera.FindCharacter(/* … */);
        if (w8 == 0) goto B5;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        LivePerformance.CharacterMonitorCamera.FindCharacter(/* … */);
        if (w8 != 0) goto B3;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x20 == 0) goto B28;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;

    B9:

    B10:
        return Result();

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B32:
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if (x20 == 0) goto B28;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x19 == 0) goto B28;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        goto B10;

    B21:
        if (x20 == 0) goto B28;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x19 == 0) goto B28;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Transform.position;
        goto B10;

    B28:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        return;
    }

    public void Setup(Transform stageRoot, Transform characterRoot, int width, int height)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UnityEngine.RenderTexture.Create(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B13;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B7:
        if (x0 == 0) goto B16;
        UnityEngine.Camera.set_targetTexture(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w8 == 0) goto B15;

    B11:
        if (x20 == 0) goto B16;

    B12:
        UnityEngine.Transform.set_forward(/* … */);

    B13:
        return;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B15:
        UnresolvedCall();
        if (x20 != 0) goto B12;

    B16:
        UnresolvedCall();
    }

    public void UpdateCamera()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        // cmn w1, #1
        if (ArmCondition.EQ) goto B8;
        LivePerformance.CharacterMonitorCamera.GetCharacterPosition(/* … */);
        // fcmp s0, s1
        if (ArmCondition.PL) goto B9;

    B8:
        return;

    B9:
        // cmp w9, w8
        if (ArmCondition.NE) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        // cmp w9, #1
        if (ArmCondition.NE) goto B42;

    B12:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B35;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B35;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        // fcmp s2, s0
        if (ArmCondition.LE) goto B40;
        goto B23;

    B40:
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:

    B23:
        if (x20 == 0) goto B35;
        UnityEngine.Transform.set_forward(/* … */);
        if (x0 == 0) goto B35;

    B25:
        UnityEngine.Camera.set_fieldOfView(/* … */);
        if (x0 == 0) goto B35;
        UnityEngine.Camera.set_nearClipPlane(/* … */);
        if (x0 == 0) goto B35;
        UnityEngine.Camera.set_farClipPlane(/* … */);
        if (x0 == 0) goto B35;
        TailCall(UnityEngine.Camera.set_aspect);

    B42:
        // fcmp s0, s1
        // fcmp s0, s2
        LivePerformance.CharacterMonitorCamera.CalcTargetPosition(/* … */);
        _ = UnityEngine.Time.time;
        UnityEngine.Mathf.PerlinNoise(/* … */);
        _ = UnityEngine.Time.time;
        UnityEngine.Mathf.PerlinNoise(/* … */);
        _ = UnityEngine.Time.deltaTime;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B35;
        UnresolvedCall();
        _ = UnityEngine.Transform.position;
        // fcmp s11, s12
        // fcmp s11, #0.0
        _ = UnityEngine.Time.deltaTime;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B35;
        UnresolvedCall();
        _ = UnityEngine.Transform.position;
        // fcmp s11, s12
        // fcmp s11, #0.0
        _ = UnityEngine.Time.deltaTime;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B35;
        UnresolvedCall();
        _ = UnityEngine.Transform.position;
        // fcmp s14, s12
        // fcmp s14, #0.0
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B35;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B35;
        UnityEngine.Transform.set_position(/* … */);
        LivePerformance.CharacterMonitorCamera.UpdateCameraRotation(/* … */);
        if (x0 != 0) goto B25;

    B35:
        UnresolvedCall();
    }

    private void UpdateCameraRotation(Vector3 targetPosition)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B20;
        goto B10;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:

    B10:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.position;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B23;
        UnityEngine.Quaternion.LookRotation(/* … */);
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.rotation;
        _ = UnityEngine.Time.deltaTime;
        UnityEngine.Quaternion.Slerp(/* … */);
        if (x20 == 0) goto B16;
        TailCall(UnityEngine.Transform.set_rotation);

    B23:
        return;

    B16:
        UnresolvedCall();
    }

    public float get_Aspect()
    {
        return Result();
    }

    public float get_CameraDelayFar()
    {
        return Result();
    }

    public float get_CameraDelayLimitDistanceFar()
    {
        return Result();
    }

    public float get_CameraDelayLimitDistanceNear()
    {
        return Result();
    }

    public float get_CameraDelayNear()
    {
        return Result();
    }

    public Vector3 get_CameraOffset()
    {
        return Result();
    }

    public float get_FarClipPlane()
    {
        return Result();
    }

    public float get_FollowBufferFar()
    {
        return Result();
    }

    public float get_FollowBufferNear()
    {
        return Result();
    }

    public float get_FollowSpeedX()
    {
        return Result();
    }

    public float get_FollowSpeedY()
    {
        return Result();
    }

    public float get_FollowSpeedZ()
    {
        return Result();
    }

    public float get_Fov()
    {
        return Result();
    }

    public bool get_IsDisableDelayedFollow()
    {
        return Result();
    }

    public bool get_IsHeadTracking()
    {
        return Result();
    }

    public float get_MaxSpeed()
    {
        return Result();
    }

    public float get_NearClipPlane()
    {
        return Result();
    }

    public float get_ShakeAmount()
    {
        return Result();
    }

    public float get_ShakeFrequency()
    {
        return Result();
    }

    public Transform get_StageRoot()
    {
        return Result();
    }

    public Vector3 get_TargetOffset()
    {
        return Result();
    }

    public Texture get_Texture()
    {
        return Result();
    }

    public void set_Aspect(float value)
    {
        return;
    }

    public void set_CameraDelayFar(float value)
    {
        return;
    }

    public void set_CameraDelayLimitDistanceFar(float value)
    {
        return;
    }

    public void set_CameraDelayLimitDistanceNear(float value)
    {
        return;
    }

    public void set_CameraDelayNear(float value)
    {
        return;
    }

    public void set_CameraOffset(Vector3 value)
    {
        return;
    }

    public void set_FarClipPlane(float value)
    {
        return;
    }

    public void set_FollowBufferFar(float value)
    {
        return;
    }

    public void set_FollowBufferNear(float value)
    {
        return;
    }

    public void set_FollowSpeedX(float value)
    {
        return;
    }

    public void set_FollowSpeedY(float value)
    {
        return;
    }

    public void set_FollowSpeedZ(float value)
    {
        return;
    }

    public void set_Fov(float value)
    {
        return;
    }

    public void set_IsDisableDelayedFollow(bool value)
    {
        return;
    }

    public void set_IsHeadTracking(bool value)
    {
        return;
    }

    public void set_MaxSpeed(float value)
    {
        return;
    }

    public void set_NearClipPlane(float value)
    {
        return;
    }

    public void set_ShakeAmount(float value)
    {
        return;
    }

    public void set_ShakeFrequency(float value)
    {
        return;
    }

    public void set_TargetOffset(Vector3 value)
    {
        return;
    }

}
