// Sekai.Mysekai.RoadCell.NeighbourData
namespace Sekai.Mysekai;

class RoadCell.NeighbourData
{
    public NeighbourData(TileNeighbourData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.TileNeighbourData.CanConnect(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.TileNeighbourData.CanConnect(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.TileNeighbourData.CanConnect(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.TileNeighbourData.CanConnect(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.TileNeighbourData.CanConnect(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.TileNeighbourData.CanConnect(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.TileNeighbourData.CanConnect(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.TileNeighbourData.CanConnect(/* … */);
        return Result();
    }

}
