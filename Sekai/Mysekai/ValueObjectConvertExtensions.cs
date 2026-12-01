// Sekai.Mysekai.ValueObjectConvertExtensions
namespace Sekai.Mysekai;

class ValueObjectConvertExtensions
{
    private static GridType GetGridType(MysekaiLayoutType layoutType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.BitUtility.HasFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        Mysekai.BitUtility.HasFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return Result();

    B6:
        Mysekai.BitUtility.HasFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return Result();

    B8:
        Mysekai.BitUtility.HasFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return Result();

    B10:
        Mysekai.BitUtility.HasFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public static LocationData GetLocation(Grid2DIndex gridIndex, GridType gridType, GridBound bound)
    {
        if ((w9 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        Mysekai.LocationTable.Get(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static LocationData GetLocation(GridPosition grid)
    {
        if ((w9 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.LocationTable.Get);

    B4:
        UnresolvedCall();
    }

    public static void Setup(LocationTable locationTable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    public static int ToArrayIndex(Grid2DIndex gridIndex, Grid2DTileCount tileCount)
    {
        return Result();
    }

    public static FieldPosition ToFieldPosition(Grid2DPosition grid, int areaId, MysekaiLayoutType layoutType, int level)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterMysekaiSiteLayout(/* … */);
        if (x0 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<Mysekai.GridBound>(/* … */);
        Mysekai.ValueObjectConvertExtensions.GetGridType(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToGrid3D(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public static FieldPosition ToFieldPosition(GridPosition grid)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (w9 == 0) goto B6;

    B3:
        CallConstructor<Mysekai.FieldPosition>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (w9 != 0) goto B3;

    B6:
        UnresolvedCall();
        goto B3;
    }

    public static FieldPosition ToFieldPosition(Vector3 position)
    {
        CallConstructor<Mysekai.FieldPosition>(/* … */);
        return Result();
    }

    public static Grid2DPosition ToFloorGrid(GridPosition gridPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<Mysekai.HUD.Grid2DPosition>(/* … */);
        return Result();
    }

    public static Grid2DBound ToGrid2D(GridBound gridBound, GridType gridType)
    {
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        CallConstructor<Mysekai.HUD.Grid2DBound>(/* … */);
        return Result();
    }

    public static Grid2DBound ToGrid2D(GridBound gridBound, MysekaiLayoutType layoutType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 1)) != 0) goto B12;
        if ((w19 & (1UL << 2)) != 0) goto B21;
        if ((w19 & (1UL << 4)) != 0) goto B29;
        if ((w19 & (1UL << 5)) != 0) goto B29;
        if ((w19 & (1UL << 7)) != 0) goto B40;
        // cmp w19, #0x40
        if (ArmCondition.HS) goto B49;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B50;
        CallIndirect(x8);
        return Result();

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CallConstructor<Mysekai.HUD.Grid2DPosition>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        goto B39;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CallConstructor<Mysekai.HUD.Grid2DPosition>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B20;
        goto B19;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        CallConstructor<Mysekai.HUD.Grid2DPosition>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:

    B38:

    B39:
        CallConstructor<Mysekai.HUD.Grid2DPosition>(/* … */);
        CallConstructor<Mysekai.HUD.Grid2DBound>(/* … */);
        return Result();

    B40:
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        CallConstructor<Mysekai.HUD.Grid2DPosition>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        goto B38;

    B49:
        Mysekai.ValueObjectConvertExtensions.ToGrid2D(/* … */);
        return Result();

    B50:
        UnresolvedCall();
    }

    public static Grid2DPosition ToGrid2D(GridPosition grid, GridType gridType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.LO) goto B7;
        // cmp w8, #2
        if (ArmCondition.HS) goto B12;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        goto B10;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:

    B10:

    B11:
        CallConstructor<Mysekai.HUD.Grid2DPosition>(/* … */);
        return Result();

    B12:
        // cmp w19, #1
        if (ArmCondition.NE) goto B16;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        goto B11;

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static GridBound ToGrid3D(Grid2DBound gridBound, GridType gridType, GridBound bound)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.ValueObjectConvertExtensions.ToGrid3D(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.ValueObjectConvertExtensions.ToGrid3D(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B8:
        if (w8 == 0) goto B12;

    B9:
        System.Math.Min(/* … */);
        System.Math.Min(/* … */);
        System.Math.Min(/* … */);
        System.Math.Max(/* … */);
        System.Math.Max(/* … */);
        System.Math.Max(/* … */);
        CallConstructor<Mysekai.GridPosition>(/* … */);
        CallConstructor<Mysekai.GridPosition>(/* … */);
        CallConstructor<Mysekai.GridBound>(/* … */);
        return Result();

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B12:
        UnresolvedCall();
        goto B9;
    }

    public static GridPosition ToGrid3D(Grid2DPosition position, GridType gridType, GridBound bound)
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        // cmp w22, #2
        if (ArmCondition.LE) goto B29;
        // cmp w22, #3
        if (ArmCondition.EQ) goto B8;
        // cmp w22, #4
        if (ArmCondition.EQ) goto B15;
        // cmp w22, #5
        if (ArmCondition.NE) goto B20;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        goto B32;

    B29:
        // cmp w22, #1
        if (ArmCondition.EQ) goto B35;
        // cmp w22, #2
        if (ArmCondition.NE) goto B20;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        goto B31;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:

    B31:
        goto B33;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:

    B32:

    B33:
        CallConstructor<Mysekai.GridPosition>(/* … */);

    B34:
        return Result();

    B35:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        goto B34;

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static GridPosition ToGrid3D(Grid2DPosition position, MysekaiLayoutType layoutType, GridBound bound)
    {
        Mysekai.ValueObjectConvertExtensions.GetGridType(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToGrid3D(/* … */);
        return Result();
    }

    public static Grid2DIndex ToGridIndex(Grid2DPosition gridPosition, Grid2DBound bound)
    {
        CallConstructor<Mysekai.HUD.Grid2DIndex>(/* … */);
        return Result();
    }

    public static Grid2DPosition ToGridPosition(Grid2DIndex gridIndex, Grid2DBound bound2d)
    {
        CallConstructor<Mysekai.HUD.Grid2DPosition>(/* … */);
        return Result();
    }

    public static GridPosition ToGridPosition(Vector3 position)
    {
        CallConstructor<Mysekai.FieldPosition>(/* … */);
        Mysekai.FieldPosition.ToGridPosition(/* … */);
        return Result();
    }

    public static UserMysekaiFixturePosition ToUserMysekaiFixturePosition(GridPosition position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiFixturePosition>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
    }

    public static Vector3Int ToVector3Int(GridPosition grid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public static Grid2DPosition ToWallGridPosition(FieldPosition position, MysekaiLayoutType layoutType)
    {
        Mysekai.FieldPosition.ToGridPosition(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToWallGridPosition(/* … */);
        return Result();
    }

    public static Grid2DPosition ToWallGridPosition(GridPosition grid, MysekaiLayoutType layoutType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        Mysekai.BitUtility.HasAnyFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        goto B10;

    B6:
        Mysekai.BitUtility.HasAnyFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:

    B10:
        CallConstructor<Mysekai.HUD.Grid2DPosition>(/* … */);
        goto B12;

    B11:

    B12:
        return Result();
    }

}
