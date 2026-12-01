// Sekai.Mysekai.RotateTest.FixtureLayoutData2
namespace Sekai.Mysekai.RotateTest;

class FixtureLayoutData2
{
    public FixtureLayoutData2(GridPosition gridPosition, Vector3Int gridSize, Direction direction, MysekaiLayoutType layoutType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Sekai.Mysekai.RotateTest.FixtureLayoutData2.SetRotation);
    }

    public FixtureLayoutData2(GridPosition gridPosition, Vector3Int gridSize, MysekaiLayoutType layoutType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Sekai.Mysekai.RotateTest.FixtureLayoutData2.InitializeTiles);
    }

    public void ConvertToWallLayout()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.FieldUtility.ConvertPositionToWallPosition(/* … */);
        TailCall(Sekai.Mysekai.RotateTest.FixtureLayoutData2.InitializeTiles);
    }

    public Vector3Int GetCurrentGridSize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        Mysekai.FieldUtility.ConvertGridSize(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B17;
        if (w8 == 0) goto B15;
        _ = Mysekai.MysekaiConstants.HALF_TILE_SIZE;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B13:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B17;

    B14:
        _ = Mysekai.MysekaiConstants.HALF_TILE_SIZE;
        return Result();

    B15:
        UnresolvedCall();
        _ = Mysekai.MysekaiConstants.HALF_TILE_SIZE;
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B16:
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B14;

    B17:
        UnresolvedCall();
    }

    private void InitializeTiles()
    {
        // Generated implementations: 2, 232 bytes total.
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
        if (x19 == 0) goto B34;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        // cmp w10, #1
        if (ArmCondition.LT) goto B20;
        goto B10;

    B36:

    B9:
        // cmp w13, w10
        if (ArmCondition.GE) goto B20;

    B10:
        // cmp w10, #1
        if (ArmCondition.LT) goto B9;

    B12:
        if ((w19 & (1UL << 31)) != 0) goto B14;
        // cmp w10, #0
        // ccmp w10, w8, #0, ge
        // cmp w19, w9
        goto B15;

    B14:

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B34;
        UnresolvedCall();
        // cmp w23, w9
        if (ArmCondition.LT) goto B12;
        goto B36;

    B20:
        if (w8 == 0) goto B40;
        if (x1 != 0) goto B42;
        goto B24;

    B40:
        UnresolvedCall();
        if (x1 != 0) goto B42;

    B24:
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B42:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        if (x1 != 0) goto B47;
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B47:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B34:
        UnresolvedCall();
    }

    public bool IsInGrid(GridPosition grid)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B6;
        goto B50;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B50;

    B6:
        if (w8 == 0) goto B9;
        // cmp w8, w26, sxtb
        if (ArmCondition.LE) goto B10;
        goto B37;

    B9:
        UnresolvedCall();
        // cmp w8, w26, sxtb
        if (ArmCondition.GT) goto B37;

    B10:
        if (w8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B12:
        ImprovedLinq.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B16;
        goto B50;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B15:
        UnresolvedCall();
        ImprovedLinq.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B50;

    B16:
        // cmp w8, w26, sxtb
        if (ArmCondition.LT) goto B37;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B50;
        if (w8 == 0) goto B44;
        // cmp w8, w22, sxtb
        if (ArmCondition.GT) goto B37;
        goto B24;

    B44:
        UnresolvedCall();
        // cmp w8, w22, sxtb
        if (ArmCondition.GT) goto B37;

    B24:
        if (w8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B49;

    B45:
        ImprovedLinq.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B50;

    B46:
        // cmp w8, w22, sxtb
        if (ArmCondition.LT) goto B37;
        _ = Mysekai.RotateTest.FixtureLayoutData2.Min;
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        // cmp w8, w20, asr #24
        if (ArmCondition.LE) goto B39;

    B37:

    B38:
        return Result();

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B45;

    B49:
        UnresolvedCall();
        ImprovedLinq.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B46;

    B50:
        UnresolvedCall();

    B39:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        _ = Mysekai.RotateTest.FixtureLayoutData2.Max;
        // cmp w20, w0, asr #24
        goto B38;
    }

    public void RotationToRight()
    {
        // Generated implementations: 2, 232 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B41;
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

    B41:
        if (w8 == 0) goto B45;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B46;

    B43:
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B47;
        goto B25;

    B45:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B43;

    B46:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B25;

    B47:
        _ = System.Array.Length;
        if (x0 == 0) goto B25;

    B9:
        // cmp w21, w8
        if (ArmCondition.GE) goto B57;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B25;
        if (w8 == 0) goto B52;
        if ((w8 & (1UL << 0)) == 0) goto B53;

    B50:
        if (w9 == 0) goto B54;

    B51:
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B15:
        if (w8 == 0) goto B22;

    B16:
        if (x0 != 0) goto B55;
        goto B25;

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B50;

    B53:
        UnresolvedCall();
        if (w9 != 0) goto B51;

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B22:
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B55:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x24 == 0) goto B25;
        if (x0 != 0) goto B9;

    B25:
        UnresolvedCall();

    B57:
        if (w9 != 0) goto B59;
        UnresolvedCall();

    B59:
        if (x1 == 0) goto B62;
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B65;

    B61:
        if (x1 != 0) goto B68;
        goto B66;

    B62:
        if (w10 != 0) goto B64;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B61;

    B65:
        UnresolvedCall();
        if (x1 != 0) goto B68;

    B66:
        if (w9 != 0) goto B67;
        UnresolvedCall();

    B67:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B68:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    public void SetCenter(GridPosition grid)
    {
        TailCall(Sekai.Mysekai.RotateTest.FixtureLayoutData2.SetRotation);
    }

    public void SetLayoutType(MysekaiLayoutType layoutType)
    {
        return;
    }

    public void SetRotation(Direction direction)
    {
        // Generated implementations: 2, 232 bytes total.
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

    B2:
        Mysekai.RotateTest.FixtureLayoutData2.InitializeTiles(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;

    B31:
        // cmp w22, w8
        if (ArmCondition.GE) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B14;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.SiteLayoutUtility.CalculateRotatedPosition(/* … */);
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Mysekai.SiteLayoutUtility.AdjustRotatePosition(/* … */);
        if (x19 == 0) goto B14;
        if (x0 != 0) goto B31;

    B14:
        UnresolvedCall();

    B34:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x1 == 0) goto B39;
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B42;

    B38:
        if (x1 != 0) goto B45;
        goto B43;

    B39:
        if (w10 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B38;

    B42:
        UnresolvedCall();
        if (x1 != 0) goto B45;

    B43:
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B45:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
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

    public Vector3Int get_GridSize()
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ImprovedLinq.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public List<RotationTile> get_Tiles()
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

    private void set_GridSize(Vector3Int value)
    {
        return;
    }

    private void set_LayoutType(MysekaiLayoutType value)
    {
        return;
    }

    private void set_Tiles(List<RotationTile> value)
    {
        TailCall(Unresolved);
    }

}
