// Sekai.Mysekai.TileDataFactory
namespace Sekai.Mysekai;

class TileDataFactory
{
    public static TileData Create()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B10:
        if (x8 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.TileData.Allocate(/* … */);
        return Result();

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B12:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B8:
        UnresolvedCall();
    }

}
