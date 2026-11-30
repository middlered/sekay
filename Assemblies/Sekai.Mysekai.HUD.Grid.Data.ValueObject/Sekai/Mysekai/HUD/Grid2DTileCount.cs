// Sekai.Mysekai.HUD.Grid2DTileCount
namespace Sekai.Mysekai.HUD;

class Grid2DTileCount
{
    public Grid2DTileCount(Grid2DPosition min, Grid2DPosition max)
    {
        if (w8 == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // cmp w24, #0
        if (w8 != 0) goto B8;
        goto B7;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // cmp w24, #0
        if (w8 == 0) goto B9;
        if (w8 != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        // cmp w8, #0
        return Result();

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B8;
        goto B7;
    }

    public Grid2DTileCount(Vector2Int count)
    {
        return Result();
    }

    public Vector2Int ToVector()
    {
        return Result();
    }

    public static bool op_Equality(Grid2DTileCount a, Grid2DTileCount b)
    {
        // tst x8, #0xffff
        return Result();
    }

    public static bool op_Inequality(Grid2DTileCount a, Grid2DTileCount b)
    {
        // tst x8, #0xffff
        return Result();
    }

}
