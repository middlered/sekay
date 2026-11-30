// Sekai.Mysekai.GridData
namespace Sekai.Mysekai;

class GridData
{
    public GridData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.TileDataDictionary>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    private void AddGridSizeTileData(int fixtureId, MysekaiUniqueID uId, FixtureLayoutData layoutData, GridPosition min)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B64;
        goto B5;

    B4:

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.GridSize.op_Implicit(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.FieldUtility.ConvertGridSize(/* … */);
        // cmp w8, w0
        if (ArmCondition.GE) goto B63;
        goto B12;

    B11:

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.GridSize.op_Implicit(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        Mysekai.FieldUtility.ConvertGridSize(/* … */);
        // cmp w20, w1
        if (ArmCondition.GE) goto B4;
        goto B19;

    B18:

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        Mysekai.GridSize.op_Implicit(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        Mysekai.FieldUtility.ConvertGridSize(/* … */);
        // cmp w21, w8
        if (ArmCondition.GE) goto B11;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x20 == 0) goto B64;
        if ((w8 & (1UL << 0)) == 0) goto B31;
        if (w8 == 0) goto B32;

    B29:
        // cmp w8, w28
        if (ArmCondition.GT) goto B18;
        goto B33;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B32:
        UnresolvedCall();
        // cmp w8, w28
        if (ArmCondition.GT) goto B18;

    B33:
        if (w8 == 0) goto B36;
        // cmp w8, w28
        if (ArmCondition.LT) goto B18;
        goto B37;

    B36:
        UnresolvedCall();
        // cmp w8, w28
        if (ArmCondition.LT) goto B18;

    B37:
        if (w8 == 0) goto B40;
        // cmp w8, w24
        if (ArmCondition.GT) goto B18;
        goto B41;

    B40:
        UnresolvedCall();
        // cmp w8, w24
        if (ArmCondition.GT) goto B18;

    B41:
        if (w8 == 0) goto B44;
        // cmp w8, w24
        if (ArmCondition.LT) goto B18;
        goto B45;

    B44:
        UnresolvedCall();
        // cmp w8, w24
        if (ArmCondition.LT) goto B18;

    B45:
        if (w8 == 0) goto B48;
        // cmp w8, w11
        if (ArmCondition.GT) goto B18;
        goto B49;

    B48:
        UnresolvedCall();
        // cmp w8, w11
        if (ArmCondition.GT) goto B18;

    B49:
        if (w8 == 0) goto B52;
        // cmp w8, w11
        if (ArmCondition.LT) goto B18;
        goto B53;

    B52:
        UnresolvedCall();
        // cmp w8, w11
        if (ArmCondition.LT) goto B18;

    B53:
        if ((w8 & (1UL << 0)) == 0) goto B57;
        if (w8 == 0) goto B58;

    B55:
        if (x8 != 0) goto B59;
        goto B64;

    B57:
        UnresolvedCall();
        if (w8 != 0) goto B55;

    B58:
        UnresolvedCall();
        if (x8 == 0) goto B64;

    B59:
        // cmp w9, w10
        if (ArmCondition.HS) goto B65;
        if (w8 == 0) goto B18;
        if (x0 == 0) goto B64;
        Mysekai.TileDataDictionary.TryAdd(/* … */);
        goto B18;

    B63:
        return;

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();
    }

    private void AddJointData(GridPosition key, MysekaiUniqueID uid)
    {
        if (x0 == 0) goto B5;
        Mysekai.TileDataDictionary.ContainsKey(/* … */);
        if (w0 == 0) goto B4;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.TileDataDictionary.TryAddJointData);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void AddJointData(int fixtureId, MysekaiUniqueID uId, FixtureLayoutData layoutData)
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
        if (x19 == 0) goto B82;
        if (x0 == 0) goto B82;
        Mysekai.TileDataDictionary.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x0 == 0) goto B82;
        Mysekai.TileDataDictionary.GetValue(/* … */);
        if (w8 == 0) goto B23;
        _ = Mysekai.TileData.IsExists;
        if (w0 == 0) goto B24;

