// Sekai.Mysekai.HUD.Grid2DModel
namespace Sekai.Mysekai.HUD;

class Grid2DModel
{
    public Grid2DModel(GridType gridType, GridBound bound)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        CallConstructor<System.Object>(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.HUD.Grid2DFillDataTable>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void ResetFill()
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.HUD.Grid2DFillDataTable.ResetFill);

    B6:
        UnresolvedCall();
    }

    public bool get_CanPlaceFixture()
    {
        return Result();
    }

    public Grid2DFillDataTable get_FillDataTable()
    {
        return Result();
    }

    public GridBound get_FloatingGridBound()
    {
        if (x9 == 0) goto B5;
        if (x10 == 0) goto B4;
        if (w10 == 0) goto B6;
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public GridBound[] get_FloatingGridBounds()
    {
        return Result();
    }

    public Grid2DBound get_RoomGridBound2D()
    {
        return Result();
    }

    public GridBound get_RoomGridBound3D()
    {
        return Result();
    }

    public Grid2DTileCount get_TileCount()
    {
        return Result();
    }

    public void set_CanPlaceFixture(bool value)
    {
        return;
    }

    private void set_FillDataTable(Grid2DFillDataTable value)
    {
        TailCall(Unresolved);
    }

    public void set_FloatingGridBounds(GridBound[] value)
    {
        TailCall(Unresolved);
    }

}
