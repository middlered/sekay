// Sekai.Mysekai.FieldUtility
namespace Sekai.Mysekai;

class FieldUtility
{
    static FieldUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    public static GridPosition AdjustWallPosition(MysekaiLayoutType wallType, GridPosition position, int siteId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B11;

    B2:
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        if (x22 == 0) goto B12;

    B3:
        MasterDataManager.GetMasterMysekaiSiteLayout(/* … */);
        if (x0 == 0) goto B18;
        // cmp w9, #1
        // cmp w9, #1
        // cmp w20, #0x20
        if (ArmCondition.HI) goto B13;
        // cmp w20, #0x10
        if (ArmCondition.EQ) goto B19;
        // cmp w20, #0x20
        if (ArmCondition.NE) goto B18;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        goto B26;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        if (x22 != 0) goto B3;

    B12:
        UnresolvedCall();

    B13:
        // cmp w20, #0x40
        if (ArmCondition.EQ) goto B23;
        // cmp w20, #0x80
        if (ArmCondition.NE) goto B18;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        goto B22;

    B18:
        goto B27;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:

    B22:
        goto B26;

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:

    B26:
        CallConstructor<Mysekai.GridPosition>(/* … */);

    B27:
        return Result();
    }

    private static int CalcAdjustSizeX(Vector3Int size)
    {
        if ((w8 & (1UL << 0)) != 0) goto B1;
        UnresolvedCall();

    B1:
        // cmp w19, w20
        if (ArmCondition.NE) goto B6;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(System.Math.Min);

    B6:
        // cmp w8, #1
        return Result();
    }

    private static int CalcAdjustSizeZ(Vector3Int size)
    {
        if ((w8 & (1UL << 0)) != 0) goto B1;
        UnresolvedCall();

    B1:
        // cmp w19, w20
        if (ArmCondition.NE) goto B6;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(System.Math.Min);

    B6:
        // cmp w8, #1
        return Result();
    }

