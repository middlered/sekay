// Sekai.GameViewEditor.VirtualCameraAnimationData
namespace Sekai.GameViewEditor;

class VirtualCameraAnimationData
{
    public VirtualCameraAnimationData()
    {
        TailCall(Cinemachine.CinemachineExtension..ctor);
    }

    private float FocalLengthToVerticalFOV(float focalLength, Vector2 sensorSize, bool isAdjustAspectRate)
    {
        // fcmp s8, s0
        if (ArmCondition.PL) goto B2;
        return Result();

    B2:
        if (w1 == 0) goto B5;
        _ = UnityEngine.Screen.currentResolution;
        _ = UnityEngine.Resolution.width;
        _ = UnityEngine.Screen.currentResolution;
        _ = UnityEngine.Resolution.height;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B5;

    B5:
        UnresolvedCall();
        return Result();
    }

    public float GetFov()
    {
        // fcmp s8, s0
        if (ArmCondition.PL) goto B2;
        return Result();

    B2:
        if (w8 == 0) goto B5;
        _ = UnityEngine.Screen.currentResolution;
        _ = UnityEngine.Resolution.width;
        _ = UnityEngine.Screen.currentResolution;
        _ = UnityEngine.Resolution.height;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B5;

    B5:
        UnresolvedCall();
        return Result();
    }

    public float GetFov(bool isAdjustFocalLength)
    {
        // fcmp s8, s0
        if (ArmCondition.PL) goto B2;
        return Result();

    B2:
        if (w1 == 0) goto B5;
        _ = UnityEngine.Screen.currentResolution;
        _ = UnityEngine.Resolution.width;
        _ = UnityEngine.Screen.currentResolution;
        _ = UnityEngine.Resolution.height;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B5;

    B5:
        UnresolvedCall();
        return Result();
    }

    private float GetVerticalSensorRate(bool isAdjustAspectRate = false)
    {
        if (w1 == 0) goto B3;
        _ = UnityEngine.Screen.currentResolution;
        _ = UnityEngine.Resolution.width;
        _ = UnityEngine.Screen.currentResolution;
        _ = UnityEngine.Resolution.height;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B3;

    B3:
        return Result();
    }

    protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w21, #3
        if (ArmCondition.NE) goto B6;
        GameViewEditor.VirtualCameraAnimationData.GetFov(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:

    B6:
        return;
    }

}
