// Sekai.Core.Streaming.LightGroupRotationController
namespace Sekai.Core.Streaming;

class LightGroupRotationController
{
    public LightGroupRotationController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetNormalizedPan(float[] normalizedPanArray)
    {
        if (x1 == 0) goto B8;
        if (x8 == 0) goto B8;

    B3:
        // cmp w21, w9
        if (ArmCondition.GE) goto B8;
        // cmp w21, w9
        if (ArmCondition.GE) goto B8;
        if (x0 == 0) goto B7;
        Core.Streaming.LightRotationController.SetNormalizedPan(/* … */);
        if (x8 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public void SetNormalizedTilt(float[] normalizedTiltArray)
    {
        if (x1 == 0) goto B8;
        if (x8 == 0) goto B8;

    B3:
        // cmp w21, w9
        if (ArmCondition.GE) goto B8;
        // cmp w21, w9
        if (ArmCondition.GE) goto B8;
        if (x0 == 0) goto B7;
        Core.Streaming.LightRotationController.SetNormalizedTilt(/* … */);
        if (x8 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public void SetNormalizedZoom(float[] normalizedZoomArray)
    {
        if (x1 == 0) goto B8;
        if (x8 == 0) goto B8;

    B3:
        // cmp w21, w9
        if (ArmCondition.GE) goto B8;
        // cmp w21, w9
        if (ArmCondition.GE) goto B8;
        if (x0 == 0) goto B7;
        Core.Streaming.LightRotationController.SetNormalizedZoom(/* … */);
        if (x8 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public void SetPanAngle(float[] panAngleArray)
    {
        if (x1 == 0) goto B8;
        if (x8 == 0) goto B8;

    B3:
        // cmp w21, w9
        if (ArmCondition.GE) goto B8;
        // cmp w21, w9
        if (ArmCondition.GE) goto B8;
        if (x0 == 0) goto B7;
        Core.Streaming.LightRotationController.SetTiltAngle(/* … */);
        if (x8 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public void SetTiltAngle(float[] tiltAngleArray)
    {
        if (x1 == 0) goto B8;
        if (x8 == 0) goto B8;

    B3:
        // cmp w21, w9
        if (ArmCondition.GE) goto B8;
        // cmp w21, w9
        if (ArmCondition.GE) goto B8;
        if (x0 == 0) goto B7;
        Core.Streaming.LightRotationController.SetTiltAngle(/* … */);
        if (x8 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public LightRotationController[] get_LightRotationControllers()
    {
        return Result();
    }

}
