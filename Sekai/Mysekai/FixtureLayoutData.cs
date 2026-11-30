// Sekai.Mysekai.FixtureLayoutData
namespace Sekai.Mysekai;

class FixtureLayoutData
{
    public FixtureLayoutData(GridPosition gridPosition, Vector3Int gridSize, Direction direction, MysekaiLayoutType layoutType)
    {
        CallConstructor<System.Object>(/* … */);
        Mysekai.GridSize.op_Implicit(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.BitUtility.HasAnyFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B4;
        Mysekai.FixtureLayoutData.CreateWallTileData(/* … */);
        return Result();

    B4:
        Mysekai.FixtureLayoutData.InitializeTiles(/* … */);
        Mysekai.FixtureLayoutData.RotationTile(/* … */);
        return Result();
    }

    public void ConvertToWallLayout()
    {
        TailCall(Sekai.Mysekai.FixtureLayoutData.InitializeTiles);
    }

    private void CreateWallTileData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.GridSize.op_Implicit(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.FieldUtility.ConvertGridSize(/* … */);
        // cmp w20, #0
        // cmp w21, #0
        // cmp w8, #0x20
        if (ArmCondition.HI) goto B12;
        // cmp w8, #0x10
        if (ArmCondition.EQ) goto B17;
        // cmp w8, #0x20
        if (ArmCondition.NE) goto B24;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        goto B23;

    B12:
        // cmp w8, #0x40
        if (ArmCondition.EQ) goto B20;
        // cmp w8, #0x80
        if (ArmCondition.NE) goto B24;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        goto B23;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        goto B23;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        CallConstructor<Mysekai.GridPosition>(/* … */);

    B23:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.GridPosition.op_Addition(/* … */);

    B24:
        if (w8 == 0) goto B27;
        if (w8 == 0) goto B28;

    B26:
        System.Math.Min(/* … */);
        System.Math.Min(/* … */);
        System.Math.Min(/* … */);
        System.Math.Max(/* … */);
        System.Math.Max(/* … */);
        System.Math.Max(/* … */);
        return;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B28:
        UnresolvedCall();
        goto B26;
    }

    public Vector3Int GetCurrentGridSize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.GridSize.op_Implicit(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.FieldUtility.ConvertGridSize(/* … */);
        return Result();
    }

    public Vector3 GetFieldPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.ValueObjectConvertExtensions.GetLocation(/* … */);
        Mysekai.ValueObjectConvertExtensions.GetLocation(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.BitUtility.HasAnyFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.SiteLayoutUtility.GetGridType(/* … */);
        Mysekai.WallMathUtility.GetWallNormal(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:

    B14:
        return Result();
    }

    private Vector3 GetOffsetPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.GridSize.op_Implicit(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.FieldUtility.ConvertGridSize(/* … */);
        return Result();
    }

    public GridPosition GetSquareMin()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w9 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        return Result();
    }

    private void InitializeTiles()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w9 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.GridPosition.op_Addition(/* … */);
        return;
    }

    public bool IsInGrid(GridPosition grid)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // cmp w8, w22, sxtb
        if (ArmCondition.LE) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // cmp w8, w22, sxtb
        if (ArmCondition.GT) goto B3;

    B6:
        if (w8 == 0) goto B9;
        // cmp w8, w22, sxtb
        if (ArmCondition.GE) goto B10;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        // cmp w8, w22, sxtb
        if (ArmCondition.LT) goto B8;

    B10:
        if (w8 == 0) goto B13;
        // cmp w8, w22, sxtb
        if (ArmCondition.LE) goto B14;

    B12:
        return Result();

    B13:
        UnresolvedCall();
        // cmp w8, w22, sxtb
        if (ArmCondition.GT) goto B12;

    B14:
        if (w8 == 0) goto B17;
        // cmp w8, w22, sxtb
        if (ArmCondition.GE) goto B18;

    B16:
        return Result();

    B17:
        UnresolvedCall();
        // cmp w8, w22, sxtb
        if (ArmCondition.LT) goto B16;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        // cmp w8, w19, asr #24
        if (ArmCondition.LE) goto B22;
        return Result();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        // cmp w8, w19, asr #24
        return Result();
    }

    public void RotationSquareToRight()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Type.GetTypeFromHandle(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B12;
        _ = System.Array.Length;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.BitUtility.HasAnyFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B11;
        Mysekai.FixtureLayoutData.CreateWallTileData(/* … */);
        return;

    B11:
        Mysekai.FixtureLayoutData.InitializeTiles(/* … */);
        Mysekai.FixtureLayoutData.RotationTile(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void RotationTile()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.FixtureLayoutData.GetSquareMin(/* … */);
        if (w8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B4:
        UnresolvedCall();
        if (w0 != 0) goto B14;

    B5:
        if (w8 == 0) goto B19;

    B6:
        Mysekai.SiteLayoutUtility.CalculateRotatedPosition(/* … */);
        Mysekai.GridSize.op_Implicit(/* … */);
        Mysekai.SiteLayoutUtility.AdjustRotatePosition(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        Mysekai.SiteLayoutUtility.CalculateRotatedPosition(/* … */);
        Mysekai.GridSize.op_Implicit(/* … */);
        Mysekai.SiteLayoutUtility.AdjustRotatePosition(/* … */);
        if (w8 == 0) goto B20;
        if (w8 == 0) goto B21;

    B10:
        System.Math.Min(/* … */);
        System.Math.Min(/* … */);
        System.Math.Min(/* … */);
        System.Math.Max(/* … */);
        System.Math.Max(/* … */);
        System.Math.Max(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B22;
        return;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B5;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        System.Type.GetTypeFromHandle(/* … */);
        System.ThrowHelper.ThrowInvalidTypeWithPointersNotSupported(/* … */);
        if (w8 != 0) goto B6;

    B19:
        UnresolvedCall();
        goto B6;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B21:
        UnresolvedCall();
        goto B10;

    B22:
        UnresolvedCall();
    }

    public void SetCenter(GridPosition grid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.BitUtility.HasAnyFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B4;
        Mysekai.FixtureLayoutData.CreateWallTileData(/* … */);
        return;

    B4:
        Mysekai.FixtureLayoutData.InitializeTiles(/* … */);
        Mysekai.FixtureLayoutData.RotationTile(/* … */);
        return;
    }

    public void SetLayoutType(MysekaiLayoutType layoutType)
    {
        return;
    }

    public void SetRotate(Direction direction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.BitUtility.HasAnyFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B4;
        Mysekai.FixtureLayoutData.CreateWallTileData(/* … */);
        return;

    B4:
        Mysekai.FixtureLayoutData.InitializeTiles(/* … */);
        Mysekai.FixtureLayoutData.RotationTile(/* … */);
        return;
    }

    public GridPosition get_Center()
    {
        return Result();
    }

    public Direction get_Direction()
    {
        return Result();
    }

    public GridSize get_GridSize()
    {
        return Result();
    }

    public bool get_IsPlaced()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.Mysekai.GridPosition.op_Inequality);
    }

    public MysekaiLayoutType get_LayoutType()
    {
        return Result();
    }

    public GridPosition get_Max()
    {
        return Result();
    }

    public int get_MaxY()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public GridPosition get_Min()
    {
        return Result();
    }

    private void set_Center(GridPosition value)
    {
        return;
    }

    private void set_Direction(Direction value)
    {
        return;
    }

    private void set_GridSize(GridSize value)
    {
        return;
    }

    private void set_LayoutType(MysekaiLayoutType value)
    {
        return;
    }

}
