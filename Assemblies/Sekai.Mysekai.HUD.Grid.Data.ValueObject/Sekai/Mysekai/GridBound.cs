// Sekai.Mysekai.GridBound
namespace Sekai.Mysekai;

class GridBound
{
    static GridBound()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        CallConstructor<Mysekai.GridBound>(/* … */);
        return Result();
    }

    public GridBound(GridPosition min, GridPosition max)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public GridBound(GridPosition position, Vector3Int tileCount)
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
        return Result();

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

    public GridBound(Vector3Int tileCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B6:
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B7:
        if (w8 == 0) goto B14;

    B8:
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B9:
        if (w8 == 0) goto B16;

    B10:
        return Result();

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B16:
        UnresolvedCall();
        goto B10;
    }

    public GridBound Clone()
    {
        TailCall(Sekai.Mysekai.GridBound..ctor);
    }

    public GridPosition GetCenter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        return Result();
    }

    public bool IntersectsXY(Vector2Int point)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // cmp w20, w8
        if (ArmCondition.LE) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // cmp w20, w8
        if (ArmCondition.GT) goto B3;

    B6:
        if (w8 == 0) goto B9;
        // cmp w20, w8
        if (ArmCondition.GE) goto B10;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        // cmp w20, w8
        if (ArmCondition.LT) goto B8;

    B10:
        if (w8 == 0) goto B13;
        // cmp w20, w8
        if (ArmCondition.LE) goto B14;

    B12:
        return Result();

    B13:
        UnresolvedCall();
        // cmp w20, w8
        if (ArmCondition.GT) goto B12;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        // cmp w20, w8
        return Result();
    }

    public bool IntersectsXZ(Vector2Int point)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // cmp w20, w8
        if (ArmCondition.LE) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // cmp w20, w8
        if (ArmCondition.GT) goto B3;

    B6:
        if (w8 == 0) goto B9;
        // cmp w20, w8
        if (ArmCondition.GE) goto B10;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        // cmp w20, w8
        if (ArmCondition.LT) goto B8;

    B10:
        if (w8 == 0) goto B13;
        // cmp w20, w8
        if (ArmCondition.LE) goto B14;

    B12:
        return Result();

    B13:
        UnresolvedCall();
        // cmp w20, w8
        if (ArmCondition.GT) goto B12;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        // cmp w20, w8
        return Result();
    }

    public static GridBound Merge(IEnumerable<GridBound> highlightBounds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B69:
        if (x20 == 0) goto B50;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);

    B10:
        if (x19 == 0) goto B47;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if (x19 == 0) goto B48;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x9);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        System.Math.Min(/* … */);
        System.Math.Min(/* … */);
        System.Math.Min(/* … */);
        System.Math.Max(/* … */);
        System.Math.Max(/* … */);
        System.Math.Max(/* … */);
        goto B10;

    B30:
        if (x19 == 0) goto B38;

    B31:
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);

    B38:
        if (x26 != 0) goto B51;
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        if (w8 != 0) goto B44;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        CallConstructor<Mysekai.GridBound>(/* … */);
        return Result();

    B47:
        UnresolvedCall();
        goto B49;

    B48:
        UnresolvedCall();

    B49:

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        goto B65;
        goto B65;
        goto B60;
        goto B65;
        goto B62;
        goto B65;
        goto B61;
        goto B65;

    B60:

    B61:

    B62:
        goto B65;
        goto B65;
        goto B65;

    B65:
        // cmp w1, #1
        if (ArmCondition.NE) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 != 0) goto B31;
        goto B38;

    B68:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
