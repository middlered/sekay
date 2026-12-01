// Sekai.Mysekai.MysekaiSiteModel
namespace Sekai.Mysekai;

class MysekaiSiteModel
{
    public MysekaiSiteModel()
    {
        TailCall(System.Object..ctor);
    }

    public MysekaiSiteModel(MysekaiSiteModel source)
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

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B50;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B56;
        if (x21 == 0) goto B56;
        UnresolvedCall();
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B56;
        UnresolvedCall();
        if (x8 == 0) goto B56;
        UnresolvedCall();
        if (x8 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B56;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B13:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B51;
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutedPutCostData>(/* … */);
        if (x0 == 0) goto B52;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B29;

    B22:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B73:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.LayoutedPutCostData.AddUniqueID(/* … */);
        goto B22;

    B29:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B36;

    B30:

    B31:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B53;
        // cmp w21, #7
        if (ArmCondition.EQ) goto B34;
        if (w21 != 0) goto B48;

    B34:
        if (x0 == 0) goto B54;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B13;

    B36:
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        goto B55;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;

    B46:
        // cmp w1, #1
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        goto B31;

    B48:

    B49:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B57;

    B50:
        return Result();

    B51:
        UnresolvedCall();
        goto B55;

    B52:
        UnresolvedCall();
        goto B55;

    B53:
        UnresolvedCall();
        goto B55;

    B54:
        UnresolvedCall();

    B55:

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        goto B66;
        goto B69;
        goto B69;
        goto B65;
        goto B69;
        goto B69;
        goto B69;

    B65:

    B66:
        goto B69;
        goto B69;
        goto B69;

    B69:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        goto B49;

    B71:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void AddJointData(MysekaiLayoutType layoutType, int fixtureId, MysekaiUniqueID uId, FixtureLayoutData layoutData)
    {
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.GridData.AddJointData);

    B2:
        return;
    }

