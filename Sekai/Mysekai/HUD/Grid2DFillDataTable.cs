// Sekai.Mysekai.HUD.Grid2DFillDataTable
namespace Sekai.Mysekai.HUD;

class Grid2DFillDataTable
{
    public Grid2DFillDataTable(Grid2DBound bound)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<System.Object>(/* … */);
        CallConstructor<Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void Dispose()
    {
        if (x19 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public GridFillState GetFill(Grid2DIndex index)
    {
        Mysekai.ValueObjectConvertExtensions.ToArrayIndex(/* … */);
        if (x8 == 0) goto B3;
        // cmp w0, w9
        if (ArmCondition.HS) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    public void ResetFill()
    {
        if (w24 == 0) goto B9;
        if (w25 == 0) goto B9;

    B3:

    B4:
        CallConstructor<Mysekai.HUD.Grid2DIndex>(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToArrayIndex(/* … */);
        if (x8 == 0) goto B10;
        // cmp w0, w9
        if (ArmCondition.HS) goto B11;
        if (x26 == 0) goto B10;
        Mysekai.ValueObjectConvertExtensions.ToArrayIndex(/* … */);
        // cmp w25, w23
        if (ArmCondition.NE) goto B4;
        // cmp w20, w24
        if (ArmCondition.NE) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public void SetFill(Grid2DBound highlightBound, GridFillState state)
    {
        // cmp w21, w8
        // ccmp w27, w8, #0, le
        if (ArmCondition.LE) goto B2;

    B1:
        return;

    B2:
        goto B4;

    B3:
        // cmp w21, w9
        if (ArmCondition.EQ) goto B1;

    B4:
        goto B6;

    B5:
        // cmp w28, w24
        if (ArmCondition.EQ) goto B3;

    B6:
        // cmp w21, w9, asr #24
        // ccmp w21, w10, #0, ge
        if (ArmCondition.GT) goto B5;
        // cmp w24, w9, asr #24
        if (ArmCondition.LT) goto B5;
        // cmp w24, w8, asr #24
        if (ArmCondition.GT) goto B5;
        CallConstructor<Mysekai.HUD.Grid2DPosition>(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToGridIndex(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToArrayIndex(/* … */);
        if (x8 == 0) goto B14;
        if ((w0 & (1UL << 31)) != 0) goto B5;
        // cmp w0, w9
        if (ArmCondition.GE) goto B5;
        if (x26 == 0) goto B14;
        Mysekai.ValueObjectConvertExtensions.ToArrayIndex(/* … */);
        goto B5;

    B14:
        UnresolvedCall();
    }

    public void SetFill(Grid2DIndex index, GridFillState value)
    {
        Mysekai.ValueObjectConvertExtensions.ToArrayIndex(/* … */);
        if (x8 == 0) goto B6;
        if ((w0 & (1UL << 31)) != 0) goto B5;
        // cmp w0, w9
        if (ArmCondition.GE) goto B5;
        if (x21 == 0) goto B6;
        Mysekai.ValueObjectConvertExtensions.ToArrayIndex(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void SetFill(IEnumerable<Grid2DBound> highlightBounds, GridFillState state)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B39;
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
        if (x22 == 0) goto B36;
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
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if (x22 == 0) goto B37;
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
        CallIndirect(x8);
        Mysekai.HUD.Grid2DFillDataTable.SetFill(/* … */);
        goto B10;

    B26:
        if (x20 == 0) goto B34;

    B27:
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);

    B34:
        if (x19 != 0) goto B40;
        return;

    B36:
        UnresolvedCall();
        goto B38;

    B37:
        UnresolvedCall();

    B38:

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        goto B49;
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B27;
        goto B34;

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.HUD.Grid2DBound.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        // cmp w8, w1
        if (ArmCondition.GE) goto B8;
        TailCall(UnityEngine.Rendering.ArrayExtensions.ResizeArray<__Il2CppFullySharedGenericStructType>);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public Grid2DBound get_Bound()
    {
        return Result();
    }

    public Grid2DTileTable get_TileTable()
    {
        return Result();
    }

}
