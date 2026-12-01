// Sekai.Mysekai.HUD.Grid2DBound
namespace Sekai.Mysekai.HUD;

class Grid2DBound
{
    public Grid2DBound(Grid2DPosition center, Grid2DTileCount tileCount)
    {
        return Result();
    }

    public Grid2DBound(Grid2DPosition min, Grid2DPosition max)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 == 0) goto B5;
        // cmp w24, #0
        goto B7;

    B5:
        UnresolvedCall();
        // cmp w24, #0
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        // cmp w9, #0
        return Result();
    }

    public bool IsOutSide(Grid2DPosition position)
    {
        // cmp w8, w9
        if (ArmCondition.GE) goto B2;
        return Result();

    B2:
        // cmp w9, w10
        if (ArmCondition.GE) goto B4;
        return Result();

    B4:
        // cmp w8, w10
        if (ArmCondition.LE) goto B6;
        return Result();

    B6:
        // cmp w9, w8
        return Result();
    }

    public static bool op_Equality(Grid2DBound a, Grid2DBound b)
    {
        // tst x8, #0xffffffff0000
        return Result();
    }

    public static bool op_Inequality(Grid2DBound a, Grid2DBound b)
    {
        // tst x8, #0xffffffff0000
        return Result();
    }

}
