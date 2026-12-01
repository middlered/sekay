// Sekai.Mysekai.HUD.Grid2DTileCount
namespace Sekai.Mysekai.HUD;

class Grid2DTileCount
{
    public Grid2DTileCount(Grid2DPosition min, Grid2DPosition max)
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w9 == 0) goto B16;

    B13:
        // cmp w24, #0
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B14:
        if (w8 == 0) goto B17;

    B8:
        // cmp w8, #0
        return Result();

    B15:
        UnresolvedCall();
        if (w9 != 0) goto B13;

    B16:
        UnresolvedCall();
        // cmp w24, #0
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B17:
        UnresolvedCall();
        goto B8;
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
