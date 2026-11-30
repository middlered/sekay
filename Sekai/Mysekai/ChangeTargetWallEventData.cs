// Sekai.Mysekai.ChangeTargetWallEventData
namespace Sekai.Mysekai;

class ChangeTargetWallEventData
{
    public ChangeTargetWallEventData(Wall wall)
    {
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        TailCall(Unresolved);
    }

    public Wall get_NextTarget()
    {
        return Result();
    }

    private void set_NextTarget(Wall value)
    {
        TailCall(Unresolved);
    }

}
