// Sekai.Mysekai.HUD.GridModel
namespace Sekai.Mysekai.HUD;

class GridModel
{
    static GridModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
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

    private IEnumerable<GridBound> CalculateHighlightGridBounds(FixtureController editFixture, GridBound highlightBound)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        if (x0 == 0) goto B5;
        System.Linq.Enumerable.Append<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B8;
        if (w8 == 0) goto B9;
        return Result();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    private static void CalculateMotionConflictArea(Grid2DTileTable outputTable)
    {
        if (x0 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        goto B12;

    B11:
        // cmp x9, w8, sxtw
        if (ArmCondition.GE) goto B14;

    B12:
        // cmp w13, #0
        // ccmp w12, #0, #4, ne
        if (ArmCondition.EQ) goto B11;
        goto B11;

    B14:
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
        if (ArmCondition.LE) goto B4;

    B12:
        return;

    B4:
        // cmp w21, #1
        if (ArmCondition.NE) goto B13;
        goto B33;

    B32:
        // cmp w20, w9
        if (ArmCondition.EQ) goto B12;

    B33:
        goto B7;

    B35:
        // cmp w25, w23
        if (ArmCondition.EQ) goto B32;

    B7:
        CallConstructor<Mysekai.HUD.Grid2DPosition>(/* … */);
        if (x8 == 0) goto B29;
        Mysekai.ValueObjectConvertExtensions.ToGridIndex(/* … */);
        if (x8 == 0) goto B29;
        if (x27 == 0) goto B29;
        Mysekai.ValueObjectConvertExtensions.ToArrayIndex(/* … */);
        if (x8 == 0) goto B29;
        if ((w0 & (1UL << 31)) != 0) goto B35;
        // cmp w0, w9
        if (ArmCondition.GE) goto B35;
        if (x27 == 0) goto B29;
        Mysekai.ValueObjectConvertExtensions.ToArrayIndex(/* … */);
        goto B35;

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
        if (ArmCondition.HS) goto B27;
        if (x0 == 0) goto B23;
        Mysekai.HUD.WallGridModel.GetModel(/* … */);
        if (x0 == 0) goto B23;
        return Result();

    B27:
        if (w1 == 0) goto B18;
        // cmp w1, #1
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
        // cmp w19, #0x3f
        if (ArmCondition.HI) goto B14;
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
        goto B16;

    B15:
        // cmp x9, w8, sxtw
        if (ArmCondition.GE) goto B12;

    B16:
        // cmp w13, #0
        // ccmp w12, #0, #4, ne
        if (ArmCondition.EQ) goto B15;
        goto B15;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void SetFillCore(Grid2DTileTable tileTable, SiteLayoutEditor siteLayoutEditor, MysekaiLayoutType layoutType, IEnumerable<Grid2DBound> highlightBounds, FixtureController editFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B67:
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
        goto B65;

    B64:
        // cmp x9, w8, sxtw
        if (ArmCondition.GE) goto B46;

    B65:
        // cmp w13, #0
        // ccmp w12, #0, #4, ne
        if (ArmCondition.EQ) goto B64;
        goto B64;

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
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B30;
        goto B37;

    B70:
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

    B10:
        // cmp x23, x8
        if (ArmCondition.GE) goto B14;

    B11:
        if (ArmCondition.NE) goto B10;
        if (w8 != 0) goto B8;
        UnresolvedCall();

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
        goto B10;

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
        if ((w8 & (1UL << 0)) == 0) goto B80;
        if (w8 == 0) goto B122;

    B121:
        if (x19 != 0) goto B6;
        goto B74;

    B80:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B121;

    B122:
        UnresolvedCall();
        if (x19 == 0) goto B74;

    B6:
        // cmp w8, #1
        if (ArmCondition.LT) goto B73;
        goto B125;

    B124:
        // cmp x10, x8
        if (ArmCondition.GE) goto B73;

    B125:
        if (ArmCondition.NE) goto B124;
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
        if (x19 == 0) goto B74;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B89;

    B20:

    B89:
        CallIndirect(x8);
        if (x0 == 0) goto B115;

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
        if ((w0 & (1UL << 0)) == 0) goto B109;
        if (x19 == 0) goto B55;
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B91;

    B36:

    B91:
        CallIndirect(x9);
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        // cmp w9, w22
        if (ArmCondition.GT) goto B93;
        // cmp w20, w8
        if (ArmCondition.LE) goto B96;

    B93:
        if (w8 != 0) goto B127;
        UnresolvedCall();

    B127:
        System.Math.Min(/* … */);
        System.Math.Min(/* … */);
        System.Math.Max(/* … */);
        System.Math.Max(/* … */);
        if (x20 != 0) goto B23;
        goto B116;

    B96:
        goto B98;

    B97:
        // cmp w24, w22
        if (ArmCondition.EQ) goto B93;

    B98:
        goto B101;

    B100:
        // cmp w28, w27
        if (ArmCondition.EQ) goto B97;

    B101:
        // cmp w24, w9, asr #24
        // ccmp w24, w10, #0, ge
        if (ArmCondition.GT) goto B100;
        // cmp w27, w9, asr #24
        if (ArmCondition.LT) goto B100;
        // cmp w27, w8, asr #24
        if (ArmCondition.GT) goto B100;
        CallConstructor<Mysekai.HUD.Grid2DPosition>(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToGridIndex(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToArrayIndex(/* … */);
        if (x8 == 0) goto B114;
        if ((w0 & (1UL << 31)) != 0) goto B100;
        // cmp w0, w9
        if (ArmCondition.GE) goto B100;
        if (x26 == 0) goto B114;
        Mysekai.ValueObjectConvertExtensions.ToArrayIndex(/* … */);
        goto B100;

    B109:
        if (x20 == 0) goto B110;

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

    B110:
        if (x19 != 0) goto B75;
        CallConstructor<Mysekai.GridPosition>(/* … */);
        CallConstructor<Mysekai.GridPosition>(/* … */);
        CallConstructor<Mysekai.GridBound>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B74;
        if (w8 == 0) goto B76;
        if (x19 == 0) goto B74;
        UnresolvedCall();
        if (x8 == 0) goto B74;
        goto B124;

    B114:
        UnresolvedCall();
        goto B138;

    B55:
        UnresolvedCall();
        goto B138;

    B115:

    B116:
        UnresolvedCall();
        goto B138;
        goto B65;
        goto B60;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;

    B60:
        goto B69;
        goto B69;
        goto B69;
        goto B69;

    B65:

    B69:
        // cmp w1, #1
        if (ArmCondition.NE) goto B139;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B42;
        goto B110;

    B72:

    B73:
        return;

    B74:
        UnresolvedCall();

    B75:
        UnresolvedCall();

    B76:
        UnresolvedCall();

    B138:

    B139:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetFocus(SiteLayoutEditor siteLayoutEditor, IEnumerable<GridBound> highlightBounds, MysekaiLayoutType layoutTypeFlags, bool canPlaceFixture, out GridBound floatingGridBound)
    {
        if ((w8 & (1UL << 0)) != 0) goto B85;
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

    B85:
        if (x1 == 0) goto B79;
        if (x0 == 0) goto B79;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w9 != 0) goto B129;
        UnresolvedCall();

    B129:
        Mysekai.SiteLayoutUtility.GetGridBound(/* … */);
        if (w8 != 0) goto B88;
        UnresolvedCall();

    B88:
        if (x19 == 0) goto B79;
        // cmp w8, #1
        if (ArmCondition.LT) goto B126;
        goto B132;

    B131:
        // cmp x9, x8
        if (ArmCondition.GE) goto B126;

    B132:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp x9, x8
        if (ArmCondition.HS) goto B77;
        if (x23 == 0) goto B79;
        if (ArmCondition.NE) goto B131;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        Mysekai.HUD.GridModel.GetGridType(/* … */);
        Mysekai.HUD.GridModel.GetFillData(/* … */);
        if (x0 == 0) goto B76;
        Mysekai.HUD.Grid2DFillDataTable.ResetFill(/* … */);
        if (w8 != 0) goto B95;
        UnresolvedCall();

    B95:
        Mysekai.SiteLayoutUtility.GetDeadZoneBounds(/* … */);
        if (x22 == 0) goto B127;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B79;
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
        if ((w0 & (1UL << 0)) == 0) goto B114;
        if (x19 == 0) goto B64;
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B100;

    B43:

    B100:
        CallIndirect(x9);
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        Mysekai.HUD.GridModel.GetFillData(/* … */);
        if (x0 == 0) goto B29;
        // cmp w19, w23
        // ccmp w27, w8, #0, le
        if (ArmCondition.GT) goto B29;
        goto B104;

    B103:
        // cmp w19, w23
        if (ArmCondition.EQ) goto B29;

    B104:
        goto B106;

    B105:
        // cmp w26, w21
        if (ArmCondition.EQ) goto B103;

    B106:
        // cmp w19, w9, asr #24
        // ccmp w19, w10, #0, ge
        if (ArmCondition.GT) goto B105;
        // cmp w21, w9, asr #24
        if (ArmCondition.LT) goto B105;
        // cmp w21, w8, asr #24
        if (ArmCondition.GT) goto B105;
        CallConstructor<Mysekai.HUD.Grid2DPosition>(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToGridIndex(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToArrayIndex(/* … */);
        if (x8 == 0) goto B121;
        if ((w0 & (1UL << 31)) != 0) goto B105;
        // cmp w0, w9
        if (ArmCondition.GE) goto B105;
        if (x25 == 0) goto B121;
        Mysekai.ValueObjectConvertExtensions.ToArrayIndex(/* … */);
        goto B105;

    B114:
        if (x20 == 0) goto B54;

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
        // cmp w21, #0xb
        if (ArmCondition.EQ) goto B57;
        if (w21 != 0) goto B76;

    B57:
        if (w8 != 0) goto B117;
        UnresolvedCall();

    B117:
        Mysekai.GridBound.Merge(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToGrid3D(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B79;
        if (w8 == 0) goto B77;
        if (x19 == 0) goto B79;
        UnresolvedCall();
        goto B131;

    B121:
        UnresolvedCall();
        goto B139;

    B63:
        UnresolvedCall();
        goto B139;

    B64:
        UnresolvedCall();
        goto B139;
        goto B124;
        goto B124;
        goto B124;
        goto B137;
        goto B124;
        goto B124;
        goto B124;

    B137:

    B124:
        // cmp w1, #1
        if (ArmCondition.NE) goto B140;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B47;
        goto B54;

    B126:
        if (x8 == 0) goto B79;

    B76:
        return;

    B77:
        UnresolvedCall();

    B127:
        if (x8 != 0) goto B81;

    B79:
        UnresolvedCall();

    B80:
        UnresolvedCall();

    B81:
        Mysekai.HUD.GridModel.SetFillCore(/* … */);
        UnresolvedCall();

    B139:

    B140:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetFocus(SiteLayoutEditor siteLayoutEditor, MysekaiLayoutType layoutTypeFlags, bool canPlaceFixture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B36;
        if (w8 == 0) goto B37;

    B35:
        if (x26 != 0) goto B6;
        goto B27;

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B37:
        UnresolvedCall();
        if (x26 == 0) goto B27;

    B6:
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        goto B10;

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
        if (x23 != 0) goto B38;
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

    B38:
        UnresolvedCall();
        if (x8 == 0) goto B27;
        goto B9;

    B28:
        return;

    B27:
        UnresolvedCall();
    }

    public void SetFocus(SiteLayoutEditor siteLayoutEditor, MysekaiLayoutType layoutTypeFlags, bool canPlaceFixture, FixtureController editFixture, out GridBound highlightBound)
    {
        if ((w8 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();
        UnresolvedCall();

    B74:
        if (x22 == 0) goto B8;
        _ = Mysekai.FixtureController.BoundingBox;
        goto B77;

    B8:
        if (w8 != 0) goto B76;
        UnresolvedCall();

    B76:

    B77:
        Mysekai.HUD.GridModel.CalculateHighlightGridBounds(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B48;
        if (w8 == 0) goto B84;

    B78:
        if (x26 == 0) goto B24;

    B16:
        // cmp w8, #1
        if (ArmCondition.LT) goto B83;
        goto B81;

    B80:
        // cmp x27, w8, sxtw
        if (ArmCondition.GE) goto B83;

    B81:
        if (ArmCondition.NE) goto B80;
        Mysekai.HUD.GridModel.UpdateFillDataForLayout(/* … */);
        goto B80;

    B83:
        Mysekai.HUD.GridModel.UpdateFloorGridModel(/* … */);
        Mysekai.HUD.GridModel.UpdateWallGridModels(/* … */);
        return;

    B48:
        UnresolvedCall();
        if (w8 != 0) goto B78;

    B84:
        UnresolvedCall();
        if (x26 != 0) goto B16;

    B24:
        UnresolvedCall();
    }

    private bool ShouldSetFloatingGridBounds(FixtureController editFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B18;
        _ = Mysekai.FixtureController.FixtureId;
        if (w9 == 0) goto B16;
        Mysekai.MysekaiFixtureUtility.IsCustomFixture(/* … */);
        if (w0 == 0) goto B18;
        goto B7;

    B16:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsCustomFixture(/* … */);
        if (w0 == 0) goto B18;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B12;
        if (x20 == 0) goto B12;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B18;
        // cmp w8, #3
        return Result();

    B18:
        return Result();

    B12:
        UnresolvedCall();
    }

    private void UpdateFillDataForAllLayouts(SiteLayoutEditor siteLayoutEditor, MysekaiLayoutType layoutTypeFlags, IEnumerable<GridBound> highlightGridBounds, FixtureController editFixture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B2:
        if (x24 == 0) goto B11;

    B3:
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        goto B6;

    B5:
        // cmp x25, w8, sxtw
        if (ArmCondition.GE) goto B8;

    B6:
        if (ArmCondition.NE) goto B5;
        Mysekai.HUD.GridModel.UpdateFillDataForLayout(/* … */);
        goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        if (x24 != 0) goto B3;

    B11:
        UnresolvedCall();
    }

    private void UpdateFillDataForLayout(SiteLayoutEditor siteLayoutEditor, MysekaiLayoutType layoutType, IEnumerable<GridBound> highlightGridBounds, FixtureController editFixture)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B10;
        if (w8 == 0) goto B8;
        Mysekai.HUD.GridModel.GetGridType(/* … */);
        Mysekai.HUD.GridModel.GetFillData(/* … */);
        if (x0 == 0) goto B9;

    B5:
        Mysekai.HUD.Grid2DFillDataTable.ResetFill(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.SiteLayoutUtility.GetDeadZoneBounds(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        Mysekai.HUD.GridModel.SetFillCore(/* … */);
        TailCall(Sekai.Mysekai.HUD.Grid2DFillDataTable.SetFill);

    B8:
        UnresolvedCall();
        Mysekai.HUD.GridModel.GetGridType(/* … */);
        Mysekai.HUD.GridModel.GetFillData(/* … */);
        if (x0 != 0) goto B5;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void UpdateFloorGridModel(MysekaiLayoutType layoutTypeFlags, bool canPlaceFixture, FixtureController editFixture, GridBound[] highlightGridBoundsArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w23 & (1UL << 1)) != 0) goto B10;
        if ((w23 & (1UL << 2)) != 0) goto B13;
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B6:
        if (w8 == 0) goto B23;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B8:
        if (x20 != 0) goto B25;
        goto B33;

    B10:
        Mysekai.HUD.GridModel.ShouldSetFloatingGridBounds(/* … */);
        if (w0 == 0) goto B15;
        if (x21 != 0) goto B37;
        goto B33;

    B13:
        if (x20 == 0) goto B33;
        return;

    B15:
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B17:
        if (w8 == 0) goto B28;

    B18:
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B19:
        if (x21 != 0) goto B36;
        goto B33;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B24:
        UnresolvedCall();
        if (x20 == 0) goto B33;

    B25:
        TailCall(Unresolved);

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B29:
        UnresolvedCall();
        if (x21 == 0) goto B33;

    B36:

    B37:
        UnresolvedCall();
        if (x8 == 0) goto B33;
        return;

    B33:
        UnresolvedCall();
    }

    private void UpdateWallGridModels(MysekaiLayoutType layoutTypeFlags, bool canPlaceFixture, GridBound[] highlightGridBoundsArray)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x25 != 0) goto B6;
        goto B27;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x25 == 0) goto B27;

    B6:
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;
        goto B9;

    B8:
        // cmp x26, x8
        if (ArmCondition.GE) goto B26;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.SiteLayoutUtility.GetGridType(/* … */);
        if (x0 == 0) goto B27;
        Mysekai.HUD.WallGridModel.GetModel(/* … */);
        if (ArmCondition.NE) goto B15;
        if (x23 == 0) goto B27;
        UnresolvedCall();
        goto B8;

    B15:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B17:
        if (w8 == 0) goto B23;

    B18:
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B19:
        if (x23 != 0) goto B25;
        goto B27;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B24:
        UnresolvedCall();
        if (x23 == 0) goto B27;

    B25:
        UnresolvedCall();
        goto B8;

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