    public static Direction ConvertAngleToDirection(Vector3 rotation)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s0, s1
        return Result();
    }

    public static Direction ConvertAngleToDirection(float rotY)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s0, s1
        return Result();
    }

    public static GridPosition ConvertFieldToGrid(FieldPosition pos, Vector3Int size)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B3:
        // cmp w19, w20
        if (ArmCondition.NE) goto B22;

    B4:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        System.Math.Min(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B12;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B10:
        UnresolvedCall();
        // cmp w19, w20
        if (ArmCondition.EQ) goto B4;

    B22:
        // cmp w8, #1
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B23:
        UnresolvedCall();

    B12:
        // cmp w19, w20
        if (ArmCondition.NE) goto B18;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        System.Math.Min(/* … */);
        if (w8 != 0) goto B20;
        goto B19;

    B18:
        // cmp w8, #1
        if (w8 != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        CallConstructor<Mysekai.FieldPosition>(/* … */);
        Mysekai.FieldPosition.ToGridPosition(/* … */);
        return Result();
    }

    public static Vector3Int ConvertGridSize(Vector3Int size, Direction dir)
    {
        // cmp w2, #1
        if (ArmCondition.GT) goto B8;
        if (w2 == 0) goto B10;
        // cmp w2, #1
        if (ArmCondition.NE) goto B3;

    B7:
        goto B10;

    B8:
        // cmp w2, #2
        if (ArmCondition.EQ) goto B10;
        // cmp w2, #3
        if (ArmCondition.EQ) goto B7;

    B3:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.InvalidOperationException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B10:
        return Result();
    }

    public static FieldPosition ConvertGridToField(GridPosition pos, Vector3Int size)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        if (w8 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B4:
        // cmp w19, w20
        if (ArmCondition.NE) goto B22;

    B5:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        System.Math.Min(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B12;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B10:
        UnresolvedCall();
        // cmp w19, w20
        if (ArmCondition.EQ) goto B5;

    B22:
        // cmp w8, #1
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B23:
        UnresolvedCall();

    B12:
        // cmp w19, w20
        if (ArmCondition.NE) goto B18;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        System.Math.Min(/* … */);
        if (w8 != 0) goto B20;
        goto B19;

    B18:
        // cmp w8, #1
        if (w8 != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        CallConstructor<Mysekai.FieldPosition>(/* … */);
        return Result();
    }

    public static FieldPosition ConvertGridToField(GridPosition pos, Vector3Int size, Direction dir)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B12;

    B8:
        // cmp w21, #1
        if (ArmCondition.GT) goto B13;

    B9:
        if (w21 == 0) goto B15;
        // cmp w21, #1
        if (ArmCondition.NE) goto B7;

    B11:
        goto B15;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B12:
        UnresolvedCall();
        // cmp w21, #1
        if (ArmCondition.LE) goto B9;

    B13:
        // cmp w21, #2
        if (ArmCondition.EQ) goto B15;
        // cmp w21, #3
        if (ArmCondition.EQ) goto B11;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.InvalidOperationException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B15:
        TailCall(Sekai.Mysekai.FieldUtility.ConvertGridToField);
    }

    public static GridBound ConvertGridToGridBound(GridPosition axis, Vector3Int size)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.FieldUtility.ConvertGridToField(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        CallConstructor<Mysekai.FieldPosition>(/* … */);
        Mysekai.FieldPosition.ToGridPosition(/* … */);
        CallConstructor<Mysekai.GridBound>(/* … */);
        return Result();
    }

    public static GridPosition ConvertPositionToWallPosition(MysekaiLayoutType wallType, GridPosition position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #0x20
        if (ArmCondition.HI) goto B7;
        // cmp w20, #0x10
        if (ArmCondition.EQ) goto B13;
        // cmp w20, #0x20
        if (ArmCondition.NE) goto B12;
        if (w8 != 0) goto B11;
        goto B10;

    B7:
        // cmp w20, #0x40
        if (ArmCondition.EQ) goto B16;
        // cmp w20, #0x80
        if (ArmCondition.NE) goto B12;
        if (w8 != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        goto B20;

    B12:
        return Result();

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

    B20:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        return Result();
    }

    public static GridPosition ConvertWallPositionToPosition(MysekaiLayoutType wallType, GridPosition wallPosition, int siteId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B11;

    B2:
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        if (x22 == 0) goto B12;

    B3:
        MasterDataManager.GetMasterMysekaiSiteLayout(/* … */);
        if (x0 == 0) goto B18;
        // cmp w9, #1
        // cmp w9, #1
        // cmp w20, #0x20
        if (ArmCondition.HI) goto B13;
        // cmp w20, #0x10
        if (ArmCondition.EQ) goto B19;
        // cmp w20, #0x20
        if (ArmCondition.NE) goto B18;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        goto B25;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        if (x22 != 0) goto B3;

    B12:
        UnresolvedCall();

    B13:
        // cmp w20, #0x40
        if (ArmCondition.EQ) goto B22;
        // cmp w20, #0x80
        if (ArmCondition.NE) goto B18;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        goto B25;

    B18:
        goto B26;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        goto B25;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:

    B25:
        CallConstructor<Mysekai.GridPosition>(/* … */);

    B26:
        return Result();
    }

    public static GridBound CreateGridBound(GridPosition from, GridPosition to)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B11;
        Mysekai.GridPosition.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        return Result();

    B11:
        UnresolvedCall();
        Mysekai.GridPosition.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        // cmp w8, w9
        // cmp w8, w9
        // cmp w8, w9
        CallConstructor<Mysekai.GridPosition>(/* … */);
        CallConstructor<Mysekai.GridPosition>(/* … */);
        CallConstructor<Mysekai.GridBound>(/* … */);
        return Result();
    }

    public static Vector3Int GridSizeToVector3Int(MasterMysekaiFixture.MasterGridSize gridSize)
    {
        if (x0 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public static Vector3Int RotateVector3Int(Vector3Int position, Direction direction)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B2:
        if (x0 == 0) goto B11;

    B3:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        // fcmp d8, #0.0
        if (ArmCondition.GE) goto B12;
        // fcmp d0, d1
        if (ArmCondition.NE) goto B15;
        goto B14;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B11:
        UnresolvedCall();

    B12:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B16;

    B14:
        // tst x8, #1
        goto B17;

    B15:
        goto B17;

    B16:

    B17:
        UnresolvedCall();
        // fcmp d8, #0.0
        if (ArmCondition.GE) goto B20;
        // fcmp d0, d1
        if (ArmCondition.NE) goto B23;
        goto B22;

    B20:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B24;

    B22:
        // tst x8, #1
        goto B25;

    B23:
        goto B25;

    B24:

    B25:
        // fcmp d9, d1
        // fcmp d0, d1
        return Result();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.InvalidOperationException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

}
