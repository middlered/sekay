// Sekai.Mysekai.InValidLayoutFixtureListData
namespace Sekai.Mysekai;

class InValidLayoutFixtureListData
{
    public InValidLayoutFixtureListData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    private void AddInValidFixtureListCaseHouseOrGate(FixtureController fixture, MysekaiSiteModel model)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B46;
        _ = Mysekai.FixtureController.BoundingBox;
        if (w8 == 0) goto B6;
        // tst w23, #0xff0000
        if (ArmCondition.NE) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        // tst w23, #0xff0000
        if (ArmCondition.EQ) goto B9;

    B7:
        if (x0 == 0) goto B46;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B9:
        _ = Mysekai.FixtureController.CurrentGridSize;
        // cmp w0, #1
        if (ArmCondition.LT) goto B17;
        // cmp w23, #1
        if (ArmCondition.LT) goto B17;
        goto B13;

    B12:
        // cmp w24, w8
        if (ArmCondition.EQ) goto B17;

    B13:
        goto B15;

    B14:
        Mysekai.GridPosition.op_Addition(/* … */);
        Mysekai.InValidLayoutFixtureListData.AddInValidFixturesIsInHouseOrGateArea(/* … */);
        // cmp w23, w28
        if (ArmCondition.EQ) goto B12;

    B15:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();
        goto B14;

    B17:
        if (x0 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B44;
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
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if (w8 == 0) goto B32;
        // cmp w27, #0
        if (w8 != 0) goto B35;
        goto B34;

    B32:
        UnresolvedCall();
        // cmp w27, #0
        if (w8 == 0) goto B42;
        if (w8 != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        // cmp w28, #0
        // cmp w25, w26
        // cmp w9, w24

    B36:

    B37:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.InValidLayoutFixtureListData.AddInValidFixturesIsInHouseOrGateArea(/* … */);
        if (ArmCondition.NE) goto B37;
        // cmp w27, w9
        if (ArmCondition.NE) goto B36;
        goto B19;

    B42:
        UnresolvedCall();
        if (w8 != 0) goto B35;
        goto B34;

    B44:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B45:
        return;

    B46:
        UnresolvedCall();
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;

    B52:
        // cmp w1, #1
        if (ArmCondition.NE) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B45;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void AddInValidFixturesIsInHouseOrGateArea(FixtureController checkTarget, GridPosition grid, MysekaiSiteModel model)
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
        if (x21 == 0) goto B45;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = Mysekai.TileData.IsNullOrEmpty;
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w9 == 0) goto B15;
        _ = Mysekai.TileData.IsNullOrJointEmpty;
        if ((w0 & (1UL << 0)) == 0) goto B16;
        goto B43;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = Mysekai.TileData.UId;
        if (x20 == 0) goto B45;
        _ = Mysekai.FixtureController.UId;
        if (w8 == 0) goto B34;
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        goto B43;

    B15:
        UnresolvedCall();
        _ = Mysekai.TileData.IsNullOrJointEmpty;
        if ((w0 & (1UL << 0)) != 0) goto B43;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = Mysekai.TileData.JointFixtureUIDs;
        if (x0 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B41;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        _ = Mysekai.FixtureController.UId;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x1 == 0) goto B21;
        if (x0 == 0) goto B46;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B21;

    B34:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;

    B35:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        _ = Mysekai.TileData.UId;
        if (x20 == 0) goto B45;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B43;
        if (x0 == 0) goto B45;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        Mysekai.InValidLayoutFixtureListData.AddStackFixtureToInValidFixtureList(/* … */);
        goto B43;

    B41:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B47;

    B42:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B43:
        return;

    B44:
        UnresolvedCall();
        goto B52;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        goto B52;

    B47:
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();

    B52:
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;

    B63:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B43;
        UnresolvedCall();

    B66:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void AddStackFixtureToInValidFixtureList(FixtureController fixture)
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
        if (x20 == 0) goto B21;
        Mysekai.FixtureController.GetStackFixtureUidList(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x20 == 0) goto B21;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        Mysekai.FixtureManager.GetFixture(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        Mysekai.InValidLayoutFixtureListData.AddStackFixtureToInValidFixtureList(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B6;

    B16:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
        goto B20;

    B19:
        UnresolvedCall();

    B20:

    B21:
        UnresolvedCall();
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void CreateInValidFixtureList(MysekaiSiteView view, MysekaiSiteModel model, SiteLayoutEditor editor)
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
        if (x22 == 0) goto B43;
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B29;
        goto B7;

    B6:
        Mysekai.InValidLayoutFixtureListData.AddInValidFixtureListCaseHouseOrGate(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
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
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x22 == 0) goto B38;
        _ = Mysekai.FixtureController.UId;
        Mysekai.MysekaiSiteModel.GetPlacedLayoutType(/* … */);
        // cmp w0, #1
        if (ArmCondition.NE) goto B18;
        if (x0 == 0) goto B42;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        Mysekai.InValidLayoutFixtureListData.AddStackFixtureToInValidFixtureList(/* … */);
        goto B7;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        Mysekai.SiteLayoutUtility.IsValidPutStatus(/* … */);
        if (w0 == 0) goto B7;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        Mysekai.MysekaiFixtureUtility.IsGateFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B44;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        Mysekai.InValidLayoutFixtureListData.AddStackFixtureToInValidFixtureList(/* … */);
        goto B7;

    B29:

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B39;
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
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;
        if (x19 != 0) goto B41;

    B38:
        UnresolvedCall();
        goto B45;

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B40:
        return;

    B41:
        _ = Mysekai.FixtureController.UId;
        UnresolvedCall();
        goto B45;

    B42:
        UnresolvedCall();
        goto B45;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();

    B45:
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B40;
        UnresolvedCall();

    B71:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public HashSet<FixtureController> get_InValidLayoutFixtures()
    {
        return Result();
    }

}
