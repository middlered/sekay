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
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        UnresolvedCall();

    B57:
        // cmp w8, w23
        if (ArmCondition.NE) goto B59;
        // cmp w9, w22
        // ccmp x8, #0, #0, eq
        if (ArmCondition.EQ) goto B50;

    B59:
        // cmp w9, #1
        if (ArmCondition.NE) goto B60;
        goto B61;

    B60:

    B61:
        // cmp w10, #1
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B51;
        if (x8 == 0) goto B50;
        if (x9 == 0) goto B51;
        if (x8 == 0) goto B50;
        // cmp w8, #1
        if (ArmCondition.LT) goto B50;
        // cmp w8, #1
        if (ArmCondition.LT) goto B50;
        // cmp w8, #1
        if (ArmCondition.LT) goto B50;
        goto B68;

    B67:
        // cmp x9, x8
        if (ArmCondition.EQ) goto B50;

    B68:
        goto B70;

    B69:
        // cmp x9, x8
        if (ArmCondition.EQ) goto B67;

    B70:

    B71:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();

    B73:
        if (w8 == 0) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B76;

    B75:
        UnresolvedCall();

    B76:
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        // cmp w25, w8
        if (ArmCondition.HS) goto B38;
        if (x9 == 0) goto B40;
        // cmp w28, w8
        if (ArmCondition.HS) goto B38;
        // cmp w25, w9
        if (ArmCondition.HS) goto B39;
        if (x9 == 0) goto B41;
        // cmp w28, w10
        if (ArmCondition.HS) goto B39;
        if (ArmCondition.NE) goto B71;
        goto B69;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B75;
        goto B76;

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
        goto B84;

    B84:
        // cmp w1, #1
        if (ArmCondition.NE) goto B89;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B51;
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
        if (w8 != 0) goto B88;
        UnresolvedCall();

    B88:
        CP.LogUtility.LogError(/* … */);
        if (ArmCondition.NE) goto B71;
        goto B69;

    B50:
        return;

    B51:
        UnresolvedCall();

    B89:
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();

    B53:
        goto B90;

    B90:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool ContainsKey(GridPosition key)
    {
        Mysekai.TileDataDictionary.IsOutside(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        goto B1;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B4:
        if (x8 == 0) goto B9;

    B5:
        // cmp w9, w10
        if (ArmCondition.HS) goto B10;

    B1:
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
        // Generated implementations: 6, 692 bytes total.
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

    B18:

    B6:
        // cmp w21, w9
        if (ArmCondition.GE) goto B15;

    B7:
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        goto B10;

    B19:
        // cmp w23, w8
        if (ArmCondition.GE) goto B18;

    B10:
        if (x9 == 0) goto B16;
        // cmp w20, w10
        if (ArmCondition.HS) goto B17;
        // cmp w9, #1
        if (ArmCondition.NE) goto B19;
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B19;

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

    B6:
        // cmp w21, w9
        if (ArmCondition.GE) goto B15;

    B7:
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        goto B10;

    B18:
        // cmp w23, w8
        if (ArmCondition.GE) goto B6;

    B10:
        if (x9 == 0) goto B16;
        // cmp w20, w10
        if (ArmCondition.HS) goto B17;
        // cmp w9, #1
        if (ArmCondition.NE) goto B18;
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B18;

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
        if ((w8 & (1UL << 0)) == 0) goto B13;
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
        if (ArmCondition.HS) goto B15;
        Mysekai.TileData.Clear(/* … */);

    B6:
        // cmp x20, w8, sxtw
        if (ArmCondition.GE) goto B13;

    B7:
        if (x9 == 0) goto B14;
        // cmp x20, x10
        if (ArmCondition.HS) goto B15;
        // cmp w9, #1
        if (ArmCondition.NE) goto B6;
        if (x23 == 0) goto B14;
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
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

    B29:
        // cmp x21, x8
        if (ArmCondition.HS) goto B27;
        Mysekai.TileData.Clear(/* … */);

    B31:
        // cmp x21, x8
        if (ArmCondition.GE) goto B26;

    B5:
        if (x8 == 0) goto B28;
        // cmp x21, x9
        if (ArmCondition.HS) goto B27;
        // cmp w8, #1
        if (ArmCondition.NE) goto B31;
        if (x25 == 0) goto B28;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        // cmp x21, x8
        if (ArmCondition.HS) goto B27;
        _ = Mysekai.TileData.IsExists;
        if (w0 == 0) goto B31;
        if (x25 == 0) goto B28;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        // cmp x21, x8
        if (ArmCondition.HS) goto B27;
        _ = Mysekai.TileData.UId;
        if (w9 == 0) goto B40;
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if (w0 == 0) goto B31;
        goto B41;

    B40:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if (w0 == 0) goto B31;

    B41:
        if (x25 == 0) goto B28;
        if (w8 != 0) goto B29;
        UnresolvedCall();
        goto B29;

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

    B65:
        // cmp w20, w8
        if (ArmCondition.HS) goto B49;
        Mysekai.TileData.Clear(/* … */);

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
        goto B50;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B30:
        UnresolvedCall();
        if (x8 == 0) goto B50;

    B52:
        // cmp w20, w9
        if (ArmCondition.HS) goto B49;
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if (x26 == 0) goto B50;
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        // cmp w20, w8
        if (ArmCondition.HS) goto B49;
        _ = Mysekai.TileData.IsExists;
        if (w0 == 0) goto B21;
        if (x26 == 0) goto B50;
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        // cmp w20, w8
        if (ArmCondition.HS) goto B49;
        _ = Mysekai.TileData.UId;
        if (w9 == 0) goto B70;
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if (w0 == 0) goto B21;
        goto B61;

    B70:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B61:
        if (x26 == 0) goto B50;
        if (w8 != 0) goto B65;
        UnresolvedCall();
        goto B65;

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
        if (x20 == 0) goto B52;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B53;

    B8:
        if (w8 == 0) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B53;

    B11:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B53;

    B14:
        // cmp w8, #2
        if (ArmCondition.LS) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B53;

    B17:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B53;

    B20:
        // cmp w8, #4
        if (ArmCondition.LS) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B53;

    B23:
        // cmp w8, #5
        if (ArmCondition.LS) goto B67;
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
        goto B52;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B34;

    B37:
        UnresolvedCall();
        if (x8 == 0) goto B52;

    B38:
        // cmp w20, w9
        if (ArmCondition.HS) goto B67;
        if (x23 == 0) goto B52;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        // cmp w20, w8
        if (ArmCondition.HS) goto B67;
        _ = Mysekai.TileData.IsNull;
        if (w0 == 0) goto B47;
        if ((w8 & (1UL << 0)) == 0) goto B60;
        if ((w8 & (1UL << 0)) == 0) goto B61;

    B58:
        if (x8 != 0) goto B62;
        goto B52;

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

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B58;

    B61:
        UnresolvedCall();
        if (x8 == 0) goto B52;

    B62:
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        Mysekai.TileData.Allocate(/* … */);
        if (x19 == 0) goto B52;
        // cmp w20, w8
        if (ArmCondition.HS) goto B67;

    B47:
        return;

    B67:
        UnresolvedCall();

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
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
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        CP.LogUtility.LogError(/* … */);
        goto B75;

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
        if ((w8 & (1UL << 0)) == 0) goto B64;
        if ((w8 & (1UL << 0)) == 0) goto B65;

    B62:
        if (x8 != 0) goto B66;
        goto B57;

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

    B64:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B62;

    B65:
        UnresolvedCall();
        if (x8 == 0) goto B57;

    B66:
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        Mysekai.TileData.Allocate(/* … */);
        if (x26 == 0) goto B57;
        // cmp w23, w8
        if (ArmCondition.HS) goto B56;

    B47:
        if (x19 == 0) goto B57;
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        // cmp w23, w8
        if (ArmCondition.HS) goto B56;
        Mysekai.TileData.Set(/* … */);

    B75:
        return;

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
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        CP.LogUtility.LogError(/* … */);
        goto B50;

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
        if ((w8 & (1UL << 0)) == 0) goto B43;
        if ((w8 & (1UL << 0)) == 0) goto B44;

    B41:
        if (x8 != 0) goto B45;
        goto B36;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B35:
        UnresolvedCall();
        goto B8;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B44:
        UnresolvedCall();
        if (x8 == 0) goto B36;

    B45:
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        Mysekai.TileData.Allocate(/* … */);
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
        Mysekai.TileData.SetJointData(/* … */);

    B50:
        return;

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
        if ((w8 & (1UL << 0)) == 0) goto B14;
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
