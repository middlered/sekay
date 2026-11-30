// Sekai.Mysekai.CutSceneCameraState
namespace Sekai.Mysekai;

class CutSceneCameraState
{
    public CutSceneCameraState(FieldCamera camera)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = ClientConfig.Mysekai.FieldCameraConfigAddDistanceRatio;
        _ = ClientConfig.Mysekai.FieldCameraConfigMoveLookAtRatio;
        return Result();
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
        return;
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
        return;
    }

    public override void ResetCameraSetting()
    {
        return;
    }

}
