// Sekai.Mysekai.Event.ChangeTalkCameraPositionEventData
namespace Sekai.Mysekai.Event;

class ChangeTalkCameraPositionEventData
{
    public ChangeTalkCameraPositionEventData(MysekaiEventType type, ICollection<Transform> targetGameObjects, Transform playerTransform)
    {
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public Transform get_PlayerTransform()
    {
        return Result();
    }

    public ICollection<Transform> get_TargetGameObjects()
    {
        return Result();
    }

    private void set_PlayerTransform(Transform value)
    {
        TailCall(Unresolved);
    }

    private void set_TargetGameObjects(ICollection<Transform> value)
    {
        TailCall(Unresolved);
    }

}
