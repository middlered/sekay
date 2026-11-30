// Sekai.Mysekai.HUD.GridModel
namespace Sekai.Mysekai.HUD;

class GridModel
{
    static GridModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        TailCall(Unresolved);
    }

    public GridModel(GridBound roomBound)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.HUD.Grid2DModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.HUD.WallGridModel>(/* … */);
        TailCall(Unresolved);
    }

    private static void CalculateMotionConflictArea(Grid2DTileTable outputTable)
    {
        if (x0 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        goto B4;

    B3:
        // cmp x20, w8, sxtw
        if (ArmCondition.GE) goto B6;

    B4:
        // cmp w10, #0
        // ccmp w9, #0, #4, ne
        if (ArmCondition.EQ) goto B3;
        Mysekai.HUD.Grid2DTileTable.OverwriteState(/* … */);
        goto B3;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void DebugSetFill(Grid2DBound highlightBound, GridType gridType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, w8
        if (ArmCondition.GT) goto B12;
        // cmp w9, w8
        if (ArmCondition.GT) goto B12;
        // cmp w21, #1
        if (ArmCondition.NE) goto B13;

    B6:

    B7:
        CallConstructor<Mysekai.HUD.Grid2DPosition>(/* … */);
        if (x8 == 0) goto B29;
        Mysekai.ValueObjectConvertExtensions.ToGridIndex(/* … */);
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        Mysekai.HUD.Grid2DFillDataTable.SetFill(/* … */);
        // cmp w25, w24
        if (ArmCondition.NE) goto B7;
        // cmp w20, w9
        if (ArmCondition.NE) goto B6;

    B12:
        return;

    B13:
        goto B15;

    B14:
        // cmp w20, w9
        if (ArmCondition.EQ) goto B12;

    B15:
        goto B17;

    B16:
        CP.LogUtility.LogError(/* … */);
        // cmp w28, w24
        if (ArmCondition.EQ) goto B14;

    B17:
        CallConstructor<Mysekai.HUD.Grid2DPosition>(/* … */);
        if (x8 == 0) goto B29;
        Mysekai.ValueObjectConvertExtensions.ToGridIndex(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B20:
        if (w8 == 0) goto B26;

    B21:
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B22:
        if (w8 != 0) goto B16;
        goto B28;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B28:
        UnresolvedCall();
        goto B16;

    B29:
        UnresolvedCall();
    }

    private Grid2DFillDataTable GetFillData(GridType gridType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #4
        if (ArmCondition.HS) goto B6;
        if (x0 == 0) goto B23;
        Mysekai.HUD.WallGridModel.GetModel(/* … */);
        if (x0 == 0) goto B23;
        return Result();

    B6:
        if (w19 == 0) goto B18;
        // cmp w19, #1
        if (ArmCondition.NE) goto B10;
        if (x8 == 0) goto B23;
        return Result();

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B12:
        if (w8 == 0) goto B21;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);

    B18:
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B23:
        UnresolvedCall();
    }

    private static GridType GetGridType(MysekaiLayoutType layoutType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // tst w19, #6
        if (ArmCondition.EQ) goto B4;
        return Result();

    B4:
        if ((w19 & (1UL << 4)) != 0) goto B11;
        if ((w19 & (1UL << 5)) != 0) goto B12;
        if ((w19 & (1UL << 7)) != 0) goto B13;
        if ((w19 & (1UL << 6)) != 0) goto B14;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B11:
        return Result();

    B12:
        return Result();

    B13:
        return Result();

    B14:
        return Result();
    }

    public void ResetFill()
    {
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        Mysekai.HUD.Grid2DFillDataTable.ResetFill(/* … */);
        if (x8 == 0) goto B10;
        if (x19 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B6:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        Mysekai.HUD.Grid2DFillDataTable.ResetFill(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B6;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void SetFillCore(Grid2DTileTable outputTable, SiteLayoutEditor siteLayoutEditor, MysekaiLayoutType layoutType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.SiteLayoutUtility.GetInteractiveAreaBounds(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x19 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        goto B10;

    B9:
        // cmp x20, w8, sxtw
        if (ArmCondition.GE) goto B12;

    B10:
        // cmp w10, #0
        // ccmp w9, #0, #4, ne
        if (ArmCondition.EQ) goto B9;
        Mysekai.HUD.Grid2DTileTable.OverwriteState(/* … */);
        goto B9;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void SetFillCore(Grid2DTileTable tileTable, SiteLayoutEditor siteLayoutEditor, MysekaiLayoutType layoutType, IEnumerable<Grid2DBound> highlightBounds, FixtureController editFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.SiteLayoutUtility.GetInteractiveAreaBounds(/* … */);
        if (x20 == 0) goto B51;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);

    B12:
        if (x21 == 0) goto B47;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x21 == 0) goto B48;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (x19 == 0) goto B49;
        Mysekai.HUD.Grid2DTileTable.AddState(/* … */);
        goto B12;

    B29:
        if (x21 == 0) goto B37;

    B30:
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);

    B37:
        if (x20 != 0) goto B52;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        if (x19 == 0) goto B51;
        // cmp w8, #1
        if (ArmCondition.LT) goto B46;
        goto B44;

    B43:
        // cmp x20, w8, sxtw
        if (ArmCondition.GE) goto B46;

    B44:
        // cmp w10, #0
        // ccmp w9, #0, #4, ne
        if (ArmCondition.EQ) goto B43;
        Mysekai.HUD.Grid2DTileTable.OverwriteState(/* … */);
        goto B43;

    B46:
        return;

    B47:
        UnresolvedCall();
        goto B50;

    B48:
        UnresolvedCall();
        goto B50;

    B49:
        UnresolvedCall();

    B50:

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B30;
        goto B37;

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetFocus(MysekaiLayoutType layoutTypeFlags, GridBound highlightBound, IEnumerable<Grid2DBound> deadZoneBounds, IEnumerable<Grid2DBound> motionAreas, IEnumerable<Grid2DBound> motionDisableAreas, IEnumerable<Grid2DBound> motionConflictAreas, bool canPlaceFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        if (x22 != 0) goto B6;
        goto B20;

    B5:
        UnresolvedCall();
        if (x22 == 0) goto B20;

    B6:
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        goto B11;

    B8:
        Mysekai.HUD.GridModel.GetGridType(/* … */);
        Mysekai.HUD.GridModel.GetFillData(/* … */);
        if (x0 == 0) goto B19;
        Mysekai.HUD.Grid2DFillDataTable.ResetFill(/* … */);
        Mysekai.HUD.Grid2DFillDataTable.SetFill(/* … */);
        Mysekai.HUD.Grid2DFillDataTable.SetFill(/* … */);
        Mysekai.HUD.Grid2DFillDataTable.SetFill(/* … */);
        Mysekai.HUD.Grid2DFillDataTable.SetFill(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        Mysekai.HUD.Grid2DFillDataTable.SetFill(/* … */);

    B10:
        // cmp x23, x8
        if (ArmCondition.GE) goto B14;

    B11:
        if (ArmCondition.NE) goto B10;
        if (w8 != 0) goto B8;
        UnresolvedCall();
        goto B8;

    B14:
        UnresolvedCall();
        if (x0 == 0) goto B20;
        if (w8 == 0) goto B21;
        if (x19 == 0) goto B20;
        UnresolvedCall();
        if (x8 == 0) goto B20;

    B19:
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public void SetFocus(MysekaiLayoutType layoutTypeFlags, IEnumerable<GridBound> highlightBounds, IEnumerable<Grid2DBound> deadZoneBounds, IEnumerable<Grid2DBound> motionAreas, IEnumerable<Grid2DBound> motionDisableAreas, IEnumerable<Grid2DBound> motionConflictAreas, bool canPlaceFixture, out GridBound floatingGridBound)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 != 0) goto B6;
        goto B74;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 == 0) goto B74;

    B6:
        // cmp w8, #1
        if (ArmCondition.LT) goto B73;
        goto B10;

    B8:

    B9:
        // cmp x25, x8
        if (ArmCondition.GE) goto B73;

    B10:
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.HUD.GridModel.GetGridType(/* … */);
        Mysekai.HUD.GridModel.GetFillData(/* … */);
        if (x0 == 0) goto B72;
        Mysekai.HUD.Grid2DFillDataTable.ResetFill(/* … */);
        Mysekai.HUD.Grid2DFillDataTable.SetFill(/* … */);
        Mysekai.HUD.Grid2DFillDataTable.SetFill(/* … */);
        Mysekai.HUD.Grid2DFillDataTable.SetFill(/* … */);
        Mysekai.HUD.Grid2DFillDataTable.SetFill(/* … */);
        if (x21 == 0) goto B74;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        if (x0 == 0) goto B56;

    B23:
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if (x21 == 0) goto B55;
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
        CallIndirect(x9);
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        Mysekai.HUD.Grid2DFillDataTable.SetFill(/* … */);
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        System.Math.Min(/* … */);
        System.Math.Min(/* … */);
        System.Math.Max(/* … */);
        System.Math.Max(/* … */);
        if (x28 != 0) goto B23;

    B40:
        UnresolvedCall();
        goto B77;

    B41:
        if (x21 == 0) goto B49;

    B42:
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        goto B48;

    B47:

    B48:
        CallIndirect(x8);

    B49:
        if (x23 != 0) goto B75;
        CallConstructor<Mysekai.GridPosition>(/* … */);
        CallConstructor<Mysekai.GridPosition>(/* … */);
        CallConstructor<Mysekai.GridBound>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B74;
        if (w8 == 0) goto B76;
        if (x19 == 0) goto B74;
        UnresolvedCall();
        if (x8 != 0) goto B8;
        goto B74;

    B55:
        UnresolvedCall();
        goto B77;

    B56:
        goto B40;
        goto B68;
        goto B68;
        goto B66;
        goto B69;
        goto B69;
        goto B68;
        goto B68;
        goto B68;

    B66:
        goto B69;
        goto B68;

    B68:

    B69:
        // cmp w1, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B42;
        goto B49;

    B72:

    B73:
        return;

    B74:
        UnresolvedCall();

    B75:
        UnresolvedCall();

    B76:
        UnresolvedCall();

    B77:

    B78:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetFocus(SiteLayoutEditor siteLayoutEditor, IEnumerable<GridBound> highlightBounds, MysekaiLayoutType layoutTypeFlags, bool canPlaceFixture, out GridBound floatingGridBound)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B79;
        if (x0 == 0) goto B79;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.SiteLayoutUtility.GetGridBound(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x20 == 0) goto B79;
        // cmp w8, #1
        if (ArmCondition.LT) goto B74;
        goto B12;

    B11:
        // cmp x24, x8
        if (ArmCondition.GE) goto B74;

    B12:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp x24, x8
        if (ArmCondition.HS) goto B77;
        if (x27 == 0) goto B79;
        if (ArmCondition.NE) goto B11;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        Mysekai.HUD.GridModel.GetGridType(/* … */);
        Mysekai.HUD.GridModel.GetFillData(/* … */);
        if (x0 == 0) goto B76;
        Mysekai.HUD.Grid2DFillDataTable.ResetFill(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        Mysekai.SiteLayoutUtility.GetDeadZoneBounds(/* … */);
        if (x19 == 0) goto B78;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B79;
        Mysekai.HUD.GridModel.SetFillCore(/* … */);
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);

    B29:
        if (x19 == 0) goto B63;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x19 == 0) goto B64;
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x9);
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        Mysekai.HUD.GridModel.GetFillData(/* … */);
        if (x0 == 0) goto B29;
        Mysekai.HUD.Grid2DFillDataTable.SetFill(/* … */);
        goto B29;

    B46:
        if (x22 == 0) goto B54;

    B47:
        if (x9 == 0) goto B51;

    B49:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B49;

    B51:
        UnresolvedCall();
        goto B53;

    B52:

    B53:
        CallIndirect(x8);

    B54:
        if (x19 != 0) goto B80;
        // cmp w20, #0xb
        if (ArmCondition.EQ) goto B57;
        if (w20 != 0) goto B76;

    B57:
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        Mysekai.GridBound.Merge(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToGrid3D(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B79;
        if (w8 == 0) goto B77;
        if (x19 == 0) goto B79;
        UnresolvedCall();
        goto B11;

    B63:
        UnresolvedCall();
        goto B82;

    B64:
        UnresolvedCall();
        goto B82;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;

    B71:
        // cmp w1, #1
        if (ArmCondition.NE) goto B83;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B47;
        goto B54;

    B74:
        if (x8 == 0) goto B79;

    B76:
        return;

    B77:
        UnresolvedCall();

    B78:
        if (x23 != 0) goto B81;

    B79:
        UnresolvedCall();

    B80:
        UnresolvedCall();

    B81:
        Mysekai.HUD.GridModel.SetFillCore(/* … */);
        UnresolvedCall();

    B82:

    B83:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetFocus(SiteLayoutEditor siteLayoutEditor, MysekaiLayoutType layoutTypeFlags, bool canPlaceFixture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x26 != 0) goto B6;
        goto B27;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x26 == 0) goto B27;

    B6:
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        goto B10;

    B8:

    B9:
        // cmp x27, x8
        if (ArmCondition.GE) goto B28;

    B10:
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.HUD.GridModel.GetGridType(/* … */);
        Mysekai.HUD.GridModel.GetFillData(/* … */);
        if (x0 == 0) goto B28;
        Mysekai.HUD.Grid2DFillDataTable.ResetFill(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        Mysekai.SiteLayoutUtility.GetDeadZoneBounds(/* … */);
        Mysekai.HUD.GridModel.SetFillCore(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B18:
        if (w8 == 0) goto B24;

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B20:
        if (x23 != 0) goto B26;
        goto B27;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B25:
        UnresolvedCall();
        if (x23 == 0) goto B27;

    B26:
        UnresolvedCall();
        if (x8 != 0) goto B8;

    B27:
        UnresolvedCall();

    B28:
        return;
    }

    public void SetFocus(SiteLayoutEditor siteLayoutEditor, MysekaiLayoutType layoutTypeFlags, bool canPlaceFixture, FixtureController editFixture, out GridBound highlightBound)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B8;
        _ = Mysekai.FixtureController.BoundingBox;
        if (x22 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B71;
        if (w8 == 0) goto B72;
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B15;
        goto B14;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:

    B11:
        UnresolvedCall();
        if (x0 == 0) goto B71;
        if (w8 == 0) goto B72;
        if (w8 != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (x19 == 0) goto B71;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        goto B20;

    B18:
        Mysekai.SiteLayoutUtility.GetDeadZoneBounds(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        Mysekai.HUD.GridModel.SetFillCore(/* … */);
        Mysekai.HUD.Grid2DFillDataTable.SetFill(/* … */);

    B19:
        // cmp x23, x8
        if (ArmCondition.GE) goto B28;

    B20:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp x23, x8
        if (ArmCondition.HS) goto B72;
        if (x25 == 0) goto B71;
        if (ArmCondition.NE) goto B19;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        Mysekai.HUD.GridModel.GetGridType(/* … */);
        Mysekai.HUD.GridModel.GetFillData(/* … */);
        if (x0 == 0) goto B70;
        Mysekai.HUD.Grid2DFillDataTable.ResetFill(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();
        goto B18;

    B28:
        if ((w20 & (1UL << 1)) != 0) goto B36;
        if ((w20 & (1UL << 2)) != 0) goto B40;
        if (x8 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B45;

    B32:
        if (w8 == 0) goto B46;

    B33:
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B34:
        if (x23 != 0) goto B48;
        goto B71;

    B36:
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B71;
        UnresolvedCall();
        if (x8 == 0) goto B71;
        if (w8 != 0) goto B42;
        goto B49;

    B40:
        if (x23 == 0) goto B71;
        if (w8 == 0) goto B49;

    B42:
        if (x25 != 0) goto B50;
        goto B71;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B47:
        UnresolvedCall();
        if (x23 == 0) goto B71;

    B48:
        UnresolvedCall();
        if (w8 != 0) goto B42;

    B49:
        UnresolvedCall();
        if (x25 == 0) goto B71;

    B50:
        // cmp w8, #1
        if (ArmCondition.LT) goto B70;
        goto B53;

    B52:
        // cmp x19, x8
        if (ArmCondition.GE) goto B70;

    B53:
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        Mysekai.SiteLayoutUtility.GetGridType(/* … */);
        if (x0 == 0) goto B71;
        Mysekai.HUD.WallGridModel.GetModel(/* … */);
        if (ArmCondition.NE) goto B59;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B71;
        UnresolvedCall();
        goto B52;

    B59:
        if (x8 == 0) goto B65;
        if ((w8 & (1UL << 0)) == 0) goto B66;

    B61:
        if (w8 == 0) goto B67;

    B62:
        if ((w8 & (1UL << 0)) == 0) goto B68;

    B63:
        if (x23 != 0) goto B69;
        goto B71;

    B65:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B61;

    B66:
        UnresolvedCall();
        if (w8 != 0) goto B62;

    B67:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B63;

    B68:
        UnresolvedCall();
        if (x23 == 0) goto B71;

    B69:
        UnresolvedCall();
        goto B52;

    B70:
        return;

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
