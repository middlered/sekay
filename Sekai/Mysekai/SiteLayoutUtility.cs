// Sekai.Mysekai.SiteLayoutUtility
namespace Sekai.Mysekai;

class SiteLayoutUtility
{
    static SiteLayoutUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    private static void AddInteractiveAreaStatesToTable(Grid2DTileTable outputTable, SiteLayoutEditor owner, IEnumerable<Grid2DBound> highlightBounds, MysekaiLayoutType layoutType, FixtureController editFixture, FixtureController fixture, List<GridBound> gridBounds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B48;
        if (x25 == 0) goto B101;
        Mysekai.SiteLayoutEditor.HasBoundBoxListOtherFixture(/* … */);
        if (w0 == 0) goto B32;
        if (x27 == 0) goto B101;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B15;

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        Mysekai.HUD.Grid2DTileTable.AddState(/* … */);
        goto B8;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B47;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        UnresolvedCall();
        goto B76;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x25 != 0) goto B77;

    B32:
        if (x24 == 0) goto B36;
        _ = Mysekai.FixtureController.UId;
        if (x22 == 0) goto B101;
        _ = Mysekai.FixtureController.UId;
        if (w8 == 0) goto B49;
        Mysekai.MysekaiUniqueID.op_Inequality(/* … */);
        if (w0 != 0) goto B50;

    B36:
        if (x27 == 0) goto B101;

    B37:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B46;

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        Mysekai.HUD.Grid2DTileTable.AddState(/* … */);
        goto B39;

    B46:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B69;

    B47:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B48:
        return;

    B49:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Inequality(/* … */);
        if (w0 == 0) goto B36;

