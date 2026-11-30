// Sekai.Mysekai.TileDataFactory
namespace Sekai.Mysekai;

class TileDataFactory
{
    public static TileData Create()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x8 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.TileData.Allocate(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B8:
        UnresolvedCall();
    }

}
