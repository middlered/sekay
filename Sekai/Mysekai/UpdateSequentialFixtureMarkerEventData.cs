// Sekai.Mysekai.UpdateSequentialFixtureMarkerEventData
namespace Sekai.Mysekai;

class UpdateSequentialFixtureMarkerEventData
{
    public UpdateSequentialFixtureMarkerEventData(SequentialFixtureMarkerType type, bool isActive)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        return Result();
    }

    public UpdateSequentialFixtureMarkerEventData(SequentialFixtureMarkerType type, bool isActive, Vector3 targetPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        return Result();
    }

    public bool get_IsActive()
    {
        return Result();
    }

    public Vector3 get_TargetPosition()
    {
        return Result();
    }

    public SequentialFixtureMarkerType get_Type()
    {
        return Result();
    }

    private void set_IsActive(bool value)
    {
        return;
    }

    private void set_TargetPosition(Vector3 value)
    {
        return;
    }

    private void set_Type(SequentialFixtureMarkerType value)
    {
        return;
    }

}
