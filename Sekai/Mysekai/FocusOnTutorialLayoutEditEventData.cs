// Sekai.Mysekai.FocusOnTutorialLayoutEditEventData
namespace Sekai.Mysekai;

class FocusOnTutorialLayoutEditEventData
{
    public FocusOnTutorialLayoutEditEventData(Vector3 focusTargetPos, float cameraYaw, Action onFocusCompleted)
    {
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        TailCall(Unresolved);
    }

    public float get_CameraYaw()
    {
        return Result();
    }

    public Vector3 get_FocusTargetPos()
    {
        return Result();
    }

    public Action get_OnFocusCompleted()
    {
        return Result();
    }

}
