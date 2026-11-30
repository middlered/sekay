// Sekai.Mysekai.HUD.GridBoundExtensions
namespace Sekai.Mysekai.HUD;

class GridBoundExtensions
{
    public static GridPosition AddX(GridPosition pos, int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        goto B4;
    }

    public static GridPosition AddY(GridPosition pos, int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        goto B4;
    }

    public static GridPosition AddZ(GridPosition pos, int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        goto B4;
    }

    public static GridBound ExtendMax(GridBound box, Vector3Int maxExtend)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (w8 != 0) goto B7;
        goto B6;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B6:
        UnresolvedCall();
        if (w8 == 0) goto B12;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B8:
        if (w8 == 0) goto B14;

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B10:
        if (w8 == 0) goto B16;

    B11:
        TailCall(Sekai.Mysekai.GridBound..ctor);

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B16:
        UnresolvedCall();
        goto B11;
    }

    public static GridBound MoveY(GridBound box, int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (w8 != 0) goto B7;
        goto B6;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B6:
        UnresolvedCall();
        if (w8 == 0) goto B13;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B8:
        if (w8 == 0) goto B15;

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B10:
        if (w8 == 0) goto B17;

    B11:
        if (w8 != 0) goto B19;
        goto B25;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        if (w8 == 0) goto B25;

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B20:
        if (w8 == 0) goto B27;

    B21:
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B22:
        if (w8 == 0) goto B29;

    B23:
        TailCall(Sekai.Mysekai.GridBound..ctor);

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B29:
        UnresolvedCall();
        goto B23;
    }

}