    public void AddLayoutedPutCostData(int fixtureId, int colorID, string uniqueID)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        Mysekai.MysekaiSiteModel.GetLayoutedPutCostData(/* … */);
        if (x0 != 0) goto B9;
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutedPutCostData>(/* … */);
        if (x0 == 0) goto B6;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x23 == 0) goto B6;

    B9:
        TailCall(Sekai.Mysekai.LayoutedPutCostData.AddUniqueID);

    B6:
        UnresolvedCall();
    }

    public void AddTileData(MysekaiLayoutType layoutType, int fixtureId, MysekaiUniqueID uId, FixtureLayoutData layoutData, List<GridBound> addUsingGridBoundList)
    {
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.GridData.AddTileData);

    B2:
        UnresolvedCall();
    }

    public Vector3 ClampToFloorBounds(Vector3 lookAt)
    {
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        // fcmp s10, s0
        // fcmp s10, s13
        // fcmp s9, s1
        // fcmp s9, s14
        return Result();

    B3:
        UnresolvedCall();
    }

    public void ClearAllTileData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        Mysekai.GridData.RemoveAllTileData(/* … */);
        goto B7;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();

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
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void CreateGridData(MysekaiLayoutType layoutType, Vector3Int size)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B18;
        if (x8 == 0) goto B18;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
        CallConstructor<Mysekai.GridData>(/* … */);
        if (x23 == 0) goto B18;
        Mysekai.GridData.SetupGridData(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<Mysekai.LocationTable>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        TailCall(Unresolved);

    B18:
        UnresolvedCall();
    }

    public MysekaiLayoutType GetFirstEditWallType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B5;
        _ = Mysekai.FieldCamera.Yaw;
        if (w8 == 0) goto B14;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B15;

    B13:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B5;

    B9:
        _ = System.Array.Length;
        // fcmp s8, s0
        // cmp w8, #4
        return Result();

    B14:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B13;

    B15:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B9;

    B5:
        UnresolvedCall();
    }

    public GridData GetGridData(MysekaiLayoutType layoutType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        return Result();

    B5:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B19;
        // cmp w8, w19
        if (ArmCondition.NE) goto B8;
        goto B18;

    B17:

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B4;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public GridData[] GetGridDataAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B5:
        UnresolvedCall();
    }

    private LayoutedPutCostData GetLayoutedPutCostData(int fixtureId, int colorID)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B16;
        _ = Mysekai.LayoutedPutCostData.LayoutedDataIndex;
        // cmp w0, w20
        if (ArmCondition.NE) goto B4;
        goto B14;

    B13:

    B14:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B20;
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerable<GridPosition> GetMoveableGridPositions(MysekaiLayoutType type)
    {
        // Generated implementations: 8, 924 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = System.Environment.CurrentManagedThreadId;
        UnresolvedCall();
        return Result();
    }

    public IEnumerable<FieldPosition> GetNPCWalkableFloorPositions()
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        TailCall(System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    public MysekaiLayoutType GetNextEditWallType(MysekaiLayoutType currentType)
    {
        // cmp w1, #0x40
        // cmp w1, #0x20
        // cmp w1, #0x10
        // cmp w1, #0x20
        return Result();
    }

    public Vector3 GetNotPlacedFloorInTargetRange(Vector3 position, MysekaiSiteType siteType, float minFieldDistance, float maxFieldDistance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.ValueObjectConvertExtensions.ToGridPosition(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if (w9 == 0) goto B26;

    B22:
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B23:
        if (w8 == 0) goto B27;

    B24:
        // fcmp s1, s2
        // fcmp s1, s2
        Mysekai.MysekaiSiteModel.SearchMovableFloorPositionInTargetRange(/* … */);
        // tst w0, #1
        return Result();

    B25:
        UnresolvedCall();
        if (w9 != 0) goto B22;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B27:
        UnresolvedCall();
        goto B24;

    B13:
        UnresolvedCall();
    }

    public List<MysekaiUniqueID> GetPlacedFixtureUniqueIdList(MysekaiLayoutType layoutType)
    {
        // Generated implementations: 2, 152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B11;
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    public MysekaiLayoutType GetPlacedLayoutType(MysekaiUniqueID uid)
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
        if (x8 == 0) goto B44;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        goto B42;

    B5:
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B60;
        if ((w9 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B64;

    B63:
        if ((w9 & (1UL << 0)) != 0) goto B64;

    B13:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B70;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B71;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B18:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B65:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B33;
        Mysekai.MysekaiUniqueID.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        goto B28;

    B48:

    B28:

    B66:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B49;
        // cmp w26, #3
        if (ArmCondition.EQ) goto B8;
        if (w26 == 0) goto B8;
        goto B40;

    B33:
        UnresolvedCall();
        goto B39;
        goto B69;
        goto B69;
        goto B69;

    B69:
        // cmp w1, #1
        if (ArmCondition.NE) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        goto B66;

    B70:
        UnresolvedCall();
        goto B39;

    B49:
        UnresolvedCall();
        goto B39;

    B71:
        UnresolvedCall();

    B39:

    B44:
        UnresolvedCall();

    B72:
        UnresolvedCall();
        goto B73;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:

    B73:
        // cmp w19, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();

    B60:

    B40:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B47;

    B42:
        return Result();

    B47:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerable<GridPosition> GetPlacedPositions(MysekaiLayoutType type)
    {
        // Generated implementations: 8, 912 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = System.Environment.CurrentManagedThreadId;
        UnresolvedCall();
        return Result();
    }

    public TileData GetPlacedTileData(MysekaiLayoutType layoutType, MysekaiUniqueID uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B68;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B59;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B59;
        if (x0 == 0) goto B68;
        Mysekai.TileDataDictionary.GetEnumerator(/* … */);
        if (x0 == 0) goto B64;
        goto B9;

    B8:
        if (x20 == 0) goto B64;

    B9:
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B15;

    B14:

    B15:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if (x20 == 0) goto B65;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        if ((w9 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B86:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        _ = Mysekai.TileData.IsExists;
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B87;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B35;
        goto B36;

    B87:
        if ((w9 & (1UL << 0)) != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        _ = Mysekai.TileData.UId;
        if (x0 == 0) goto B66;
        Mysekai.MysekaiUniqueID.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B46;
        goto B47;

    B43:
        if (x20 != 0) goto B48;
        goto B55;

    B88:
        if ((w9 & (1UL << 0)) != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B55;

    B48:
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        goto B54;

    B53:

    B54:
        CallIndirect(x8);

    B55:
        if (x19 != 0) goto B69;
        // cmp w21, #7
        if (ArmCondition.EQ) goto B59;
        // cmp w21, #6
        if (ArmCondition.EQ) goto B63;
        if (w21 != 0) goto B62;

    B59:
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:

    B62:
        return Result();

    B63:
        return Result();

    B64:
        UnresolvedCall();
        goto B67;

    B65:
        UnresolvedCall();
        goto B67;

    B66:
        UnresolvedCall();

    B67:

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;

    B81:
        // cmp w1, #1
        if (ArmCondition.NE) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B48;
        goto B55;

    B85:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static GridPosition[] GetPlayerAndNPCPosition()
    {
        // Generated implementations: 1, 28 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x20 == 0) goto B75;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);

    B11:
        if (x22 == 0) goto B51;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if (x22 == 0) goto B52;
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
        if (x0 == 0) goto B53;
        Mysekai.PlayerAvatarPresenter.GetCurrentSiteGridPosition(/* … */);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x19 == 0) goto B54;
        UnresolvedCall();
        goto B11;

    B32:
        if (x21 == 0) goto B40;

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
        if (x20 != 0) goto B57;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (w8 == 0) goto B73;
        if (x1 == 0) goto B46;

    B72:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B75;

    B50:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B73:
        UnresolvedCall();
        if (x1 != 0) goto B72;

    B46:
        if (w9 != 0) goto B74;
        UnresolvedCall();

    B74:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B50;

    B75:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        goto B55;

    B52:
        UnresolvedCall();
        goto B55;

    B53:
        UnresolvedCall();
        goto B55;

    B54:
        UnresolvedCall();

    B55:

    B57:
        UnresolvedCall();
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;

    B76:
        // cmp w1, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B33;
        goto B40;

    B78:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public Vector3 GetRandomNotPlacedFloorPosition(Vector3 position, MysekaiSiteType siteType, int minMoveDistance, int maxMoveDistance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.ValueObjectConvertExtensions.ToGridPosition(/* … */);
        Mysekai.MysekaiSiteModel.SearchMovableFloorPositionInTargetRange(/* … */);
        // tst w0, #1
        return Result();

    B5:
        UnresolvedCall();
    }

    public TileData GetTileData(MysekaiLayoutType layoutType, GridPosition gridPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.GridData.GetTileData);

    B4:
        if (w8 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
        return Result();
    }

    public int GetTotalLayoutedCost()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B19;
        goto B4;

    B12:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B16;

    B16:
        if (x8 == 0) goto B18;

    B18:
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Initialize(MasterMysekaiSite masterMysekaiSite)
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private bool IsMoveableTile(TileData tile, int x, int z)
    {
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if (w8 == 0) goto B26;

    B23:
        _ = Mysekai.TileData.FixtureId;
        if (w9 == 0) goto B27;

    B24:
        Mysekai.MysekaiFixtureUtility.IsGateFixture(/* … */);
        if (w0 == 0) goto B28;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = Mysekai.TileData.UId;
        if (x21 == 0) goto B15;
        Mysekai.FixtureManager.GetFixture(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        if (x21 == 0) goto B15;
        Mysekai.FixtureController.IsInAddUsingGridXZ(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        return Result();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B26:
        UnresolvedCall();
        _ = Mysekai.TileData.FixtureId;
        if (w9 != 0) goto B24;

    B27:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsGateFixture(/* … */);
        if (w0 != 0) goto B6;

    B28:
        if (w8 == 0) goto B32;
        _ = Mysekai.TileData.FixtureId;
        if (w9 == 0) goto B33;

    B30:
        Mysekai.MysekaiFixtureUtility.IsTransparentBlock(/* … */);
        return Result();

    B31:
        return Result();

    B32:
        UnresolvedCall();
        _ = Mysekai.TileData.FixtureId;
        if (w9 != 0) goto B30;

    B33:
        UnresolvedCall();
        goto B30;

    B15:
        UnresolvedCall();
    }

    public void RefreshGridData(MysekaiLayoutType layoutType, Vector3Int size)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B69;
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

    B69:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B57;
        if (x8 == 0) goto B57;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B6;
        goto B70;

    B6:
        UnresolvedCall();
        CallConstructor<Mysekai.GridData>(/* … */);
        if (x20 == 0) goto B57;
        Mysekai.GridData.SetupGridData(/* … */);
        if (x8 == 0) goto B57;
        if (x0 == 0) goto B57;
        UnresolvedCall();

    B70:
        UnresolvedCall();
        CallConstructor<Mysekai.TileDataDictionary>(/* … */);
        Mysekai.GridData.SetupGridData(/* … */);
        if (x25 == 0) goto B57;
        Mysekai.TileDataDictionary.GetEnumerator(/* … */);

    B12:
        if (x22 == 0) goto B53;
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
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (x22 == 0) goto B54;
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
        if ((w9 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B55;
        Mysekai.TileDataDictionary.TryAdd(/* … */);
        goto B12;

    B34:
        if (x21 == 0) goto B42;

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

    B42:
        if (x20 != 0) goto B58;
        // cmp w22, #5
        if (ArmCondition.EQ) goto B49;
        if (w22 != 0) goto B52;

    B49:
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        CallConstructor<Mysekai.LocationTable>(/* … */);
        if (x20 == 0) goto B57;
        UnresolvedCall();
        if (x8 == 0) goto B57;
        if ((w8 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();

    B74:
        UnresolvedCall();

    B52:
        return;

    B53:
        UnresolvedCall();
        goto B56;

    B54:
        UnresolvedCall();
        goto B56;

    B55:
        UnresolvedCall();

    B56:

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;

    B75:
        // cmp w1, #1
        if (ArmCondition.NE) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B35;
        goto B42;

    B77:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RemoveAllLayoutedPutCostData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void RemoveJointData(MysekaiLayoutType layoutType, GridPosition center, Vector3Int size, MysekaiUniqueID uid)
    {
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.GridData.RemoveJointData);

    B2:
        return;
    }

    public void RemoveLayoutedPutCostData(int fixtureId, int colorID, string uniqueID)
    {
        Mysekai.MysekaiSiteModel.GetLayoutedPutCostData(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.LayoutedPutCostData.RemoveUniqueID);

    B2:
        return;
    }

    public void RemoveTileData(MysekaiLayoutType layoutType, MysekaiUniqueID uniqueID)
    {
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.GridData.RemoveTileData);

    B2:
        return;
    }

    public void RemoveTileDataAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B24;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;
        Mysekai.GridData.RemoveAllTileData(/* … */);
        goto B7;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        if (x8 == 0) goto B24;
        if (x19 == 0) goto B24;
        UnresolvedCall();
        if (w0 == 0) goto B22;
        // cmp w2, #1
        if (ArmCondition.LT) goto B21;
        System.Array.Clear(/* … */);

    B21:
        return;

    B22:
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ResetSurfaceAppearanceFloorData()
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void ResetSurfaceAppearanceWallData()
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public ValueTuple<bool, Vector3> SearchMovableFloorPositionInTargetRange(GridPosition startPosition, int minDistance, int maxDistance)
    {
        // Generated implementations: 2, 184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B84;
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

    B84:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B66;
        if (x8 == 0) goto B66;
        Mysekai.MysekaiSiteModel.GetPlayerAndNPCPosition(/* … */);
        System.Linq.Enumerable.Except<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B60;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Math.Min(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B66;
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B66;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B66;
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        if (w8 == 0) goto B86;
        if (x1 != 0) goto B88;
        goto B15;

    B86:
        UnresolvedCall();
        if (x1 != 0) goto B88;

    B15:
        if (w9 != 0) goto B87;
        UnresolvedCall();

    B87:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B88:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B66;
        if (x9 == 0) goto B90;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B92;
        if (ArmCondition.NE) goto B21;

    B90:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B26;
        goto B63;

    B92:
        CallIndirect(x9);
        if (x0 == 0) goto B63;

    B26:
        goto B28;

    B27:
        if (x20 == 0) goto B63;

    B28:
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
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if (x20 == 0) goto B64;
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        UnresolvedCall();
        CallConstructor<UnityEngine.AI.NavMeshPath>(/* … */);
        _ = UnityEngine.AI.NavMeshHit.position;
        UnityEngine.AI.NavMesh.CalculatePath(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        _ = UnityEngine.AI.NavMeshHit.position;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 != 0) goto B49;
        goto B56;

    B48:
        if (x20 == 0) goto B56;

    B49:
        if (x9 == 0) goto B53;

    B51:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B51;

    B53:
        UnresolvedCall();
        goto B55;

    B54:

    B55:
        CallIndirect(x8);

    B56:
        if (x19 != 0) goto B67;
        // cmp w21, #7
        if (ArmCondition.EQ) goto B60;
        // cmp w21, #6
        if (ArmCondition.EQ) goto B62;
        if (w21 != 0) goto B61;

    B60:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B61:
        return Result();

    B62:
        goto B61;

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
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;

    B79:
        // cmp w1, #1
        if (ArmCondition.NE) goto B83;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B49;
        goto B56;

    B83:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetSurfaceAppearanceFloorId(int fixtureId, int textureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ApiData.MysekaiFixtureSurfaceAppearanceData>(/* … */);
        System.Enum.ToString(/* … */);
        if (x23 == 0) goto B9;
        UnresolvedCall();
        if (x22 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        ApiData.MysekaiFixtureSurfaceAppearanceData.ConvertToEnum(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        ApiData.MysekaiFixtureSurfaceAppearanceData.CalculatePutCost(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void SetSurfaceAppearanceWallId(int fixtureId, int textureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ApiData.MysekaiFixtureSurfaceAppearanceData>(/* … */);
        System.Enum.ToString(/* … */);
        if (x23 == 0) goto B9;
        UnresolvedCall();
        if (x22 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        ApiData.MysekaiFixtureSurfaceAppearanceData.ConvertToEnum(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        ApiData.MysekaiFixtureSurfaceAppearanceData.CalculatePutCost(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void UpdateWalkableGridPositionList()
    {
        // Generated implementations: 1, 116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B156;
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

    B156:
        if ((w8 & (1UL << 0)) != 0) goto B157;
        UnresolvedCall();

    B157:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = System.Environment.CurrentManagedThreadId;
        UnresolvedCall();
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B158;
        UnresolvedCall();

    B158:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = System.Environment.CurrentManagedThreadId;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B164;
        Mysekai.FixtureManager.GetAllFixture(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B164;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B12;

    B11:

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B159;
        if ((w9 & (1UL << 0)) != 0) goto B167;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B167:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B100;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        _ = Mysekai.FixtureController.SystemFixtureType;
        if ((w9 & (1UL << 0)) != 0) goto B168;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B168:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B169;
        UnresolvedCall();

    B169:
        UnresolvedCall();
        // cmp w20, #2
        // tst w9, w8
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        _ = Mysekai.FixtureController.BoundingBox;
        Mysekai.GridPosition.op_Subtraction(/* … */);
        _ = Mysekai.FixtureController.BoundingBox;
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x22 == 0) goto B42;
        if (w8 != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        // cmp w27, w24
        if (ArmCondition.GT) goto B11;
        if (w8 != 0) goto B37;
        UnresolvedCall();
        goto B37;

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        UnresolvedCall();

    B37:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        // cmp w20, w25
        if (ArmCondition.LE) goto B34;
        if (w8 != 0) goto B31;
        goto B30;

    B42:
        // cmp w21, w25
        if (ArmCondition.GT) goto B48;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        // cmp w27, w24
        if (ArmCondition.GT) goto B12;
        goto B103;

    B47:

    B48:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        // cmp w27, w24
        if (ArmCondition.GT) goto B11;
        if (w8 != 0) goto B47;
        UnresolvedCall();
        if (w8 != 0) goto B47;
        UnresolvedCall();
        goto B47;

    B159:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B160:
        if (x20 == 0) goto B164;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Except<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B164;
        if (x9 == 0) goto B61;

    B59:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B62;
        if (ArmCondition.NE) goto B59;

    B61:
        UnresolvedCall();
        goto B63;

    B62:

    B63:
        CallIndirect(x8);

    B64:
        if (x22 == 0) goto B97;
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
        if ((w0 & (1UL << 0)) == 0) goto B161;
        if (x22 == 0) goto B98;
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
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        if (x8 == 0) goto B99;
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B64;
        if (x20 == 0) goto B101;
        UnresolvedCall();
        goto B64;

    B161:
        if (x22 == 0) goto B91;

    B84:
        if (x9 == 0) goto B88;

    B86:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B89;
        if (ArmCondition.NE) goto B86;

    B88:
        UnresolvedCall();
        goto B90;

    B89:

    B90:
        CallIndirect(x8);

    B91:
        if (x21 != 0) goto B108;
        // cmp w19, #0xd
        if (ArmCondition.EQ) goto B163;
        if (w19 != 0) goto B96;

    B163:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B164;
        UnresolvedCall();

    B96:
        return;

    B97:
        UnresolvedCall();
        goto B155;

    B98:
        UnresolvedCall();
        goto B155;

    B99:
        UnresolvedCall();
        goto B155;

    B100:
        UnresolvedCall();
        goto B155;

    B101:
        UnresolvedCall();
        goto B155;

    B103:
        if (w8 != 0) goto B107;
        UnresolvedCall();
        if (w8 != 0) goto B107;
        UnresolvedCall();
        if (w8 != 0) goto B107;
        UnresolvedCall();

    B107:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        UnresolvedCall();
        goto B155;

    B164:
        UnresolvedCall();

    B108:
        UnresolvedCall();
        goto B172;
        goto B172;
        goto B172;
        goto B172;
        goto B172;
        goto B172;
        goto B134;
        goto B134;
        goto B172;
        goto B172;
        goto B172;
        goto B172;
        goto B172;
        goto B172;
        goto B172;
        goto B172;
        goto B172;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B134;
        goto B172;
        goto B172;
        goto B134;

    B134:
        // cmp w1, #1
        if (ArmCondition.NE) goto B171;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B84;
        goto B91;

    B171:
        UnresolvedCall();
        goto B153;
        goto B172;
        goto B172;
        goto B172;
        goto B172;
        goto B172;
        goto B172;
        goto B172;
        goto B172;

    B172:
        // cmp w1, #1
        if (ArmCondition.NE) goto B174;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B160;
        UnresolvedCall();

    B174:
        goto B152;

    B152:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B154;

    B153:
        UnresolvedCall();

    B154:
        UnresolvedCall();

    B155:
        UnresolvedCall();
    }

    public string get_AssetBundleName()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public List<GridData> get_GridDataList()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsIndoor()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        // cmp w8, #3
        return Result();

    B3:
        UnresolvedCall();
    }

    public HashSet<LayoutedPutCostData> get_LayoutedPutCostDataList()
    {
        return Result();
    }

    public LocationTable get_LocationTable()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MysekaiSiteCategory get_SiteCategory()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public int get_SiteId()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public Vector3 get_SitePosition()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MysekaiSiteType get_SiteType()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public MysekaiFixtureSurfaceAppearanceData get_SurfaceAppearanceFloorData()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MysekaiFixtureSurfaceAppearanceData get_SurfaceAppearanceWallData()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public List<GridPosition> get_WalkableGridPositionList()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
