// Sekai.Mysekai.LocationTable
namespace Sekai.Mysekai;

class LocationTable
{
    public LocationTable(Vector3 tileSize)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public LocationData Get(Grid2DIndex gridIndex, GridType gridType, GridBound bound)
    {
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToGridPosition(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToGrid3D(/* … */);
        CallConstructor<Mysekai.LocationData>(/* … */);
        return Result();
    }

    public LocationData Get(GridPosition gridPosition)
    {
        TailCall(Sekai.Mysekai.LocationData..ctor);
    }

}
