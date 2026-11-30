// Sekai.Mysekai.LocationData
namespace Sekai.Mysekai;

class LocationData
{
    public LocationData(GridPosition position, Vector3 tileSize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public Vector3 get_Center()
    {
        return Result();
    }

}
