// Sekai.Mysekai.TileDataDictionary
namespace Sekai.Mysekai;

class TileDataDictionary
{
    public TileDataDictionary()
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (x8 == 0) goto B13;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B3:
        if (w8 == 0) goto B15;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B8:
        if (w8 == 0) goto B18;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B15:
        UnresolvedCall();
        goto B4;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B18:
        UnresolvedCall();
        goto B9;
    }

    public TileDataDictionary(TileDataDictionary dict)
    {
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if (x8 == 0) goto B26;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B3:
        if (w8 == 0) goto B28;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B8:
        if (w8 == 0) goto B31;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B32;
        Mysekai.TileDataDictionary.Allocate(/* … */);
        if (x8 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;

    B15:
        if (x9 == 0) goto B32;
        // cmp x8, x10
        if (ArmCondition.HS) goto B33;
        if (x10 == 0) goto B32;
        // cmp x8, x11
        if (ArmCondition.HS) goto B33;
        if (x9 == 0) goto B32;
        // cmp x8, x10
        if (ArmCondition.HS) goto B33;
        if (x10 == 0) goto B32;
        // cmp x8, x11
        if (ArmCondition.HS) goto B33;
        // cmp x8, x9
        if (ArmCondition.LT) goto B15;

    B24:
        return Result();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B28:
        UnresolvedCall();
        goto B4;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B31:
        UnresolvedCall();
        goto B9;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
    }

    private void Allocate(Vector3Int tileCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, w23
        if (ArmCondition.NE) goto B4;
        // cmp w9, w22
        // ccmp w8, w20, #0, eq
        if (ArmCondition.EQ) goto B50;

    B4:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        goto B7;

    B6:
        // cmp w23, #0

    B7:
        // cmp w22, #0
        // cmp w9, #1
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B51;
        if (x8 == 0) goto B50;
        if (x28 == 0) goto B51;
        if (x8 == 0) goto B50;
        // cmp w8, #1
        if (ArmCondition.LT) goto B50;
        // cmp w8, #1
        if (ArmCondition.LT) goto B50;
        // cmp w8, #1
        if (ArmCondition.LT) goto B50;
        goto B18;

    B17:
        // cmp x9, x8
        if (ArmCondition.EQ) goto B50;

    B18:
        goto B20;

    B19:
        // cmp x10, x8
        if (ArmCondition.EQ) goto B17;

    B20:

    B21:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (w8 == 0) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        // cmp w27, w8
        if (ArmCondition.HS) goto B38;
        if (x10 == 0) goto B40;
        // cmp w24, w8
        if (ArmCondition.HS) goto B38;
        // cmp w27, w10
        if (ArmCondition.HS) goto B39;
        if (x10 == 0) goto B41;
        // cmp w24, w11
        if (ArmCondition.HS) goto B39;
        // cmp x8, x21
        if (ArmCondition.NE) goto B21;
        goto B19;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B38:
        UnresolvedCall();
        goto B53;

    B39:
        UnresolvedCall();
        goto B53;

    B40:
        UnresolvedCall();
        goto B53;

    B41:
        UnresolvedCall();
        goto B53;
        goto B43;

    B43:
        // cmp w1, #1
        if (ArmCondition.NE) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B51;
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
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        CP.LogUtility.LogError(/* … */);
        // cmp x8, x21
        if (ArmCondition.NE) goto B21;
        goto B19;

    B50:
        return;

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();

    B53:
        goto B54;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool ContainsKey(GridPosition key)
    {
        Mysekai.TileDataDictionary.IsOutside(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B4:
        if (x8 == 0) goto B9;

    B5:
        // cmp w9, w10
        if (ArmCondition.HS) goto B10;
        // cmp w8, #0
        return Result();

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        if (x8 != 0) goto B5;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public IEnumerator<KeyValuePair<GridPosition, TileData>> GetEnumerator()
    {
        // Generated implementations: 6, 688 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private static GridPosition GetGroundPosition(int xIndex, int zIndex, int minPositionX, int minPositionZ)
    {
        CallConstructor<Mysekai.GridPosition>(/* … */);
        return Result();
    }

    private static int GetIndex(GridPosition position, Vector3Int minPosition, Vector3Int gridSize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    private static int GetIndex(int xi, int yi, int zi, Vector3Int size)
    {
        return Result();
    }

    private static GridPosition GetPosition(Vector3Int index, Vector3Int minPosition)
    {
        CallConstructor<Mysekai.GridPosition>(/* … */);
        return Result();
    }

    public HashSet<GridPosition> GetTilesOnGroundAsList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w9, #1
        if (ArmCondition.LT) goto B15;
        goto B7;

    B5:

    B6:
        // cmp w21, w9
        if (ArmCondition.GE) goto B15;

    B7:
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        goto B10;

    B9:
        // cmp w23, w8
        if (ArmCondition.GE) goto B5;

    B10:
        if (x9 == 0) goto B16;
        // cmp w10, w11
        if (ArmCondition.HS) goto B17;
        if (w9 == 0) goto B9;
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B9;

    B15:
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    public HashSet<GridPosition> GetTilesOnWallAsList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w9, #1
        if (ArmCondition.LT) goto B15;
        goto B7;

    B5:

    B6:
        // cmp w21, w9
        if (ArmCondition.GE) goto B15;

    B7:
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        goto B10;

    B9:
        // cmp w23, w8
        if (ArmCondition.GE) goto B5;

    B10:
        if (x9 == 0) goto B16;
        // cmp w10, w11
        if (ArmCondition.HS) goto B17;
        if (w9 == 0) goto B9;
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B9;

    B15:
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    public TileData GetValue(GridPosition p)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B11;

    B6:
        // cmp w9, w10
        if (ArmCondition.HS) goto B12;
        if (w8 == 0) goto B13;
        if (x8 == 0) goto B11;
        // cmp w9, w11
        if (ArmCondition.HS) goto B12;
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.KeyNotFoundException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private static GridPosition GetWallPosition(int xi, int yi, int minPositionX, int minPositionY)
    {
        CallConstructor<Mysekai.GridPosition>(/* … */);
        return Result();
    }

    private bool IsOutside(GridPosition key)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // cmp w8, w22
        if (ArmCondition.LE) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // cmp w8, w22
        if (ArmCondition.GT) goto B3;

    B6:
        if (w8 == 0) goto B9;
        // cmp w8, w22
        if (ArmCondition.GE) goto B10;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        // cmp w8, w22
        if (ArmCondition.LT) goto B8;

    B10:
        if (w8 == 0) goto B13;
        // cmp w8, w22
        if (ArmCondition.LE) goto B14;

    B12:
        return Result();

    B13:
        UnresolvedCall();
        // cmp w8, w22
        if (ArmCondition.GT) goto B12;

    B14:
        if (w8 == 0) goto B17;
        // cmp w8, w22
        if (ArmCondition.GE) goto B18;

    B16:
        return Result();

    B17:
        UnresolvedCall();
        // cmp w8, w22
        if (ArmCondition.LT) goto B16;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        // cmp w8, w20
        if (ArmCondition.LE) goto B22;
        return Result();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        // cmp w8, w20
        return Result();
    }

    public void RemoveAllTileData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B7;

    B4:
        // cmp x20, x8
        if (ArmCondition.HS) goto B14;
        Mysekai.TileData.Clear(/* … */);

    B6:
        // cmp x20, w8, sxtw
        if (ArmCondition.GE) goto B13;

    B7:
        if (x9 == 0) goto B15;
        // cmp x20, x10
        if (ArmCondition.HS) goto B14;
        if (w9 == 0) goto B6;
        if (x23 == 0) goto B15;
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public void RemoveJointData(GridPosition p, MysekaiUniqueID uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.TileDataDictionary.IsOutside(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B5:
        if (x8 != 0) goto B9;
        goto B17;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        if (x8 == 0) goto B17;

    B9:
        // cmp w21, w9
        if (ArmCondition.HS) goto B18;
        if (w8 == 0) goto B16;
        if (x20 == 0) goto B17;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        // cmp w21, w8
        if (ArmCondition.HS) goto B18;
        TailCall(Sekai.Mysekai.TileData.RemoveJointData);

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    public void RemoveTileData(MysekaiUniqueID uniqueID)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;
        goto B5;

    B4:
        // cmp x22, x8
        if (ArmCondition.GE) goto B26;

    B5:
        if (x8 == 0) goto B27;
        // cmp x22, x9
        if (ArmCondition.HS) goto B28;
        if (w8 == 0) goto B4;
        if (x21 == 0) goto B27;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        // cmp x22, x8
        if (ArmCondition.HS) goto B28;
        _ = Mysekai.TileData.IsExists;
        if (w0 == 0) goto B4;
        if (x21 == 0) goto B27;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        // cmp x22, x8
        if (ArmCondition.HS) goto B28;
        _ = Mysekai.TileData.UId;
        if (w8 == 0) goto B20;
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if (w0 == 0) goto B4;
        goto B21;

    B20:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if (w0 == 0) goto B4;

    B21:
        if (x21 == 0) goto B27;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        // cmp x22, x8
        if (ArmCondition.HS) goto B28;
        Mysekai.TileData.Clear(/* … */);
        goto B4;

    B26:
        return;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    public void RemoveTileData(MysekaiUniqueID uniqueID, GridBound bound)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        goto B6;

    B5:

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmp w23, w8
        if (ArmCondition.GT) goto B48;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        goto B13;

    B12:

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        // cmp w24, w8
        if (ArmCondition.GT) goto B5;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        goto B22;

    B21:

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        // cmp w25, w8
        if (ArmCondition.GT) goto B12;
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B29;
        if (w8 == 0) goto B30;

    B27:
        if (x8 != 0) goto B52;
        goto B49;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B30:
        UnresolvedCall();
        if (x8 == 0) goto B49;

    B52:
        // cmp w20, w9
        if (ArmCondition.HS) goto B50;
        if (w8 == 0) goto B21;
        if (x26 == 0) goto B49;
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        // cmp w20, w8
        if (ArmCondition.HS) goto B50;
        _ = Mysekai.TileData.IsExists;
        if (w0 == 0) goto B21;
        if (x26 == 0) goto B49;
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        // cmp w20, w8
        if (ArmCondition.HS) goto B50;
        _ = Mysekai.TileData.UId;
        if (w8 == 0) goto B60;
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if (w0 == 0) goto B21;
        goto B61;

    B60:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B61:
        if (x26 == 0) goto B49;
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        // cmp w20, w8
        if (ArmCondition.HS) goto B50;
        Mysekai.TileData.Clear(/* … */);
        goto B21;

    B48:
        return;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
    }

    public void Resize(Vector3Int tileCount)
    {
        TailCall(Sekai.Mysekai.TileDataDictionary.Allocate);
    }

    public void TryAdd(GridPosition p)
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
        Mysekai.TileDataDictionary.IsOutside(/* … */);
        if (w0 == 0) goto B32;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B54;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B53;

    B8:
        if (w8 == 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B53;

    B11:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B53;

    B14:
        // cmp w8, #2
        if (ArmCondition.LS) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B53;

    B17:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B53;

    B20:
        // cmp w8, #4
        if (ArmCondition.LS) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B53;

    B23:
        // cmp w8, #5
        if (ArmCondition.LS) goto B52;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B48;
        if ((w8 & (1UL << 0)) == 0) goto B49;

    B26:
        if (w8 == 0) goto B50;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CP.LogUtility.LogError(/* … */);
        goto B47;

    B32:
        if ((w8 & (1UL << 0)) == 0) goto B36;
        if (w8 == 0) goto B37;

    B34:
        if (x8 != 0) goto B38;
        goto B54;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B34;

    B37:
        UnresolvedCall();
        if (x8 == 0) goto B54;

    B38:
        // cmp w20, w9
        if (ArmCondition.HS) goto B52;
        if (x22 == 0) goto B54;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        // cmp w20, w8
        if (ArmCondition.HS) goto B52;
        _ = Mysekai.TileData.IsNull;
        if (w0 == 0) goto B47;
        Mysekai.TileDataFactory.Create(/* … */);
        if (x19 == 0) goto B54;
        // cmp w20, w8
        if (ArmCondition.HS) goto B52;

    B47:
        return;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B49:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();

    B54:
        UnresolvedCall();
    }

    public void TryAdd(GridPosition p, int fixtureId, MysekaiUniqueID uId, FixtureLayoutData layoutData)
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
        Mysekai.TileDataDictionary.IsOutside(/* … */);
        if (w0 == 0) goto B32;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B57;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B58;

    B8:
        if (w8 == 0) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B58;

    B11:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B58;

    B14:
        // cmp w8, #2
        if (ArmCondition.LS) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B58;

    B17:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B58;

    B20:
        // cmp w8, #4
        if (ArmCondition.LS) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B58;

    B23:
        // cmp w8, #5
        if (ArmCondition.LS) goto B56;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B52;
        if ((w8 & (1UL << 0)) == 0) goto B53;

    B26:
        if (w8 == 0) goto B54;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CP.LogUtility.LogError(/* … */);
        return;

    B32:
        if ((w8 & (1UL << 0)) == 0) goto B36;
        if (w8 == 0) goto B37;

    B34:
        if (x8 != 0) goto B38;
        goto B57;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B34;

    B37:
        UnresolvedCall();
        if (x8 == 0) goto B57;

    B38:
        // cmp w23, w9
        if (ArmCondition.HS) goto B56;
        if (x20 == 0) goto B57;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        // cmp w23, w8
        if (ArmCondition.HS) goto B56;
        _ = Mysekai.TileData.IsNull;
        if (w0 == 0) goto B47;
        Mysekai.TileDataFactory.Create(/* … */);
        if (x20 == 0) goto B57;
        // cmp w23, w8
        if (ArmCondition.HS) goto B56;

    B47:
        if (x19 == 0) goto B57;
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        // cmp w23, w8
        if (ArmCondition.HS) goto B56;
        TailCall(Sekai.Mysekai.TileData.Set);

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B53:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void TryAddJointData(GridPosition p, MysekaiUniqueID uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.TileDataDictionary.IsOutside(/* … */);
        if (w0 == 0) goto B13;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B7:
        if (w8 == 0) goto B35;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B18;

    B15:
        if (x8 != 0) goto B19;
        goto B36;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B18:
        UnresolvedCall();
        if (x8 == 0) goto B36;

    B19:
        // cmp w21, w9
        if (ArmCondition.HS) goto B37;
        if (x24 == 0) goto B36;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        // cmp w21, w8
        if (ArmCondition.HS) goto B37;
        _ = Mysekai.TileData.IsNull;
        if (w0 == 0) goto B28;
        Mysekai.TileDataFactory.Create(/* … */);
        if (x24 == 0) goto B36;
        // cmp w21, w8
        if (ArmCondition.HS) goto B37;

    B28:
        if (x20 == 0) goto B36;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        // cmp w21, w8
        if (ArmCondition.HS) goto B37;
        TailCall(Sekai.Mysekai.TileData.SetJointData);

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B35:
        UnresolvedCall();
        goto B8;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
    }

    public bool TryGetValue(GridPosition p, out TileData o)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.TileDataDictionary.IsOutside(/* … */);
        if (w0 != 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B5:
        if (x8 != 0) goto B9;
        goto B18;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        if (x8 == 0) goto B18;

    B9:
        // cmp w9, w10
        if (ArmCondition.HS) goto B19;
        if (w8 == 0) goto B14;
        if (x8 == 0) goto B18;
        // cmp w9, w11
        if (ArmCondition.HS) goto B19;
        goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:

    B17:
        return Result();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    public int get_ArrayLength()
    {
        return Result();
    }

    public Vector3Int get_Size()
    {
        return Result();
    }

    private void set_ArrayLength(int value)
    {
        return;
    }

    private void set_Size(Vector3Int value)
    {
        return;
    }

}