    B50:
        if (x27 == 0) goto B101;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B52:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if ((w9 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B57;
        goto B58;

    B56:
        if ((w9 & (1UL << 0)) != 0) goto B58;

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        _ = Mysekai.FixtureController.BoundingBox;
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        Mysekai.SiteLayoutUtility.IsOverlappingBounds(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B64;
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        Mysekai.SiteLayoutUtility.IsOverlappingBounds(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B66;

    B64:
        if (x20 == 0) goto B68;
        Mysekai.HUD.Grid2DTileTable.AddState(/* … */);
        goto B52;

    B66:
        if (x20 == 0) goto B71;
        Mysekai.HUD.Grid2DTileTable.AddState(/* … */);
        goto B52;

    B68:
        UnresolvedCall();
        goto B76;

    B69:
        if ((w9 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();
        goto B73;

    B71:
        UnresolvedCall();
        goto B76;

    B72:

    B73:
        if ((w9 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        UnresolvedCall();

    B76:

    B77:
        UnresolvedCall();

    B78:
        UnresolvedCall();
        goto B108;
        goto B104;
        goto B104;
        goto B98;
        goto B98;
        goto B104;
        goto B104;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B104;
        goto B104;
        goto B104;

    B98:
        // cmp w1, #1
        if (ArmCondition.NE) goto B103;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B102;
        if (x27 != 0) goto B37;

    B101:
        UnresolvedCall();

    B102:
        UnresolvedCall();

    B103:
        UnresolvedCall();
        goto B108;

    B104:
        // cmp w1, #1
        if (ArmCondition.NE) goto B107;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B48;
        UnresolvedCall();

    B107:
        UnresolvedCall();

    B108:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void AddInteractiveAreaStatesToTable(Grid2DTileTable outputTable, SiteLayoutEditor owner, MysekaiLayoutType layoutType, FixtureController fixture, List<GridBound> boundList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B43;
        Mysekai.SiteLayoutEditor.HasBoundBoxListOtherFixture(/* … */);
        if (w0 == 0) goto B30;
        if (x21 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B14;

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        Mysekai.HUD.Grid2DTileTable.AddState(/* … */);
        goto B7;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B41;
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        UnresolvedCall();
        goto B50;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B51;

    B30:
        if (x21 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B40;

    B33:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if ((w9 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        Mysekai.HUD.Grid2DTileTable.AddState(/* … */);
        goto B33;

    B40:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B44;

    B41:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B42:
        return;

    B43:
        UnresolvedCall();

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        goto B47;

    B46:

    B47:
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        UnresolvedCall();

    B50:

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
        goto B64;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;

    B60:
        // cmp w1, #1
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B42;
        UnresolvedCall();

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static GridPosition AdjustRotatePosition(GridPosition tilePos, Vector3Int size, Direction direction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w22, w21
        // cmp w20, #3
        if (ArmCondition.EQ) goto B8;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w20, #1
        if (ArmCondition.NE) goto B15;
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        goto B14;

    B8:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        goto B14;

    B11:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:

    B14:
        Mysekai.GridPosition.op_Addition(/* … */);

    B15:
        return Result();
    }

    public static IEnumerable<Grid2DBound> CalculateOverlappingBounds(IEnumerable<Grid2DBound> boundsA, IEnumerable<Grid2DBound> boundsB)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B87;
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
        if (x0 == 0) goto B82;

    B11:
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
        if ((w0 & (1UL << 0)) == 0) goto B99;
        if (x23 == 0) goto B83;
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
        if (x20 == 0) goto B84;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if (x0 == 0) goto B55;
        goto B35;

    B34:
        if (x23 == 0) goto B55;

    B35:
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B72;
        if (x23 == 0) goto B56;
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        goto B49;

    B48:

    B49:
        CallIndirect(x8);
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        System.Math.Max(/* … */);
        System.Math.Max(/* … */);
        CallConstructor<Mysekai.HUD.Grid2DPosition>(/* … */);
        System.Math.Min(/* … */);
        System.Math.Min(/* … */);
        CallConstructor<Mysekai.HUD.Grid2DPosition>(/* … */);
        // cmp w8, w9
        if (ArmCondition.GT) goto B34;
        // cmp w8, w9
        if (ArmCondition.GT) goto B34;
        CallConstructor<Mysekai.HUD.Grid2DBound>(/* … */);
        if (x0 == 0) goto B57;
        UnresolvedCall();
        goto B34;

    B55:
        UnresolvedCall();
        goto B86;

    B56:
        UnresolvedCall();
        goto B86;

    B57:
        UnresolvedCall();
        goto B86;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;

    B70:
        // cmp w24, #1
        if (ArmCondition.NE) goto B88;
        UnresolvedCall();
        UnresolvedCall();

    B72:
        if (x23 == 0) goto B80;
        if (x9 == 0) goto B77;

    B75:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B78;
        if (ArmCondition.NE) goto B75;

    B77:
        UnresolvedCall();
        goto B79;

    B78:

    B79:
        CallIndirect(x8);

    B80:
        if (x0 != 0) goto B85;
        if (x23 != 0) goto B11;

    B82:
        UnresolvedCall();
        goto B86;

    B83:
        UnresolvedCall();
        goto B86;

    B84:
        UnresolvedCall();
        goto B86;

    B85:
        UnresolvedCall();

    B86:

    B87:
        UnresolvedCall();

    B88:
        UnresolvedCall();
        goto B97;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;

    B96:

    B97:
        // cmp w24, #1
        if (ArmCondition.NE) goto B110;
        UnresolvedCall();
        UnresolvedCall();

    B99:
        if (x20 == 0) goto B107;
        if (x9 == 0) goto B104;

    B102:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B105;
        if (ArmCondition.NE) goto B102;

    B104:
        UnresolvedCall();
        goto B106;

    B105:

    B106:
        CallIndirect(x8);

    B107:
        if (x0 != 0) goto B109;
        return Result();

    B109:
        UnresolvedCall();

    B110:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static GridPosition CalculateRotateRightPosition(GridPosition tilePos, GridPosition centerPos, GridPosition size)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.GridPosition.op_Subtraction(/* … */);
        // cmp w8, w9
        CallConstructor<Mysekai.GridPosition>(/* … */);
        return Result();
    }

    public static GridPosition CalculateRotatedPosition(GridPosition tilePos, GridPosition centerPos, Direction direction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.GridPosition.op_Subtraction(/* … */);
        // cmp w22, #3
        if (ArmCondition.EQ) goto B10;
        // cmp w22, #2
        if (ArmCondition.EQ) goto B13;
        // cmp w22, #1
        if (ArmCondition.NE) goto B16;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        goto B19;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        goto B19;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        goto B19;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:

    B19:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        Mysekai.GridPosition.op_Addition(/* … */);
        return Result();
    }

    public static GridPosition CalculateRotatedPosition(GridPosition tilePos, GridPosition centerPos, GridPosition size, Direction direction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.GridPosition.op_Subtraction(/* … */);
        // cmp w8, w9
        // cmp w22, #3
        if (ArmCondition.EQ) goto B10;
        // cmp w22, #2
        if (ArmCondition.EQ) goto B13;
        // cmp w22, #1
        if (ArmCondition.NE) goto B16;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        goto B19;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        goto B19;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        goto B19;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:

    B19:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        Mysekai.GridPosition.op_Addition(/* … */);
        return Result();
    }

    private static bool CanPutFloor(MysekaiLayoutType layoutType, FixtureController fixture, SiteLayoutEditor editor, GridPosition target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B15;
        if (x0 == 0) goto B15;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 == 0) goto B7;
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B10;

    B7:
        UnresolvedCall();
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B8:
        if (w8 == 0) goto B11;
        Mysekai.SiteLayoutUtility.IsExistsObj(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B10:
        return Result();

    B11:
        UnresolvedCall();
        Mysekai.SiteLayoutUtility.IsExistsObj(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.SiteLayoutUtility.IsExistsJointObject(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    public static bool CanPutFloor(MysekaiLayoutType layoutType, FixtureController fixture, SiteLayoutEditor editor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B40;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 == 0) goto B8;
        Mysekai.MysekaiFixtureUtility.IsPlant(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Sekai.Mysekai.SiteLayoutUtility.CanPutFloorCasePlant);

    B8:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsPlant(/* … */);
        if (w0 != 0) goto B5;

    B9:
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.MysekaiFixtureUtility.IsRug(/* … */);
        if (w8 == 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(Sekai.Mysekai.SiteLayoutUtility.CanPutFloorCaseRug);

    B15:
        if (w9 == 0) goto B18;
        Mysekai.SiteLayoutUtility.CanPutFloorGridSize(/* … */);
        if (w0 != 0) goto B19;
        goto B26;

    B18:
        UnresolvedCall();
        Mysekai.SiteLayoutUtility.CanPutFloorGridSize(/* … */);
        if (w0 == 0) goto B26;

    B19:
        if (w8 == 0) goto B25;
        Mysekai.SiteLayoutUtility.CanPutFloorAddUsingBoundList(/* … */);
        if (w0 == 0) goto B26;

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        Mysekai.SiteLayoutUtility.GetStackedFixtures(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;

    B24:
        goto B27;

    B25:
        UnresolvedCall();
        Mysekai.SiteLayoutUtility.CanPutFloorAddUsingBoundList(/* … */);
        if (w0 != 0) goto B21;

    B26:

    B27:
        return Result();

    B28:
        if (x21 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B35;
        goto B36;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        Mysekai.SiteLayoutUtility.CanPutStackedFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B27;

    B40:
        UnresolvedCall();
        goto B43;
        goto B43;
        goto B43;

    B43:
        // cmp w1, #1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B24;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool CanPutFloorAddUsingBoundList(MysekaiLayoutType layoutType, FixtureController fixture, SiteLayoutEditor editor)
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

    B2:
        if (x20 == 0) goto B61;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B61;
        if (x19 == 0) goto B61;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x22 == 0) goto B61;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w9 == 0) goto B13;
        if (w8 == 0) goto B14;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = Mysekai.TileData.UId;
        goto B15;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B14:

    B15:
        _ = Mysekai.FixtureController.UId;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        Mysekai.MysekaiUniqueID.op_Inequality(/* … */);
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 == 0) goto B20;
        Mysekai.MysekaiFixtureUtility.IsPutTarget(/* … */);
        if (w0 != 0) goto B21;
        goto B29;

    B20:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsPutTarget(/* … */);
        if (w0 == 0) goto B29;

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = Mysekai.TileData.FixtureId;
        // cmn w0, #1
        if (ArmCondition.EQ) goto B29;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = Mysekai.TileData.FixtureId;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        Mysekai.MysekaiFixtureUtility.IsPutBase(/* … */);

    B29:
        if (x23 == 0) goto B60;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B31:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B59;
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        if (w8 == 0) goto B44;
        // cmp w23, #0
        if (w8 != 0) goto B47;
        goto B46;

    B44:
        UnresolvedCall();
        // cmp w23, #0
        if (w8 == 0) goto B57;
        if (w8 != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        // cmp w27, #0
        // cmp w9, w25
        // cmp w28, w26

    B48:

    B49:
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        Mysekai.SiteLayoutUtility.CanPutFloor(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B59;
        if (ArmCondition.NE) goto B49;
        // cmp w23, w9
        if (ArmCondition.NE) goto B48;
        goto B31;

    B57:
        UnresolvedCall();
        if (w8 != 0) goto B47;
        goto B46;

    B59:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B60:
        return Result();

    B61:
        UnresolvedCall();
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B71;
        goto B60;

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool CanPutFloorCasePlant(FixtureController fixture, SiteLayoutEditor editor)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        Mysekai.SiteLayoutUtility.CanPutFloorGridSize(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        Mysekai.SiteLayoutUtility.CanPutFloorAddUsingBoundList(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return Result();

    B18:
        UnresolvedCall();
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B26;
        goto B17;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool CanPutFloorCaseRug(FixtureController fixture, SiteLayoutEditor editor)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B65;
        _ = Mysekai.FixtureController.BoundingBox;
        _ = Mysekai.FixtureController.CurrentGridSize;
        // cmp w0, #1
        if (ArmCondition.LT) goto B62;
        // cmp w1, #1
        if (ArmCondition.LT) goto B62;

    B7:

    B8:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B36;
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x19 == 0) goto B39;
        if (x0 == 0) goto B40;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B63;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        Mysekai.SiteLayoutUtility.IsExistsObj(/* … */);
        if (w0 == 0) goto B9;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        _ = Mysekai.TileData.FixtureId;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        Mysekai.MysekaiFixtureUtility.IsRug(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B63;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        _ = Mysekai.TileData.FixtureId;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        Mysekai.MysekaiFixtureUtility.IsPlant(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        goto B63;

    B36:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B37:
        // cmp w27, w1
        if (ArmCondition.NE) goto B8;
        goto B60;

    B39:
        UnresolvedCall();
        goto B66;

    B40:
        UnresolvedCall();
        goto B66;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B57;
        goto B56;
        goto B56;
        goto B56;
        goto B56;

    B56:

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B37;
        goto B67;

    B60:
        // cmp w24, w0
        if (ArmCondition.NE) goto B7;
        goto B64;

    B62:
        goto B64;

    B63:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B64:
        return Result();

    B65:
        UnresolvedCall();

    B66:

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool CanPutFloorGridSize(MysekaiLayoutType layoutType, FixtureController fixture, SiteLayoutEditor editor)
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

    B2:
        if (x20 == 0) goto B84;
        _ = Mysekai.FixtureController.BoundingBox;
        _ = Mysekai.FixtureController.CurrentGridSize;
        if (x27 == 0) goto B84;
        if (x0 == 0) goto B84;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w8 == 0) goto B82;
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        if (w8 == 0) goto B83;

    B7:
        Mysekai.SiteLayoutUtility.GetUnavailableZone(/* … */);
        // cmp w23, #1
        if (ArmCondition.LT) goto B79;
        // cmp w8, #1
        if (ArmCondition.LT) goto B79;

    B10:
        goto B12;

    B11:
        // cmp w23, w8
        if (ArmCondition.EQ) goto B77;

    B12:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        Mysekai.SiteLayoutUtility.CanPutFloor(/* … */);
        if (w0 == 0) goto B80;
        if (w8 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.GE) goto B21;
        goto B24;

    B20:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        Mysekai.SiteLayoutUtility.CanPutOnBaseFixture(/* … */);
        if (w0 == 0) goto B80;

    B24:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x21 == 0) goto B84;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);

    B33:
        if (x21 == 0) goto B66;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x8);
        if (w0 == 0) goto B55;
        if (x21 == 0) goto B67;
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
        CallIndirect(x9);
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        Mysekai.GridBound.IntersectsXZ(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if (x21 != 0) goto B56;
        goto B63;

    B55:
        if (x21 == 0) goto B63;

    B56:
        if (x9 == 0) goto B60;

    B58:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B61;
        if (ArmCondition.NE) goto B58;

    B60:
        UnresolvedCall();
        goto B62;

    B61:

    B62:
        CallIndirect(x8);

    B63:
        if (x25 != 0) goto B85;
        // cmp w8, #8
        if (ArmCondition.EQ) goto B11;
        goto B80;

    B66:
        UnresolvedCall();
        goto B86;

    B67:
        UnresolvedCall();
        goto B86;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B56;
        goto B63;

    B77:
        // cmp w8, w23
        if (ArmCondition.NE) goto B10;
        goto B81;

    B79:
        goto B81;

    B80:

    B81:
        return Result();

    B82:
        UnresolvedCall();
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        if (w8 != 0) goto B7;

    B83:
        UnresolvedCall();
        goto B7;

    B84:
        UnresolvedCall();

    B85:
        UnresolvedCall();

    B86:

    B87:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool CanPutOnBaseFixture(MysekaiLayoutType layoutType, FixtureController fixture, GridPosition target, SiteLayoutEditor editor, ref FixtureController otherBaseFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.SiteLayoutUtility.ValidateBasicPlacementConditions(/* … */);
        if (w0 == 0) goto B20;
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.GridPosition.op_Subtraction(/* … */);
        if (x19 == 0) goto B27;
        if (x8 == 0) goto B27;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 == 0) goto B12;
        // tst x24, #0xff
        if (ArmCondition.NE) goto B13;
        goto B21;

    B12:
        UnresolvedCall();
        // tst x24, #0xff
        if (ArmCondition.EQ) goto B21;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = Mysekai.TileData.UId;
        if (x24 == 0) goto B27;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B21;
        if (w8 == 0) goto B25;

    B18:
        Mysekai.SiteLayoutUtility.ValidateBaseFixtureConsistency(/* … */);
        if (w8 == 0) goto B26;

    B19:
        Mysekai.SiteLayoutUtility.ValidateStackingAndSpace(/* … */);

    B20:
        return Result();

    B21:
        if (w8 == 0) goto B24;
        if (w8 != 0) goto B18;
        goto B25;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B25:
        UnresolvedCall();
        Mysekai.SiteLayoutUtility.ValidateBaseFixtureConsistency(/* … */);
        if (w8 != 0) goto B19;

    B26:
        UnresolvedCall();
        goto B19;

    B27:
        UnresolvedCall();
    }

    private static bool CanPutStackedFixture(MysekaiLayoutType layoutType, FixtureController fixture, SiteLayoutEditor editor, List<FixtureController> ignoreList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B34;
        _ = Mysekai.FixtureController.BoundingBox;
        _ = Mysekai.FixtureController.CurrentGridSize;
        if (x20 == 0) goto B34;
        _ = Mysekai.FixtureController.BoundingBox;
        if (x23 == 0) goto B34;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 == 0) goto B8;
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B9;

    B8:
        UnresolvedCall();
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B9:
        goto B33;

    B10:
        // cmp w19, #1
        if (ArmCondition.LT) goto B32;
        // cmp w24, #1
        if (ArmCondition.LT) goto B32;

    B13:
        goto B16;

    B14:
        Mysekai.SiteLayoutUtility.IsIgnoreTarget(/* … */);
        if (w0 == 0) goto B33;

    B15:
        // cmp w24, w23
        if (ArmCondition.EQ) goto B30;

    B16:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x0 == 0) goto B34;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (w8 == 0) goto B25;
        Mysekai.SiteLayoutUtility.IsExistsObj(/* … */);
        if (w0 == 0) goto B15;
        goto B26;

    B25:
        UnresolvedCall();
        Mysekai.SiteLayoutUtility.IsExistsObj(/* … */);
        if (w0 == 0) goto B15;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        _ = Mysekai.TileData.UId;
        if (w8 != 0) goto B14;
        UnresolvedCall();
        goto B14;

    B30:
        // cmp w25, w8
        if (ArmCondition.NE) goto B13;
        goto B33;

    B32:

    B33:
        return Result();

    B34:
        UnresolvedCall();
    }

    public static bool CanPutWall(MysekaiLayoutType layoutType, FixtureController fixture, SiteLayoutEditor editor)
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
        if (x25 == 0) goto B89;
        _ = Mysekai.FixtureController.Center;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.FieldUtility.ConvertPositionToWallPosition(/* … */);
        _ = Mysekai.FixtureController.GridSizeOrigin;
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureLayoutData>(/* … */);
        if (x19 == 0) goto B89;
        Mysekai.FixtureLayoutData.ConvertToWallLayout(/* … */);
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        _ = Mysekai.FixtureController.GridSizeOrigin;
        if (x28 == 0) goto B89;
        if (x0 == 0) goto B89;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w8 == 0) goto B85;
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        if (w8 == 0) goto B86;

    B12:
        Mysekai.SiteLayoutUtility.GetUnavailableZone(/* … */);
        // cmp w21, #1
        if (ArmCondition.LT) goto B88;
        // cmp w24, #1
        if (ArmCondition.LT) goto B88;
        // cmp w9, #1
        if (ArmCondition.LT) goto B88;

    B16:

    B17:
        goto B19;

    B18:
        // cmp w22, w8
        if (ArmCondition.EQ) goto B82;

    B19:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x0 == 0) goto B89;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B87;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        Mysekai.SiteLayoutUtility.IsExistsObj(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B87;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if (x19 == 0) goto B89;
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
        if (x19 == 0) goto B71;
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
        CallIndirect(x8);
        if (w0 == 0) goto B59;
        if (x19 == 0) goto B72;
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B51:

    B52:
        CallIndirect(x9);
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        Mysekai.GridBound.IntersectsXY(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if (x19 != 0) goto B60;
        goto B67;

    B59:
        if (x19 == 0) goto B67;

    B60:
        if (x9 == 0) goto B64;

    B62:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B65;
        if (ArmCondition.NE) goto B62;

    B64:
        UnresolvedCall();
        goto B66;

    B65:

    B66:
        CallIndirect(x8);

    B67:
        if (x25 != 0) goto B90;
        // cmp w28, #0xa
        if (ArmCondition.EQ) goto B18;
        if (w28 == 0) goto B18;
        goto B87;

    B71:
        UnresolvedCall();
        goto B91;

    B72:
        UnresolvedCall();
        goto B91;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;

    B79:
        // cmp w1, #1
        if (ArmCondition.NE) goto B92;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 != 0) goto B60;
        goto B67;

    B82:
        // cmp w9, w8
        if (ArmCondition.NE) goto B17;
        // cmp w9, w8
        if (ArmCondition.NE) goto B16;
        goto B88;

    B85:
        UnresolvedCall();
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        if (w8 != 0) goto B12;

    B86:
        UnresolvedCall();
        goto B12;

    B87:

    B88:
        return Result();

    B89:
        UnresolvedCall();

    B90:
        UnresolvedCall();

    B91:

    B92:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool CanSaveJointObject(MysekaiLayoutType layoutType, FixtureController fixture, SiteLayoutEditor editor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (x21 == 0) goto B8;
        _ = Mysekai.FixtureController.Center;
        if (x21 == 0) goto B15;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 == 0) goto B9;
        _ = Mysekai.TileData.IsNullOrEmpty;
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B7:

    B8:
        return Result();

    B9:
        UnresolvedCall();
        _ = Mysekai.TileData.IsNullOrEmpty;
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = Mysekai.TileData.UId;
        _ = Mysekai.FixtureController.UId;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.MysekaiUniqueID.op_Inequality(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    private static bool CanStack(GridPosition grid, FixtureController baseFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B28;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 == 0) goto B6;
        Mysekai.MysekaiFixtureUtility.IsPutBase(/* … */);
        if (w0 != 0) goto B7;
        goto B8;

    B6:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsPutBase(/* … */);
        if (w0 == 0) goto B8;

    B7:
        _ = Mysekai.FixtureController.StackEnableData;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B8:
        goto B27;

    B9:
        if (x20 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B13;

    B11:
        if (w8 == 0) goto B23;

    B12:
        // cmp w8, w21
        if (ArmCondition.EQ) goto B25;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        // cmp w8, w22
        if (ArmCondition.NE) goto B13;
        goto B11;

    B23:
        UnresolvedCall();
        goto B12;

    B24:
        goto B26;

    B25:
        // cmp x8, #0

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        return Result();

    B28:
        UnresolvedCall();
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B27;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static UniTask ChangeGate(CancellationToken ct)
    {
        // Async MoveNext: 1176 bytes, 73 blocks, 33 conditional branches.
        // Async call: Sekai.Mysekai.HomeSiteController.UpdateGateModelAsync x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1188 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static void ConnectFence(FixtureController targetFixture, GridData gridData, List<FixtureController> targets)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.LayoutData;
        UnresolvedCall();
        CallConstructor<Mysekai.FenceConnectData>(/* … */);
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        UnresolvedCall();
        CallConstructor<Mysekai.FenceController>(/* … */);
        if (x21 == 0) goto B10;
        Mysekai.FenceController.UpdateConnectData(/* … */);
        Mysekai.FenceController.Connect(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private static void ConnectRoad(FixtureController targetFixture, GridData gridData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.LayoutData;
        if (x21 == 0) goto B11;
        Mysekai.RoadView.UpdateView(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.ColorId;
        if (x20 == 0) goto B11;
        Mysekai.MysekaiRoadDrawManager.RegisterRoad(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private static FixtureController CreateDebugDummyFixtureIfNeeded(TileData underTileData, out bool isDummy)
    {
        return Result();
    }

    public static void GetDeadZoneBounds(Grid2DTileTable result, SiteLayoutEditor siteLayoutEditor, MysekaiLayoutType layoutType)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x24 == 0) goto B107;
        if (x0 == 0) goto B107;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        Mysekai.SiteLayoutUtility.GetUnavailableZone(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B73;
        if (x22 == 0) goto B107;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B16;

    B15:

    B16:
        CallIndirect(x8);
        if (x0 == 0) goto B43;

    B18:
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B64;
        if (x26 == 0) goto B44;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x9);
        Mysekai.BitUtility.HasAnyFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        CallConstructor<Mysekai.GridBound>(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        if (x22 == 0) goto B45;
        Mysekai.HUD.Grid2DTileTable.AddState(/* … */);

    B39:
        if (x26 != 0) goto B18;
        goto B43;

    B41:
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        if (x8 == 0) goto B46;
        Mysekai.HUD.Grid2DTileTable.AddState(/* … */);
        goto B39;

    B43:
        UnresolvedCall();
        goto B111;

    B44:
        UnresolvedCall();
        goto B111;

    B45:
        UnresolvedCall();
        goto B111;

    B46:
        UnresolvedCall();
        goto B111;
        goto B61;
        goto B61;
        goto B60;
        goto B60;
        goto B60;
        goto B61;
        goto B60;
        goto B61;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B61;

    B60:
        goto B62;

    B61:

    B62:
        // cmp w1, #1
        if (ArmCondition.NE) goto B112;
        UnresolvedCall();
        UnresolvedCall();

    B64:
        if (x22 == 0) goto B72;
        if (x9 == 0) goto B69;

    B67:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B70;
        if (ArmCondition.NE) goto B67;

    B69:
        UnresolvedCall();
        goto B71;

    B70:

    B71:
        CallIndirect(x8);

    B72:
        if (x0 != 0) goto B133;

    B73:
        if (x8 == 0) goto B107;
        if (x0 == 0) goto B107;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B76:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B131;
        if ((w9 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B81;
        goto B82;

    B80:
        if ((w9 & (1UL << 0)) != 0) goto B82;

    B81:
        UnresolvedCall();

    B82:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B105;
        _ = Mysekai.FixtureController.UId;
        if (x25 == 0) goto B106;
        Mysekai.MysekaiSiteModel.GetPlacedLayoutType(/* … */);
        // tst w0, w21
        if (ArmCondition.EQ) goto B76;
        _ = Mysekai.FixtureController.BoundingBox;
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        if (x8 == 0) goto B110;
        Mysekai.HUD.Grid2DTileTable.AddState(/* … */);
        if (x0 == 0) goto B109;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B88:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B95;
        if ((w9 & (1UL << 0)) != 0) goto B92;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B93;
        goto B94;

    B92:
        if ((w9 & (1UL << 0)) != 0) goto B94;

    B93:
        UnresolvedCall();

    B94:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        Mysekai.HUD.Grid2DTileTable.AddState(/* … */);
        goto B88;

    B95:

    B96:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x24 != 0) goto B108;
        // cmp w19, #6
        if (ArmCondition.EQ) goto B76;
        if (w19 == 0) goto B76;
        goto B131;
        goto B103;
        goto B103;
        goto B103;

    B103:
        // cmp w25, #1
        if (ArmCondition.NE) goto B114;
        UnresolvedCall();
        UnresolvedCall();
        goto B96;

    B105:
        UnresolvedCall();
        goto B111;

    B106:
        UnresolvedCall();
        goto B111;

    B107:
        UnresolvedCall();

    B108:
        UnresolvedCall();
        goto B111;

    B109:
        UnresolvedCall();
        goto B111;

    B110:
        UnresolvedCall();

    B111:

    B112:
        UnresolvedCall();
        goto B135;

    B114:
        UnresolvedCall();
        goto B129;
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B128;

    B128:

    B129:
        // cmp w25, #1
        if (ArmCondition.NE) goto B134;
        UnresolvedCall();
        UnresolvedCall();

    B131:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B133;
        return;

    B133:
        UnresolvedCall();

    B134:
        UnresolvedCall();

    B135:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static Direction GetDirectionFromLayerType(MysekaiLayoutType layoutType)
    {
        // cmp w0, #0x80
        // cmp w0, #0x40
        // cmp w0, #0x10
        // cmp w0, #0x20
        return Result();
    }

    public static GridBound GetGridBound(int siteId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;

    B6:
        MasterDataManager.GetMasterMysekaiSiteLayout(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.GridBound..ctor);

    B8:
        UnresolvedCall();
    }

    public static GridData GetGridData(int siteId, MysekaiLayoutType layoutType)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B7;
        Mysekai.Site.SiteManager.GetGridDataAll(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static GridType GetGridType(MysekaiLayoutType layoutType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 1)) != 0) goto B15;
        if ((w19 & (1UL << 4)) != 0) goto B16;
        if ((w19 & (1UL << 5)) != 0) goto B17;
        if ((w19 & (1UL << 7)) != 0) goto B18;
        if ((w19 & (1UL << 6)) != 0) goto B19;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B9:
        if (w8 == 0) goto B22;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B15:
        return Result();

    B16:
        return Result();

    B17:
        return Result();

    B18:
        return Result();

    B19:
        return Result();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;
    }

    private static void GetInteractiveAreaBound(Grid2DTileTable outputTable, SiteLayoutEditor owner, IEnumerable<Grid2DBound> highlightBounds, MysekaiLayoutType layoutType, FixtureController editFixture, FixtureController fixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.SiteLayoutUtility.AddInteractiveAreaStatesToTable(/* … */);
        _ = Mysekai.FixtureController.FixtureId;
        Mysekai.MysekaiBirthdayPartyUtility.IsWithinBirthdayTimeByFixtureId(/* … */);
        if (w0 == 0) goto B9;
        Mysekai.FixtureController.GetCutsceneAreaBoundList(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(Sekai.Mysekai.SiteLayoutUtility.AddInteractiveAreaStatesToTable);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private static void GetInteractiveAreaBound(Grid2DTileTable outputTable, SiteLayoutEditor owner, MysekaiLayoutType layoutType, FixtureController fixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.SiteLayoutUtility.AddInteractiveAreaStatesToTable(/* … */);
        _ = Mysekai.FixtureController.FixtureId;
        Mysekai.MysekaiBirthdayPartyUtility.IsWithinBirthdayTimeByFixtureId(/* … */);
        if (w0 == 0) goto B9;
        Mysekai.FixtureController.GetCutsceneAreaBoundList(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(Sekai.Mysekai.SiteLayoutUtility.AddInteractiveAreaStatesToTable);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public static void GetInteractiveAreaBounds(Grid2DTileTable outputTable, SiteLayoutEditor owner, IEnumerable<Grid2DBound> highlightBounds, MysekaiLayoutType layoutType, FixtureController editFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.SiteLayoutUtility.GetInteractiveAreaBound(/* … */);

    B6:
        if (x22 == 0) goto B34;
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B12;

    B10:
        if (w8 == 0) goto B28;

    B11:
        Mysekai.SiteLayoutUtility.GetInteractiveAreaBound(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B31;
        _ = Mysekai.FixtureController.UId;
        if (x19 == 0) goto B22;
        _ = Mysekai.FixtureController.UId;
        if (w8 != 0) goto B24;
        goto B23;

    B22:
        if (w8 != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        _ = Mysekai.FixtureController.UId;
        if (x25 == 0) goto B32;
        Mysekai.MysekaiSiteModel.GetPlacedLayoutType(/* … */);
        // cmp w0, w20
        if (ArmCondition.NE) goto B12;
        goto B10;

    B28:
        UnresolvedCall();
        goto B11;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        return;

    B31:
        UnresolvedCall();
        goto B33;

    B32:
        UnresolvedCall();

    B33:

    B34:
        UnresolvedCall();
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;

    B44:
        // cmp w1, #1
        if (ArmCondition.NE) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B30;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void GetInteractiveAreaBounds(Grid2DTileTable outputTable, SiteLayoutEditor owner, MysekaiLayoutType layoutType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B8;

    B6:
        if (w8 == 0) goto B18;

    B7:
        Mysekai.SiteLayoutUtility.GetInteractiveAreaBound(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B21;
        _ = Mysekai.FixtureController.UId;
        if (x23 == 0) goto B22;
        Mysekai.MysekaiSiteModel.GetPlacedLayoutType(/* … */);
        // cmp w0, w19
        if (ArmCondition.NE) goto B8;
        goto B6;

    B18:
        UnresolvedCall();
        goto B7;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
        goto B23;

    B22:
        UnresolvedCall();

    B23:

    B24:
        UnresolvedCall();
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B20;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MysekaiLayoutType GetReverseWallLayerType(MysekaiLayoutType layoutType)
    {
        // cmp w0, #0x80
        // cmp w0, #0x40
        // cmp w0, #0x10
        // cmp w0, #0x20
        return Result();
    }

    public static List<FixtureController> GetStackedFixtures(FixtureController baseObject)
    {
        // Generated implementations: 1, 804 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.SiteLayoutUtility.<GetStackedFixtures>g__AddStackedFixture|61_0(/* … */);
        return Result();
    }

    public static GridPosition GetTouchedTile(Ray ray)
    {
        // Generated implementations: 1, 12 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Physics.RaycastAll(/* … */);
        if (w8 == 0) goto B12;
        if (x20 == 0) goto B13;

    B6:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;

    B7:
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B18;

    B12:
        UnresolvedCall();
        if (x20 != 0) goto B6;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B7;

    B16:
        UnresolvedCall();

    B17:

    B18:
        CallIndirect(x8);

    B19:
        if (x21 == 0) goto B67;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if (x21 == 0) goto B69;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x9);
        _ = UnityEngine.RaycastHit.collider;
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B68;
        UnityEngine.GameObject.CompareTag(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B73;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B74;
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        goto B45;

    B44:

    B45:
        CallIndirect(x8);
        if (x0 == 0) goto B72;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B75;
        _ = UnityEngine.Transform.position;
        Mysekai.FieldPosition.FromRaycastHit(/* … */);
        Mysekai.FieldPosition.ToGridPosition(/* … */);
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        Mysekai.GridPosition.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if (x20 != 0) goto B53;
        goto B60;

    B52:
        if (x20 == 0) goto B60;

    B53:
        if (x9 == 0) goto B57;

    B55:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B55;

    B57:
        UnresolvedCall();
        goto B59;

    B58:

    B59:
        CallIndirect(x8);

    B60:
        if (x19 != 0) goto B71;
        // cmp w24, #6
        if (ArmCondition.EQ) goto B63;
        if (w24 != 0) goto B66;

    B63:
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:

    B66:
        return Result();

    B67:
        UnresolvedCall();
        goto B76;

    B68:
        UnresolvedCall();
        goto B76;

    B69:
        UnresolvedCall();
        goto B76;

    B70:
        UnresolvedCall();
        goto B76;

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
        goto B76;

    B73:
        UnresolvedCall();
        goto B76;

    B74:
        UnresolvedCall();
        goto B76;

    B75:
        UnresolvedCall();

    B76:
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;

    B97:
        // cmp w1, #1
        if (ArmCondition.NE) goto B101;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B53;
        goto B60;

    B101:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static IList<GridBound> GetUnavailableZone(int siteId, MysekaiLayoutType layoutType, int mysekaiRank)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B51;
        MasterDataManager.GetMasterMysekaiSiteLayout(/* … */);
        if (x0 == 0) goto B46;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B51;
        MasterDataManager.GetMasterMysekaiSiteHousingLayoutUnavailableZones(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B51;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        if (x0 == 0) goto B36;

    B15:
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
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if (x22 == 0) goto B49;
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
        if (x0 == 0) goto B47;
        // cmp w27, w19
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        System.Math.Min(/* … */);
        // cmp w28, w20
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Math.Max(/* … */);
        // cmp w27, w19
        // cmp w28, w20
        CallConstructor<Mysekai.GridPosition>(/* … */);
        CallConstructor<Mysekai.GridBound>(/* … */);
        if (x19 == 0) goto B48;
        UnresolvedCall();
        if (x22 != 0) goto B15;

    B36:
        UnresolvedCall();
        goto B50;

    B37:
        if (x21 == 0) goto B45;

    B38:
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
        CallIndirect(x8);

    B45:
        if (x20 != 0) goto B52;

    B46:
        return Result();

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
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;

    B60:
        goto B64;
        goto B63;
        goto B63;

    B63:

    B64:
        // cmp w1, #1
        if (ArmCondition.NE) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B38;
        goto B45;

    B68:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static FixtureController GetUnderFixture(MysekaiLayoutType layoutType, GridPosition target, SiteLayoutEditor editor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.GridPosition.op_Subtraction(/* … */);
        if (x20 == 0) goto B14;
        if (x8 == 0) goto B14;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 == 0) goto B12;
        // tst x19, #0xff
        if (ArmCondition.EQ) goto B13;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = Mysekai.TileData.UId;
        if (x19 == 0) goto B14;
        Mysekai.FixtureManager.GetFixture(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        // tst x19, #0xff
        if (ArmCondition.NE) goto B8;

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public static UserMysekaiSiteHousingLayout GetUserMysekaiSiteHousingLayout(int mysekaiSiteId)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B13;
        if (w8 == 0) goto B6;
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if (w0 != 0) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if (w0 == 0) goto B11;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = Mysekai.MysekaiMultiplayController.UserMysekaiSiteHousingLayouts;
        if (x0 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = Mysekai.MysekaiMultiplayController.UserMysekaiSiteHousingLayouts;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.UserDataManager.GetUserMysekaiSiteHousingLayouts);

    B13:
        UnresolvedCall();
    }

    private static void HideLongTouchGauge()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x19 == 0) goto B12;
        TailCall(Sekai.Mysekai.ScreenLayerSiteEditMode.HideLongTouchGauge);

    B12:
        UnresolvedCall();
    }

    public static void HideLongTouchGauge(FixtureController fixtureController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        Mysekai.FixtureController.SetLongPressHighlight(/* … */);

    B4:
        if (w8 == 0) goto B6;
        TailCall(Sekai.Mysekai.SiteLayoutUtility.HideLongTouchGauge);

    B6:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.SiteLayoutUtility.HideLongTouchGauge);
    }

    public static bool IsAnimationSpaceEnforcedFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiFixtureUtility.IsGateFixture);

    B8:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiFixtureUtility.IsGateFixture);
    }

    private static bool IsExistsJointObject(TileData tileData, FixtureController fixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 == 0) goto B6;
        Mysekai.MysekaiFixtureUtility.IsJoint(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsJoint(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (w8 == 0) goto B10;
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B9:
        return Result();

    B10:
        UnresolvedCall();
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = Mysekai.TileData.IsJointExists;
        return Result();

    B14:
        UnresolvedCall();
    }

    public static bool IsExistsObj(TileData tileData, FixtureController target)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:

    B4:
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (w8 == 0) goto B10;
        _ = Mysekai.TileData.IsExists;
        if (w0 == 0) goto B4;
        goto B11;

    B10:
        UnresolvedCall();
        _ = Mysekai.TileData.IsExists;
        if (w0 == 0) goto B4;

    B11:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        return Result();

    B13:
        if (x19 == 0) goto B19;
        _ = Mysekai.FixtureController.UId;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = Mysekai.TileData.UId;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        Mysekai.MysekaiUniqueID.op_Inequality(/* … */);
        return Result();

    B19:
        UnresolvedCall();
    }

    private static bool IsIgnoreTarget(List<FixtureController> ignoreList, MysekaiUniqueID targetUid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        _ = Mysekai.FixtureController.UId;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B22;
        goto B22;
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B25;
        goto B15;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsNearWall(int siteId, GridPosition position, MysekaiLayoutType targetType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        Mysekai.SiteLayoutUtility.GetGridData(/* … */);
        if (x0 == 0) goto B13;

    B3:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.GridPosition.op_Addition(/* … */);
        // cmp w20, #0x20
        if (ArmCondition.HI) goto B14;
        // cmp w20, #0x10
        if (ArmCondition.EQ) goto B20;
        // cmp w20, #0x20
        if (ArmCondition.NE) goto B19;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        goto B26;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        Mysekai.SiteLayoutUtility.GetGridData(/* … */);
        if (x0 != 0) goto B3;

    B13:
        return Result();

    B14:
        // cmp w20, #0x40
        if (ArmCondition.EQ) goto B23;
        // cmp w20, #0x80
        if (ArmCondition.NE) goto B19;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        // cmp w9, w8, uxtb
        goto B27;

    B19:
        return Result();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        // cmp w8, w22, lsr #24
        goto B27;

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:

    B26:
        // cmp w8, w19, sxtb

    B27:
        return Result();
    }

    public static bool IsOverlapJointObject(GridData gridData, GridPosition min, MysekaiUniqueID targetUid, int fixtureId, Vector3Int size)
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

    B2:
        // cmp w20, #1
        if (ArmCondition.LT) goto B48;
        // cmp w23, #1
        if (ArmCondition.LT) goto B48;
        if (x25 == 0) goto B52;

    B6:

    B7:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.GridPosition.op_Addition(/* … */);
        Mysekai.GridData.GetTileData(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B50;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = Mysekai.TileData.JointFixtureUIDs;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B50;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = Mysekai.TileData.JointFixtureUIDs;
        if (x0 == 0) goto B51;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B49;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B49;
        _ = Mysekai.FixtureController.FixtureId;
        // cmp w0, w21
        if (ArmCondition.EQ) goto B19;
        goto B49;

    B32:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B33:
        // cmp w23, w8
        if (ArmCondition.NE) goto B7;
        goto B46;

    B35:
        UnresolvedCall();
        goto B55;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;

    B43:
        // cmp w1, #1
        if (ArmCondition.NE) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x28 == 0) goto B33;
        goto B56;

    B46:
        // cmp w8, w20
        if (ArmCondition.NE) goto B6;
        goto B50;

    B48:
        goto B50;

    B49:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B50:
        return Result();

    B51:
        UnresolvedCall();

    B52:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        Mysekai.GridPosition.op_Addition(/* … */);
        UnresolvedCall();

    B55:

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsOverlapJointObject(GridData gridData, GridPosition min, int fixtureId, Vector3Int size)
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

    B2:
        // cmp w22, #1
        if (ArmCondition.LT) goto B43;
        // cmp w20, #1
        if (ArmCondition.LT) goto B43;
        if (x24 == 0) goto B47;

    B6:

    B7:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.GridPosition.op_Addition(/* … */);
        Mysekai.GridData.GetTileData(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B45;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = Mysekai.TileData.JointFixtureUIDs;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B45;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = Mysekai.TileData.JointFixtureUIDs;
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B44;
        _ = Mysekai.FixtureController.FixtureId;
        // cmp w0, w21
        if (ArmCondition.EQ) goto B19;
        goto B44;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        // cmp w20, w8
        if (ArmCondition.NE) goto B7;
        goto B41;

    B32:
        UnresolvedCall();
        goto B50;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;

    B38:
        // cmp w1, #1
        if (ArmCondition.NE) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x27 == 0) goto B30;
        goto B51;

    B41:
        // cmp w9, w8
        if (ArmCondition.NE) goto B6;
        goto B45;

    B43:
        goto B45;

    B44:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B45:
        return Result();

    B46:
        UnresolvedCall();

    B47:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        Mysekai.GridPosition.op_Addition(/* … */);
        UnresolvedCall();

    B50:

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsOverlappingBounds(Grid2DBound boundA, IEnumerable<Grid2DBound> boundsB)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B43;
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
        if (x19 == 0) goto B40;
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
        if (x22 == 0) goto B41;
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
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        Mysekai.SiteLayoutUtility.IsOverlappingBounds(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (x21 != 0) goto B31;
        goto B38;

    B30:
        if (x21 == 0) goto B38;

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
        if (x20 != 0) goto B44;
        return Result();

    B40:
        UnresolvedCall();
        goto B42;

    B41:
        UnresolvedCall();

    B42:

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B31;
        goto B38;

    B53:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsOverlappingBounds(Grid2DBound boundsA, Grid2DBound boundsB)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Math.Max(/* … */);
        System.Math.Max(/* … */);
        CallConstructor<Mysekai.HUD.Grid2DPosition>(/* … */);
        System.Math.Min(/* … */);
        System.Math.Min(/* … */);
        CallConstructor<Mysekai.HUD.Grid2DPosition>(/* … */);
        // cmp w8, w9
        // ccmp w8, w9, #0, le
        return Result();
    }

    public static bool IsOverlappingBounds(IEnumerable<Grid2DBound> boundsA, IEnumerable<Grid2DBound> boundsB)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B94;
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
        if (x0 == 0) goto B95;

    B11:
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
        if ((w0 & (1UL << 0)) == 0) goto B80;
        if (x21 == 0) goto B91;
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
        if (x22 == 0) goto B92;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);

    B33:
        if (x21 == 0) goto B70;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B58;
        if (x21 == 0) goto B71;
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
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        System.Math.Max(/* … */);
        System.Math.Max(/* … */);
        CallConstructor<Mysekai.HUD.Grid2DPosition>(/* … */);
        System.Math.Min(/* … */);
        System.Math.Min(/* … */);
        CallConstructor<Mysekai.HUD.Grid2DPosition>(/* … */);
        // cmp w8, w9
        if (ArmCondition.GT) goto B33;
        // cmp w8, w9
        if (ArmCondition.GT) goto B33;
        if (x22 != 0) goto B59;
        goto B66;

    B58:
        if (x22 == 0) goto B66;

    B59:
        if (x9 == 0) goto B63;

    B61:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B64;
        if (ArmCondition.NE) goto B61;

    B63:
        UnresolvedCall();
        goto B65;

    B64:

    B65:
        CallIndirect(x8);

    B66:
        if (x21 != 0) goto B93;
        // cmp w8, #2
        if (ArmCondition.NE) goto B81;
        if (x21 != 0) goto B11;
        goto B96;

    B70:
        UnresolvedCall();
        goto B97;

    B71:
        UnresolvedCall();
        goto B97;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;

    B77:
        // cmp w22, #1
        if (ArmCondition.NE) goto B99;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B59;
        goto B66;

    B80:

    B81:
        if (x19 == 0) goto B89;

    B82:
        if (x9 == 0) goto B86;

    B84:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B87;
        if (ArmCondition.NE) goto B84;

    B86:
        UnresolvedCall();
        goto B88;

    B87:

    B88:
        CallIndirect(x8);

    B89:
        if (x0 != 0) goto B98;
        // cmp w25, #6
        return Result();

    B91:
        UnresolvedCall();
        goto B97;

    B92:
        UnresolvedCall();
        goto B97;

    B93:
        UnresolvedCall();
        goto B97;

    B94:
        UnresolvedCall();

    B95:

    B96:
        UnresolvedCall();

    B97:

    B98:
        UnresolvedCall();

    B99:
        UnresolvedCall();
        goto B108;
        goto B107;
        goto B108;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;

    B107:

    B108:
        // cmp w22, #1
        if (ArmCondition.NE) goto B112;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 != 0) goto B82;
        goto B89;

    B112:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MysekaiLayoutStatus IsValidPutStatus(SiteLayoutEditor editor, MysekaiSiteModel model, FixtureController fixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B21;
        _ = Mysekai.FixtureController.UId;
        if (x21 == 0) goto B21;
        Mysekai.MysekaiSiteModel.GetPlacedLayoutType(/* … */);
        Mysekai.FixtureController.GetSettableLayoutType(/* … */);
        if (w0 == 0) goto B11;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.MysekaiFixtureUtility.IsJoint(/* … */);
        if (w8 == 0) goto B14;
        if (w9 == 0) goto B17;
        Mysekai.SiteLayoutUtility.CanSaveJointObject(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B10:
        return Result();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.SiteLayoutUtility.CanPutWall(/* … */);
        return Result();

    B14:
        if (w9 == 0) goto B19;
        Mysekai.SiteLayoutUtility.CanPutFloor(/* … */);
        if (w0 == 0) goto B10;

    B16:
        return Result();

    B17:
        UnresolvedCall();
        Mysekai.SiteLayoutUtility.CanSaveJointObject(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        goto B10;

    B19:
        UnresolvedCall();
        Mysekai.SiteLayoutUtility.CanPutFloor(/* … */);
        if (w0 == 0) goto B10;
        goto B16;

    B21:
        UnresolvedCall();
    }

    public static UniTask<UserMysekaiHousingEditLayoutResponse> SaveLayoutAsync(int siteId, MysekaiSiteModel model, Nullable<int> phenomenaId)
    {
        // Async MoveNext: 996 bytes, 42 blocks, 14 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Mysekai.FixtureSiteLayoutedManager.SyncByUserData x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.MysekaiLayoutEditService..ctor x1
        // Async call: Sekai.Mysekai.MysekaiLayoutEditService.PostUserMysekaiSaveLayout x1
        // Generated implementations: 2, 1088 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void SetDefaultFloorAppearanceId(MysekaiSiteModel siteModel)
    {
        _ = ClientConfig.Mysekai.MyRoomDefaultFloorAppearanceId;
        if (x19 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.SetSurfaceAppearanceFloorId);

    B2:
        UnresolvedCall();
    }

    public static void SetDefaultWallAppearanceId(MysekaiSiteModel siteModel)
    {
        _ = ClientConfig.Mysekai.MyRoomDefaultWallAppearanceId;
        if (x19 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.SetSurfaceAppearanceWallId);

    B2:
        UnresolvedCall();
    }

    public static void SetFloorAppearanceIdFromFirstFloor(MysekaiSiteModel siteModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B11;
        if (w8 == 0) goto B7;
        Mysekai.SiteLayoutUtility.GetUserMysekaiSiteHousingLayout(/* … */);
        if (x0 != 0) goto B8;
        goto B11;

    B7:
        UnresolvedCall();
        Mysekai.SiteLayoutUtility.GetUserMysekaiSiteHousingLayout(/* … */);
        if (x0 == 0) goto B11;

    B8:
        ApiData.UserMysekaiSiteHousingLayout.GetFloorAppearanceData(/* … */);
        if (x0 == 0) goto B11;
        if (x19 == 0) goto B15;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.SetSurfaceAppearanceFloorId);

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ClientConfig.Mysekai.MyRoomDefaultFloorAppearanceId;
        if (x19 == 0) goto B15;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.SetSurfaceAppearanceFloorId);

    B15:
        UnresolvedCall();
    }

    public static void SetWallAppearanceIdFromFirstFloor(MysekaiSiteModel siteModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B11;
        if (w8 == 0) goto B7;
        Mysekai.SiteLayoutUtility.GetUserMysekaiSiteHousingLayout(/* … */);
        if (x0 != 0) goto B8;
        goto B11;

    B7:
        UnresolvedCall();
        Mysekai.SiteLayoutUtility.GetUserMysekaiSiteHousingLayout(/* … */);
        if (x0 == 0) goto B11;

    B8:
        ApiData.UserMysekaiSiteHousingLayout.GetWallAppearanceData(/* … */);
        if (x0 == 0) goto B11;
        if (x19 == 0) goto B15;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.SetSurfaceAppearanceWallId);

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ClientConfig.Mysekai.MyRoomDefaultWallAppearanceId;
        if (x19 == 0) goto B15;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.SetSurfaceAppearanceWallId);

    B15:
        UnresolvedCall();
    }

    private static void ShowLongTouchGauge(Vector2 touchPos)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x19 == 0) goto B12;
        TailCall(Sekai.Mysekai.ScreenLayerSiteEditMode.ShowLongTouchGauge);

    B12:
        UnresolvedCall();
    }

    public static void ShowLongTouchGauge(Vector2 touchPos, FixtureController fixtureController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        Mysekai.FixtureController.SetLongPressHighlight(/* … */);

    B4:
        if (w8 == 0) goto B6;
        TailCall(Sekai.Mysekai.SiteLayoutUtility.ShowLongTouchGauge);

    B6:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.SiteLayoutUtility.ShowLongTouchGauge);
    }

    public static void UpdateConnectFence(GridData gridData)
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
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B70;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B71;
        Mysekai.FixtureManager.GetAllFixture(/* … */);
        if (x0 == 0) goto B71;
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
        if (x0 == 0) goto B72;
        goto B14;

    B13:
        if (x21 == 0) goto B72;

    B14:
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if (x21 == 0) goto B74;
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
        if (x0 == 0) goto B73;
        _ = Mysekai.FixtureController.FixtureHandleType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B13;
        if (x26 == 0) goto B75;
        UnresolvedCall();
        goto B13;

    B32:
        if (x22 == 0) goto B40;

    B33:
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);

    B40:
        if (x21 != 0) goto B77;
        // cmp w20, #5
        if (ArmCondition.EQ) goto B43;
        if (w20 != 0) goto B70;

    B43:
        // cmp w8, #1
        if (ArmCondition.LT) goto B68;
        // cmp w8, #1
        if (ArmCondition.LT) goto B68;
        goto B47;

    B46:
        // cmp w28, w8
        if (ArmCondition.EQ) goto B68;

    B47:
        goto B50;

    B48:
        Mysekai.SiteLayoutUtility.ConnectFence(/* … */);

    B49:
        if (ArmCondition.EQ) goto B46;

    B50:
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.GridData.GetTileData(/* … */);
        if (w8 == 0) goto B55;
        _ = Mysekai.TileData.IsNullOrEmpty;
        if ((w0 & (1UL << 0)) != 0) goto B49;
        goto B56;

    B55:
        UnresolvedCall();
        _ = Mysekai.TileData.IsNullOrEmpty;
        if ((w0 & (1UL << 0)) != 0) goto B49;

    B56:
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        _ = Mysekai.TileData.FixtureId;
        if (w8 == 0) goto B61;
        Mysekai.MysekaiFixtureUtility.IsFence(/* … */);
        if (w0 == 0) goto B49;
        goto B62;

    B61:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsFence(/* … */);
        if (w0 == 0) goto B49;

    B62:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        _ = Mysekai.TileData.UId;
        if (x24 == 0) goto B71;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B49;
        if (w8 != 0) goto B48;
        UnresolvedCall();
        goto B48;

    B68:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B71;
        Mysekai.MysekaiFenceDrawManager.RefreshFenceMatrix(/* … */);

    B70:
        return;

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
        goto B76;

    B73:
        UnresolvedCall();
        goto B76;

    B74:
        UnresolvedCall();
        goto B76;

    B75:
        UnresolvedCall();

    B76:

    B77:
        UnresolvedCall();
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;

    B84:
        // cmp w1, #1
        if (ArmCondition.NE) goto B88;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B33;
        goto B40;

    B88:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void UpdateConnectFence(GridData gridData, List<FixtureController> fixtures)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        if (x19 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B5:
        Mysekai.SiteLayoutUtility.ConnectFence(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        Mysekai.MysekaiFenceDrawManager.RefreshFenceMatrix(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void UpdateConnectFence(int siteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.SiteLayoutUtility.GetGridData(/* … */);
        TailCall(Sekai.Mysekai.SiteLayoutUtility.UpdateConnectFence);
    }

    public static void UpdateConnectRoad(GridData gridData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B35;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        Mysekai.MysekaiRoadDrawManager.ClearRoadCache(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;
        goto B8;

    B7:
        // cmp w9, w8
        if (ArmCondition.EQ) goto B33;

    B8:
        goto B10;

    B9:
        if (ArmCondition.EQ) goto B7;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.GridData.GetTileData(/* … */);
        if (w8 == 0) goto B15;
        _ = Mysekai.TileData.IsNullOrEmpty;
        if ((w0 & (1UL << 0)) != 0) goto B9;
        goto B16;

    B15:
        UnresolvedCall();
        _ = Mysekai.TileData.IsNullOrEmpty;
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = Mysekai.TileData.FixtureId;
        if (w8 == 0) goto B21;
        Mysekai.MysekaiFixtureUtility.IsRoad(/* … */);
        if (w0 == 0) goto B9;
        goto B22;

    B21:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsRoad(/* … */);
        if (w0 == 0) goto B9;

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        _ = Mysekai.TileData.UId;
        if (x23 == 0) goto B36;
        Mysekai.FixtureManager.GetFixture(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x23 == 0) goto B36;
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        _ = Mysekai.TileData.FixtureId;
        _ = Mysekai.TileData.LayoutData;
        if (x24 == 0) goto B36;
        Mysekai.RoadView.UpdateView(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.ColorId;
        if (x25 == 0) goto B36;
        Mysekai.MysekaiRoadDrawManager.RegisterRoad(/* … */);
        goto B9;

    B33:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        Mysekai.MysekaiRoadDrawManager.RefreshRendering(/* … */);

    B35:
        return;

    B36:
        UnresolvedCall();
    }

    public static void UpdateConnectRoad(GridData gridData, List<FixtureController> fixtures)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        Mysekai.MysekaiRoadDrawManager.ClearRoadCache(/* … */);
        if (x20 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B6:
        Mysekai.SiteLayoutUtility.ConnectRoad(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();
        goto B6;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        Mysekai.MysekaiRoadDrawManager.RefreshRendering(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void UpdateConnectRoad(int siteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.SiteLayoutUtility.GetGridData(/* … */);
        TailCall(Sekai.Mysekai.SiteLayoutUtility.UpdateConnectRoad);
    }

    private static bool ValidateBaseFixtureConsistency(FixtureController baseFixture, ref FixtureController otherBaseFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = Mysekai.FixtureController.UId;
        if (x19 == 0) goto B8;
        _ = Mysekai.FixtureController.UId;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.Mysekai.MysekaiUniqueID.op_Equality);

    B7:
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    private static bool ValidateBasicPlacementConditions(FixtureController fixture, GridPosition target, MysekaiLayoutType layoutType, SiteLayoutEditor editor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 == 0) goto B6;
        Mysekai.MysekaiFixtureUtility.IsPutTarget(/* … */);
        if (w0 != 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsPutTarget(/* … */);
        if (w0 == 0) goto B5;

    B7:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.GridPosition.op_Subtraction(/* … */);
        if (x21 == 0) goto B14;
        if (x8 == 0) goto B14;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.SiteLayoutUtility.IsExistsObj(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    private static bool ValidateStackingAndSpace(FixtureController fixture, GridPosition target, MysekaiLayoutType layoutType, SiteLayoutEditor editor, FixtureController baseFixture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.SiteLayoutUtility.CanStack(/* … */);
        if (w0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.SiteLayoutUtility.CanStack(/* … */);
        if (w0 == 0) goto B14;

    B6:
        if (x21 == 0) goto B15;
        _ = Mysekai.FixtureController.CurrentGridSize;
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x20 == 0) goto B15;
        if (x8 == 0) goto B15;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        // tst x19, #0xff

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

}