    B8:
        Mysekai.ValueObjectConvertExtensions.ToVector3Int(/* … */);
        UnresolvedCall();
        goto B10;

    B9:
        Mysekai.ValueObjectConvertExtensions.ToVector3Int(/* … */);
        UnresolvedCall();

    B10:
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
        return;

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
        _ = Mysekai.TileData.IsExists;
        if (w0 != 0) goto B8;

    B24:
        if (x0 == 0) goto B82;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B82;
        Mysekai.TileDataDictionary.ContainsKey(/* … */);
        if (w0 == 0) goto B29;
        if (x0 == 0) goto B82;
        Mysekai.TileDataDictionary.TryAdd(/* … */);

    B29:
        goto B31;

    B30:

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        Mysekai.GridSize.op_Implicit(/* … */);
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        Mysekai.FieldUtility.ConvertGridSize(/* … */);
        // cmp w27, w0
        if (ArmCondition.GE) goto B18;
        goto B38;

    B37:

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        Mysekai.GridSize.op_Implicit(/* … */);
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        Mysekai.FieldUtility.ConvertGridSize(/* … */);
        // cmp w21, w1
        if (ArmCondition.GE) goto B30;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x26 == 0) goto B82;
        if ((w8 & (1UL << 0)) == 0) goto B50;
        if (w8 == 0) goto B51;

    B48:
        // cmp w8, w27
        if (ArmCondition.GT) goto B37;
        goto B52;

    B50:
        UnresolvedCall();
        if (w8 != 0) goto B48;

    B51:
        UnresolvedCall();
        // cmp w8, w27
        if (ArmCondition.GT) goto B37;

    B52:
        if (w8 == 0) goto B55;
        // cmp w8, w27
        if (ArmCondition.LT) goto B37;
        goto B56;

    B55:
        UnresolvedCall();
        // cmp w8, w27
        if (ArmCondition.LT) goto B37;

    B56:
        if (w8 == 0) goto B59;
        // cmp w8, w28
        if (ArmCondition.GT) goto B37;
        goto B60;

    B59:
        UnresolvedCall();
        // cmp w8, w28
        if (ArmCondition.GT) goto B37;

    B60:
        if (w8 == 0) goto B63;
        // cmp w8, w28
        if (ArmCondition.LT) goto B37;
        goto B64;

    B63:
        UnresolvedCall();
        // cmp w8, w28
        if (ArmCondition.LT) goto B37;

    B64:
        if (w8 == 0) goto B67;
        // cmp w8, w11
        if (ArmCondition.GT) goto B37;
        goto B68;

    B67:
        UnresolvedCall();
        // cmp w8, w11
        if (ArmCondition.GT) goto B37;

    B68:
        if (w8 == 0) goto B71;
        // cmp w8, w11
        if (ArmCondition.LT) goto B37;
        goto B72;

    B71:
        UnresolvedCall();
        // cmp w8, w11
        if (ArmCondition.LT) goto B37;

    B72:
        if ((w8 & (1UL << 0)) == 0) goto B76;
        if (w8 == 0) goto B77;

    B74:
        if (x8 != 0) goto B78;
        goto B82;

    B76:
        UnresolvedCall();
        if (w8 != 0) goto B74;

    B77:
        UnresolvedCall();
        if (x8 == 0) goto B82;

    B78:
        // cmp w9, w10
        if (ArmCondition.HS) goto B83;
        if (w8 == 0) goto B37;
        if (x0 == 0) goto B82;
        Mysekai.TileDataDictionary.TryAddJointData(/* … */);
        goto B37;

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();
    }

    private void AddTileData(int fixtureId, MysekaiUniqueID uId, FixtureLayoutData layoutData, GridPosition key)
    {
        if (x0 == 0) goto B5;
        Mysekai.TileDataDictionary.ContainsKey(/* … */);
        if (w0 == 0) goto B4;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.TileDataDictionary.TryAdd);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void AddTileData(int fixtureId, MysekaiUniqueID uId, FixtureLayoutData layoutData, List<GridBound> addUsingGridBoundList)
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

    B2:
        if (x23 == 0) goto B31;
        Mysekai.BitUtility.HasAnyFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.FieldUtility.ConvertPositionToWallPosition(/* … */);
        Mysekai.GridSize.op_Implicit(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureLayoutData>(/* … */);
        if (x23 == 0) goto B31;
        Mysekai.FixtureLayoutData.InitializeTiles(/* … */);

    B8:
        if (x0 == 0) goto B31;
        Mysekai.TileDataDictionary.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if (x0 == 0) goto B31;
        Mysekai.TileDataDictionary.GetValue(/* … */);
        if (w8 == 0) goto B27;
        _ = Mysekai.TileData.IsExists;
        if (w0 == 0) goto B28;

    B13:
        Mysekai.ValueObjectConvertExtensions.ToVector3Int(/* … */);
        UnresolvedCall();
        goto B15;

    B14:
        Mysekai.ValueObjectConvertExtensions.ToVector3Int(/* … */);
        UnresolvedCall();

    B15:
        System.String.Format(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B17:
        if (w8 == 0) goto B25;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        goto B30;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B27:
        UnresolvedCall();
        _ = Mysekai.TileData.IsExists;
        if (w0 != 0) goto B13;

    B28:
        if (x0 == 0) goto B31;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        Mysekai.GridData.AddGridSizeTileData(/* … */);
        Mysekai.GridData.AddUsingGridTileData(/* … */);

    B30:
        return;

    B31:
        UnresolvedCall();
    }

    private void AddUsingGridTileData(int fixtureId, MysekaiUniqueID uId, FixtureLayoutData layoutData, List<GridBound> addUsingGridBoundList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B61;
        if (x23 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B60;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 == 0) goto B17;
        if (w8 == 0) goto B18;

    B15:
        // cmp w19, #0
        if (w8 != 0) goto B21;
        goto B20;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B18:
        UnresolvedCall();
        // cmp w19, #0
        if (w8 == 0) goto B58;
        if (w8 != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        // cmp w21, w26
        // cmp w20, w25
        if (x8 == 0) goto B64;
        // cmp w19, #0
        goto B24;

    B23:
        // cmp w10, w9
        if (ArmCondition.EQ) goto B5;

    B24:
        goto B26;

    B25:
        if (ArmCondition.EQ) goto B23;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x28 == 0) goto B62;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        // cmp w8, w20
        if (ArmCondition.GT) goto B25;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        // cmp w8, w20
        if (ArmCondition.LT) goto B25;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        // cmp w8, w24
        if (ArmCondition.GT) goto B25;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        // cmp w8, w24
        if (ArmCondition.LT) goto B25;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        // cmp w8, w19
        if (ArmCondition.GT) goto B25;
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        // cmp w8, w19
        if (ArmCondition.LT) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();

    B51:
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        if (x8 == 0) goto B62;
        // cmp w9, w10
        if (ArmCondition.HS) goto B63;
        if (w8 == 0) goto B25;
        if (x0 == 0) goto B62;
        Mysekai.TileDataDictionary.TryAdd(/* … */);
        goto B25;

    B58:
        UnresolvedCall();
        if (w8 != 0) goto B21;
        goto B20;

    B60:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B61:
        return;

    B62:
        UnresolvedCall();
        goto B82;

    B63:
        UnresolvedCall();
        goto B82;

    B64:
        UnresolvedCall();
        goto B82;

    B65:
        UnresolvedCall();
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B61;
        UnresolvedCall();

    B77:
        goto B79;

    B79:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B81;
        UnresolvedCall();

    B81:
        UnresolvedCall();

    B82:
        UnresolvedCall();
    }

    public GridData Clone()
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
        UnresolvedCall();
        CallConstructor<Mysekai.GridData>(/* … */);
        if (x24 == 0) goto B66;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.GridBound.Clone(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.TileDataDictionary>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B66;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();

    B9:
        if (x25 == 0) goto B62;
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
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if (x25 == 0) goto B63;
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
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        _ = Mysekai.TileData.LayoutData;
        if (x0 == 0) goto B33;
        Mysekai.GridSize.op_Implicit(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureLayoutData>(/* … */);

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B37;
        goto B38;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        _ = Mysekai.TileData.FixtureId;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B49;
        goto B50;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B50;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
        _ = Mysekai.TileData.UId;
        if (x26 == 0) goto B64;
        Mysekai.TileDataDictionary.TryAdd(/* … */);
        goto B9;

    B52:
        if (x21 == 0) goto B60;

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
        if (x20 != 0) goto B67;
        return Result();

    B62:
        UnresolvedCall();
        goto B65;

    B63:
        UnresolvedCall();
        goto B65;

    B64:
        UnresolvedCall();

    B65:

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;

    B83:
        // cmp w1, #1
        if (ArmCondition.NE) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B53;
        goto B60;

    B87:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public TileData GetTileData(GridPosition gridPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        Mysekai.TileDataDictionary.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.TileDataDictionary.GetValue);

    B6:
        if (w8 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public void RemoveAllTileData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        Mysekai.TileDataDictionary.RemoveAllTileData(/* … */);
        if (x0 == 0) goto B5;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear);

    B5:
        UnresolvedCall();
    }

    public void RemoveJointData(GridPosition min, Vector3Int size, MysekaiUniqueID uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B28;
        Mysekai.TileDataDictionary.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if (x0 == 0) goto B28;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;

    B8:

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x0 == 0) goto B28;
        Mysekai.TileDataDictionary.RemoveJointData(/* … */);
        if (ArmCondition.NE) goto B9;
        // cmp w26, w8
        if (ArmCondition.NE) goto B8;
        goto B23;

    B15:
        Mysekai.ValueObjectConvertExtensions.ToVector3Int(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B17:
        if (w8 == 0) goto B26;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);

    B23:
        return;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B28:
        UnresolvedCall();
    }

    public void RemoveTileData(MysekaiUniqueID uniqueID)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.TileDataDictionary.RemoveTileData);

    B5:
        UnresolvedCall();
    }

    public void RemoveTileData(MysekaiUniqueID uniqueID, GridBound bound)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.TileDataDictionary.RemoveTileData(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void SetupGridData(MysekaiLayoutType layoutType, Vector3Int size)
    {
        if (x0 == 0) goto B13;
        Mysekai.TileDataDictionary.Allocate(/* … */);
        // cmp w23, #0
        // cmp w8, #1
        // cmp w20, #0
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        // cmp w28, #1
        if (ArmCondition.LT) goto B12;
        goto B5;

    B4:
        // cmp w24, w21
        if (ArmCondition.GE) goto B12;

    B5:
        goto B7;

    B6:
        // cmp w26, w28
        if (ArmCondition.EQ) goto B4;

    B7:
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B9:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x23 == 0) goto B13;
        Mysekai.TileDataDictionary.TryAdd(/* … */);
        // cmp w27, w8
        if (ArmCondition.LT) goto B9;
        goto B6;

    B12:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        CallConstructor<Mysekai.GridPosition>(/* … */);
        CallConstructor<Mysekai.GridBound>(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    public HashSet<MysekaiUniqueID> get_FixtureUIDList()
    {
        return Result();
    }

    public GridBound get_GridBound()
    {
        return Result();
    }

    public MysekaiLayoutType get_LayoutType()
    {
        return Result();
    }

    public Vector3Int get_TileCount()
    {
        return Result();
    }

    public TileDataDictionary get_TileList()
    {
        return Result();
    }

    private void set_FixtureUIDList(HashSet<MysekaiUniqueID> value)
    {
        TailCall(Unresolved);
    }

    private void set_GridBound(GridBound value)
    {
        return;
    }

    private void set_LayoutType(MysekaiLayoutType value)
    {
        return;
    }

    private void set_TileCount(Vector3Int value)
    {
        return;
    }

    private void set_TileList(TileDataDictionary value)
    {
        TailCall(Unresolved);
    }

}
