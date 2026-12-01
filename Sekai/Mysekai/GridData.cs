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
        if (x19 == 0) goto B93;
        goto B5;

    B4:

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();

    B67:
        Mysekai.GridSize.op_Implicit(/* … */);
        if (w9 != 0) goto B69;
        UnresolvedCall();

    B69:
        Mysekai.FieldUtility.ConvertGridSize(/* … */);
        // cmp w8, w0
        if (ArmCondition.GE) goto B63;
        goto B19;

    B18:

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();

    B71:
        Mysekai.GridSize.op_Implicit(/* … */);
        if (w9 != 0) goto B73;
        UnresolvedCall();

    B73:
        Mysekai.FieldUtility.ConvertGridSize(/* … */);
        // cmp w21, w1
        if (ArmCondition.GE) goto B4;
        goto B77;

    B75:
        Mysekai.TileDataDictionary.TryAdd(/* … */);

    B76:

    B77:
        if ((w8 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();

    B79:
        Mysekai.GridSize.op_Implicit(/* … */);
        if (w9 != 0) goto B81;
        UnresolvedCall();

    B81:
        Mysekai.FieldUtility.ConvertGridSize(/* … */);
        // cmp w24, w8
        if (ArmCondition.GE) goto B18;
        if (w8 != 0) goto B82;
        UnresolvedCall();

    B82:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x26 == 0) goto B93;
        if ((w8 & (1UL << 0)) == 0) goto B31;
        if (w8 == 0) goto B84;

    B83:
        // cmp w8, w22
        if (ArmCondition.GT) goto B76;
        goto B33;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B83;

    B84:
        UnresolvedCall();
        // cmp w8, w22
        if (ArmCondition.GT) goto B76;

    B33:
        if (w8 == 0) goto B86;
        // cmp w8, w22
        if (ArmCondition.LT) goto B76;
        goto B37;

    B86:
        UnresolvedCall();
        // cmp w8, w22
        if (ArmCondition.LT) goto B76;

    B37:
        if (w8 == 0) goto B88;
        // cmp w8, w27
        if (ArmCondition.GT) goto B76;
        goto B41;

    B88:
        UnresolvedCall();
        // cmp w8, w27
        if (ArmCondition.GT) goto B76;

    B41:
        if (w8 == 0) goto B90;
        // cmp w8, w27
        if (ArmCondition.LT) goto B76;
        goto B45;

    B90:
        UnresolvedCall();
        // cmp w8, w27
        if (ArmCondition.LT) goto B76;

    B45:
        if (w8 == 0) goto B48;
        // cmp w8, w11
        if (ArmCondition.GT) goto B76;
        goto B49;

    B48:
        UnresolvedCall();
        // cmp w8, w11
        if (ArmCondition.GT) goto B76;

    B49:
        if (w8 == 0) goto B52;
        // cmp w8, w11
        if (ArmCondition.LT) goto B76;
        goto B53;

    B52:
        UnresolvedCall();
        // cmp w8, w11
        if (ArmCondition.LT) goto B76;

    B53:
        if ((w8 & (1UL << 0)) == 0) goto B57;
        if (w8 == 0) goto B58;

    B55:
        if (x8 != 0) goto B59;
        goto B93;

    B57:
        UnresolvedCall();
        if (w8 != 0) goto B55;

    B58:
        UnresolvedCall();
        if (x8 == 0) goto B93;

    B59:
        // cmp w9, w10
        if (ArmCondition.HS) goto B64;
        // cmp w8, #1
        if (ArmCondition.NE) goto B76;
        if (x0 != 0) goto B75;

    B93:
        UnresolvedCall();

    B63:
        return;

    B64:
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
        if ((w0 & (1UL << 0)) == 0) goto B86;
        if (x0 == 0) goto B82;
        Mysekai.TileDataDictionary.GetValue(/* … */);
        if (w8 == 0) goto B23;
        _ = Mysekai.TileData.IsExists;
        if (w0 == 0) goto B24;

    B84:
        Mysekai.ValueObjectConvertExtensions.ToVector3Int(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B118;
        if ((w8 & (1UL << 0)) == 0) goto B119;

    B12:
        if (w8 == 0) goto B120;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B85;
        UnresolvedCall();

    B85:
        goto B94;

    B86:
        Mysekai.ValueObjectConvertExtensions.ToVector3Int(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B88:
        if (w8 == 0) goto B21;

    B89:
        if ((w8 & (1UL << 0)) != 0) goto B91;

    B90:
        UnresolvedCall();

    B91:
        if (w8 != 0) goto B93;
        UnresolvedCall();

    B93:

    B94:
        CP.LogUtility.LogError(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B88;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B89;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B90;
        goto B91;

    B23:
        UnresolvedCall();
        _ = Mysekai.TileData.IsExists;
        if (w0 != 0) goto B84;

    B24:
        if (x0 == 0) goto B82;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B82;
        Mysekai.TileDataDictionary.ContainsKey(/* … */);
        if (w0 == 0) goto B95;
        if (x0 == 0) goto B82;
        Mysekai.TileDataDictionary.TryAdd(/* … */);

    B95:
        goto B38;

    B37:

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B96;
        UnresolvedCall();

    B96:
        Mysekai.GridSize.op_Implicit(/* … */);
        if (w9 != 0) goto B98;
        UnresolvedCall();

    B98:
        Mysekai.FieldUtility.ConvertGridSize(/* … */);
        // cmp w26, w0
        if (ArmCondition.GE) goto B18;
        goto B102;

    B100:
        Mysekai.TileDataDictionary.TryAddJointData(/* … */);

    B101:

    B102:
        if ((w8 & (1UL << 0)) != 0) goto B104;
        UnresolvedCall();

    B104:
        Mysekai.GridSize.op_Implicit(/* … */);
        if (w9 != 0) goto B106;
        UnresolvedCall();

    B106:
        Mysekai.FieldUtility.ConvertGridSize(/* … */);
        // cmp w21, w1
        if (ArmCondition.GE) goto B37;
        if (w8 != 0) goto B107;
        UnresolvedCall();

    B107:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x25 == 0) goto B82;
        if ((w8 & (1UL << 0)) == 0) goto B50;
        if (w8 == 0) goto B109;

    B108:
        // cmp w8, w20
        if (ArmCondition.GT) goto B101;
        goto B52;

    B50:
        UnresolvedCall();
        if (w8 != 0) goto B108;

    B109:
        UnresolvedCall();
        // cmp w8, w20
        if (ArmCondition.GT) goto B101;

    B52:
        if (w8 == 0) goto B111;
        // cmp w8, w20
        if (ArmCondition.LT) goto B101;
        goto B56;

    B111:
        UnresolvedCall();
        // cmp w8, w20
        if (ArmCondition.LT) goto B101;

    B56:
        if (w8 == 0) goto B113;
        // cmp w8, w22
        if (ArmCondition.GT) goto B101;
        goto B60;

    B113:
        UnresolvedCall();
        // cmp w8, w22
        if (ArmCondition.GT) goto B101;

    B60:
        if (w8 == 0) goto B115;
        // cmp w8, w22
        if (ArmCondition.LT) goto B101;
        goto B64;

    B115:
        UnresolvedCall();
        // cmp w8, w22
        if (ArmCondition.LT) goto B101;

    B64:
        if (w8 == 0) goto B67;
        // cmp w8, w11
        if (ArmCondition.GT) goto B101;
        goto B68;

    B67:
        UnresolvedCall();
        // cmp w8, w11
        if (ArmCondition.GT) goto B101;

    B68:
        if (w8 == 0) goto B71;
        // cmp w8, w11
        if (ArmCondition.LT) goto B101;
        goto B72;

    B71:
        UnresolvedCall();
        // cmp w8, w11
        if (ArmCondition.LT) goto B101;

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
        // cmp w8, #1
        if (ArmCondition.NE) goto B101;
        if (x0 != 0) goto B100;

    B82:
        UnresolvedCall();

    B118:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B119:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B120:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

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
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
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
        if ((w9 & (1UL << 0)) != 0) goto B84;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B84:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B85;
        UnresolvedCall();

    B85:
        if ((w8 & (1UL << 0)) != 0) goto B87;
        UnresolvedCall();

    B87:
        if (w9 == 0) goto B90;
        if ((w8 & (1UL << 0)) == 0) goto B91;

    B89:
        if (w8 != 0) goto B92;
        goto B20;

    B90:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B89;

    B91:
        UnresolvedCall();
        if (w8 != 0) goto B92;

    B20:
        UnresolvedCall();

    B92:
        if (x10 == 0) goto B64;
        // cmp w9, #0
        // cmp w9, w8
        goto B77;

    B94:
        // cmp w28, w9
        if (ArmCondition.EQ) goto B5;

    B77:
        goto B26;

    B25:
        if (ArmCondition.EQ) goto B94;

    B26:
        if (w8 != 0) goto B95;
        UnresolvedCall();

    B95:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x24 == 0) goto B62;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B96;
        UnresolvedCall();

    B96:
        // cmp w8, w27
        if (ArmCondition.GT) goto B25;
        if (w8 != 0) goto B97;
        UnresolvedCall();

    B97:
        // cmp w8, w27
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
        if (w8 != 0) goto B100;
        UnresolvedCall();

    B100:
        // cmp w8, w22
        if (ArmCondition.GT) goto B25;
        if (w8 != 0) goto B103;
        UnresolvedCall();

    B103:
        // cmp w8, w22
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if (x0 == 0) goto B62;
        Mysekai.TileDataDictionary.TryAdd(/* … */);
        goto B25;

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
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;

    B106:
        // cmp w1, #1
        if (ArmCondition.NE) goto B108;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B61;
        UnresolvedCall();

    B108:
        goto B109;

    B109:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B81;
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
        if ((w9 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B88:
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
        if ((w9 & (1UL << 0)) != 0) goto B89;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B37;
        goto B38;

    B89:
        if ((w9 & (1UL << 0)) != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B90;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B90:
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
        if ((w9 & (1UL << 0)) != 0) goto B91;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B49;
        goto B50;

    B91:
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
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;

    B92:
        // cmp w1, #1
        if (ArmCondition.NE) goto B94;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B53;
        goto B60;

    B94:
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
        // cmp w21, #1
        if (ArmCondition.LT) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;

    B31:

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x0 == 0) goto B28;
        Mysekai.TileDataDictionary.RemoveJointData(/* … */);
        if (ArmCondition.NE) goto B9;
        // cmp w25, w21
        if (ArmCondition.NE) goto B31;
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
        // cmp w8, #1
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        // cmp w28, #1
        if (ArmCondition.LT) goto B12;
        goto B5;

    B15:
        // cmp w24, w21
        if (ArmCondition.EQ) goto B12;

    B5:
        goto B7;

    B6:
        // cmp w26, w28
        if (ArmCondition.EQ) goto B15;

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
