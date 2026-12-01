// Sekai.Mysekai.RoadEditState
namespace Sekai.Mysekai;

class RoadEditState
{
    public RoadEditState(SiteLayoutEditor controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.RoadEditModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.RoadEditView>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutEditorStateBase>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.RoadEditStateMachine>(/* … */);
        TailCall(Unresolved);
    }

    public bool CanPutRoad(FixtureLayoutData layout, int fixtureId, MysekaiUniqueID ignoreUid)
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

    B2:
        if (x24 == 0) goto B81;
        if (ArmCondition.EQ) goto B80;
        // cmp w10, #0x10, lsl #12
        if (ArmCondition.LO) goto B80;

    B87:
        goto B9;

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B8:
        // cmp w26, w8
        if (ArmCondition.EQ) goto B105;

    B9:
        if (w8 != 0) goto B88;
        UnresolvedCall();

    B88:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x8 == 0) goto B81;
        if (x0 == 0) goto B81;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 != 0) goto B89;
        UnresolvedCall();

    B89:
        // tst x23, #0xff
        if (ArmCondition.EQ) goto B79;
        if (w8 == 0) goto B19;
        _ = Mysekai.TileData.IsJointExists;
        if (w0 == 0) goto B8;
        goto B20;

    B19:
        UnresolvedCall();
        _ = Mysekai.TileData.IsJointExists;
        if (w0 == 0) goto B8;

    B20:
        if (w8 != 0) goto B90;
        UnresolvedCall();

    B90:
        Mysekai.GridPosition.op_Equality(/* … */);
        if (w0 == 0) goto B36;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = Mysekai.TileData.Center;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if (w8 == 0) goto B97;
        if (x21 != 0) goto B98;

    B92:
        goto B59;

    B36:
        if (w8 != 0) goto B93;
        UnresolvedCall();

    B93:
        if (x21 == 0) goto B81;
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x8 == 0) goto B81;
        if (x8 == 0) goto B81;
        // cmp w21, w9
        if (ArmCondition.HS) goto B82;
        if (x0 == 0) goto B81;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B46:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B7;
        if ((w9 & (1UL << 0)) != 0) goto B95;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B51;
        goto B52;

    B95:
        if ((w9 & (1UL << 0)) != 0) goto B52;

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;
        Mysekai.FixtureManager.GetFixture(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B46;
        if (x23 == 0) goto B65;
        _ = Mysekai.FixtureController.FixtureId;
        // cmp w0, w20
        if (ArmCondition.EQ) goto B46;
        goto B78;

    B97:
        UnresolvedCall();
        if (x21 == 0) goto B92;

    B98:
        if ((w8 & (1UL << 0)) != 0) goto B100;
        UnresolvedCall();

    B100:
        if (x8 == 0) goto B81;
        if (x8 == 0) goto B81;
        // cmp w21, w9
        if (ArmCondition.HS) goto B82;

    B59:
        if (w8 == 0) goto B62;
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if (w0 != 0) goto B8;
        goto B79;

    B62:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if (w0 != 0) goto B8;
        goto B79;

    B64:
        UnresolvedCall();
        goto B83;

    B65:
        UnresolvedCall();
        goto B83;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;

    B73:
        // cmp w1, #1
        if (ArmCondition.NE) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 != 0) goto B84;
        goto B8;

    B105:
        // cmp w9, w11
        if (ArmCondition.NE) goto B87;
        goto B80;

    B78:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B79:

    B80:
        return Result();

    B81:
        UnresolvedCall();

    B82:
        UnresolvedCall();

    B83:

    B84:
        UnresolvedCall();

    B85:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool CanPutRoad(FixtureLayoutData layout, int fixtureId, bool simulate)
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
        if (x22 == 0) goto B80;
        if (ArmCondition.EQ) goto B7;
        // cmp w10, #0x10, lsl #12
        if (ArmCondition.HS) goto B87;

    B5:
        if (w20 == 0) goto B7;
        // cmp w10, #0x10, lsl #12
        if (ArmCondition.HS) goto B105;

    B7:
        goto B69;

    B87:

    B88:
        goto B12;

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B89:
        // cmp w25, w8
        if (ArmCondition.EQ) goto B104;

    B12:
        if (w8 != 0) goto B90;
        UnresolvedCall();

    B90:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 != 0) goto B91;
        UnresolvedCall();

    B91:
        // tst x23, #0xff
        if (ArmCondition.EQ) goto B68;
        if (w8 == 0) goto B22;
        _ = Mysekai.TileData.IsJointExists;
        if (w0 == 0) goto B89;
        goto B23;

    B22:
        UnresolvedCall();
        _ = Mysekai.TileData.IsJointExists;
        if (w0 == 0) goto B89;

    B23:
        if (w8 != 0) goto B92;
        UnresolvedCall();

    B92:
        Mysekai.GridPosition.op_Equality(/* … */);
        if (w0 == 0) goto B95;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        _ = Mysekai.TileData.Center;
        if (w8 != 0) goto B93;
        UnresolvedCall();

    B93:
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B68;

    B95:
        if (w8 != 0) goto B96;
        UnresolvedCall();

    B96:
        if (x20 == 0) goto B80;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x8 == 0) goto B80;
        if (x8 == 0) goto B80;
        // cmp w20, w9
        if (ArmCondition.HS) goto B81;
        if (x0 == 0) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B41:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B10;
        if ((w9 & (1UL << 0)) != 0) goto B100;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B46;
        goto B47;

    B100:
        if ((w9 & (1UL << 0)) != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        Mysekai.FixtureManager.GetFixture(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B41;
        if (x23 == 0) goto B53;
        _ = Mysekai.FixtureController.FixtureId;
        // cmp w0, w21
        if (ArmCondition.EQ) goto B41;
        goto B67;

    B52:
        UnresolvedCall();
        goto B82;

    B53:
        UnresolvedCall();
        goto B82;
        goto B102;
        goto B62;
        goto B62;
        goto B62;
        goto B62;

    B102:
        goto B62;
        goto B62;

    B62:
        // cmp w1, #1
        if (ArmCondition.NE) goto B110;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B89;
        goto B109;

    B104:
        // cmp w9, w8
        if (ArmCondition.NE) goto B88;
        goto B5;

    B67:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B68:

    B69:
        return Result();

    B105:

    B71:

    B72:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x24 == 0) goto B80;
        if (x0 == 0) goto B80;
        _ = Mysekai.RoadEditModel.SelectedTileList;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B68;
        // cmp w8, w23
        if (ArmCondition.NE) goto B72;
        // cmp w20, w8
        if (ArmCondition.NE) goto B71;
        goto B69;

    B80:
        UnresolvedCall();

    B81:
        UnresolvedCall();

    B82:

    B109:
        UnresolvedCall();

    B110:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ChangeSubState(SubEditType next)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public UniTask<FixtureController> CreateDummy()
    {
        // Async MoveNext: 776 bytes, 37 blocks, 12 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateDummy x1
        // Generated implementations: 2, 868 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private List<FixtureController> CreateRemoveTargetList(GridData gridData, GridPosition min, FixtureController target)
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B75;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B75;
        if (ArmCondition.EQ) goto B6;
        // cmp w9, #0x10, lsl #12
        if (ArmCondition.HS) goto B7;

    B6:
        return Result();

    B7:
        if (x9 == 0) goto B77;
        goto B10;

    B9:
        // cmp w9, w8
        if (ArmCondition.EQ) goto B6;

    B10:
        goto B13;

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B83:
        // cmp w21, w8
        if (ArmCondition.EQ) goto B9;

    B13:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B84;
        UnresolvedCall();

    B84:
        Mysekai.GridPosition.op_Addition(/* … */);
        Mysekai.GridData.GetTileData(/* … */);
        if (w8 == 0) goto B86;
        if (x28 == 0) goto B83;
        goto B87;

    B86:
        UnresolvedCall();
        if (x28 == 0) goto B83;

    B87:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x0 == 0) goto B75;
        Mysekai.TileDataPool.IsKeyExist(/* … */);
        if (w0 == 0) goto B83;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x0 == 0) goto B75;
        Mysekai.TileDataPool.IsJointValueExist(/* … */);
        if (w0 == 0) goto B83;
        if (w8 == 0) goto B90;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B29:
        if (x8 != 0) goto B33;
        goto B75;

    B90:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B32:
        UnresolvedCall();
        if (x8 == 0) goto B75;

    B33:
        if (x8 == 0) goto B75;
        // cmp w28, w9
        if (ArmCondition.HS) goto B76;
        if (x0 == 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B37:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if ((w9 & (1UL << 0)) != 0) goto B92;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B92:
        if ((w9 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B37;
        _ = Mysekai.FixtureController.UId;
        _ = Mysekai.FixtureController.UId;
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.FixtureId;
        // cmp w24, w0
        if (ArmCondition.NE) goto B52;
        _ = Mysekai.FixtureController.Center;
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        Mysekai.GridPosition.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;

    B52:
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        goto B37;

    B55:
        UnresolvedCall();
        goto B96;

    B56:
        UnresolvedCall();
        goto B96;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;

    B94:
        // cmp w1, #1
        if (ArmCondition.NE) goto B97;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x24 == 0) goto B83;
        UnresolvedCall();

    B75:
        UnresolvedCall();

    B76:
        UnresolvedCall();

    B77:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B79;
        UnresolvedCall();

    B79:
        Mysekai.GridPosition.op_Addition(/* … */);
        UnresolvedCall();

    B96:

    B97:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask<FixtureController> CreateRoad()
    {
        // Async MoveNext: 784 bytes, 37 blocks, 12 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateFixture x1
        // Generated implementations: 2, 876 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private IEnumerable<FixtureController> GetFixturesWithoutRoad()
    {
        // Generated implementations: 1, 152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (w8 == 0) goto B7;
        if (x20 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        TailCall(System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>);

    B12:
        UnresolvedCall();
    }

    public GridData GetGridData()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.GetGridData);

    B3:
        UnresolvedCall();
    }

    public GridPosition GetSelectTile(Ray ray)
    {
        // Generated implementations: 1, 76 bytes total.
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
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.Physics.RaycastAll(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B23;
        if (x21 == 0) goto B24;

    B6:
        if (x20 == 0) goto B27;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.RoadEditState.GetSelectTileOnField(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        Mysekai.GridPosition.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B22;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:

    B22:
        return Result();

    B23:
        UnresolvedCall();
        if (x21 != 0) goto B6;

    B24:
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B7;

    B27:
        UnresolvedCall();
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private GridPosition GetSelectTileOnField(RaycastHit hit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.RaycastHit.collider;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.CompareTag(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.position;
        Mysekai.FieldPosition.FromRaycastHit(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CallConstructor<Mysekai.FieldPosition>(/* … */);
        Mysekai.FieldPosition.ToGridPosition(/* … */);
        return Result();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public TileData GetTileData(GridPosition gridPosition)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.GetTileData);

    B3:
        UnresolvedCall();
    }

    public override FixtureController GetTouchedFixture(Ray ray)
    {
        // Generated implementations: 2, 248 bytes total.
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
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Physics.RaycastAll(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B34;
        if (x21 == 0) goto B35;

    B6:
        if (x20 == 0) goto B38;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if ((w9 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B75:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = UnityEngine.RaycastHit.collider;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B39;
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x8 == 0) goto B44;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B45;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B8;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        Mysekai.MysekaiFixtureUtility.IsRoad(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B32;

    B31:

    B32:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B33:
        return Result();

    B34:
        UnresolvedCall();
        if (x21 != 0) goto B6;

    B35:
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B7;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        goto B47;

    B40:
        UnresolvedCall();
        goto B47;

    B41:
        UnresolvedCall();
        goto B47;

    B42:
        UnresolvedCall();
        goto B47;

    B43:
        UnresolvedCall();
        goto B47;

    B44:
        UnresolvedCall();
        goto B47;

    B45:
        UnresolvedCall();
        goto B47;

    B46:
        UnresolvedCall();

    B47:
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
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
        if (ArmCondition.NE) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B78;
        goto B33;

    B78:
        UnresolvedCall();

    B79:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType setType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B6:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.RoadEditModel.ClearPlanningData(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.RoadEditModel.ClearSelectedTile(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.RoadEditView.RemovePlannedData(/* … */);
        TailCall(Sekai.Mysekai.LayoutEditorStateBase.SetFocus);

    B4:
        UnresolvedCall();
    }

    private bool IsRemoveTarget(FixtureController fixtureController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        _ = Mysekai.FixtureController.FixtureId;
        if (w9 == 0) goto B12;
        Mysekai.MysekaiFixtureUtility.IsRoad(/* … */);
        if (w0 == 0) goto B13;

    B11:
        TailCall(Sekai.Mysekai.FixtureController.CanCleanUp);

    B12:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsRoad(/* … */);
        if (w0 != 0) goto B11;

    B13:
        return Result();
    }

    public override void OnClickCancelButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B24;
        Mysekai.RoadEditStateMachine.GetCurrentIRoadEditState(/* … */);
        if (x0 == 0) goto B29;
        if (x9 == 0) goto B27;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B27:
        UnresolvedCall();
        goto B28;

    B9:

    B28:
        CallIndirect(x9);

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B24;
        Mysekai.RoadEditModel.ClearTargetData(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        Mysekai.TutorialGuideController.RemoveGuideFixture(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B24;

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public override void OnClickDecideButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        Mysekai.RoadEditStateMachine.GetCurrentIRoadEditState(/* … */);
        if (x0 == 0) goto B9;
        if (x9 == 0) goto B13;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B6;

    B13:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B9:
        return;

    B14:
        TailJumpIndirect(x2);

    B11:
        UnresolvedCall();
    }

    public override UniTask OnClickFixtureSelectCell(FixtureSelectorEventData eventData, CancellationToken ct)
    {
        // Async MoveNext: 2328 bytes, 172 blocks, 66 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FixtureSelectorEventData.get_FixtureId x3
        // Async call: Sekai.Mysekai.LayoutEditorStateBase.UnSelectFixture x1
        // Async call: Sekai.Mysekai.RoadEditModel.SetTargetData x1
        // Async call: Sekai.Mysekai.RoadTargetData..ctor x1
        // Async call: Sekai.Mysekai.TutorialGuideController.PublishForcusCamera x1
        // Async call: Sekai.Mysekai.TutorialGuideController.PublishTapNavigation x1
        // Async call: Sekai.Mysekai.TutorialGuideController.SetupGuild x1
        // Async call: Sekai.Mysekai.TutorialGuideController.UpdateGuideStatus x1
        // Async call: UnityEngine.Component.get_transform x2
        // Async call: UnityEngine.Transform.get_position x2
        // Generated implementations: 2, 2340 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnDrag(Ray ray, GestureEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        Mysekai.RoadEditStateMachine.GetCurrentIRoadEditState(/* … */);
        if (x0 == 0) goto B11;
        if (x9 == 0) goto B15;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B15:
        UnresolvedCall();
        goto B16;

    B9:

    B16:
        CallIndirect(x9);

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        Mysekai.MysekaiRoadDrawManager.RefreshRoadMatrix(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    protected override void OnDragEnd(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        Mysekai.RoadEditStateMachine.GetCurrentIRoadEditState(/* … */);
        if (x0 == 0) goto B11;
        if (x9 == 0) goto B14;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B14:
        UnresolvedCall();
        goto B15;

    B9:

    B15:
        CallIndirect(x9);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    protected override void OnDragStart(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        Mysekai.RoadEditStateMachine.GetCurrentIRoadEditState(/* … */);
        if (x0 == 0) goto B11;
        if (x9 == 0) goto B14;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B14:
        UnresolvedCall();
        goto B15;

    B9:

    B15:
        CallIndirect(x9);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void OnEnter()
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
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        Mysekai.RoadEditModel.ChangeLayoutType(/* … */);
        if (x0 == 0) goto B16;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x0 == 0) goto B16;
        Mysekai.RoadEditModel.ClearTargetData(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        Mysekai.GridData.SetupGridData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B16;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B16;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B16;
        Mysekai.EventDispatcher.Register(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.ChangeEditLayoutEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        Mysekai.EventDispatcher.Publish(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Exit(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.RoadEditModel.SetTargetData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        Mysekai.EventDispatcher.Remove(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.RoadEditModel.ClearPlanningData(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.RoadEditModel.ClearSelectedTile(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.RoadEditView.RemovePlannedData(/* … */);
        if (x8 == 0) goto B13;
        if (x19 == 0) goto B13;
        Extensions.CancellationTokenSourceExtensions.SafeCancel(/* … */);
        Mysekai.TutorialGuideController.RemoveGuideFixture(/* … */);
        TailCall(Sekai.Mysekai.TutorialGuideController.RemoveMarkerEffect);

    B13:
        UnresolvedCall();
    }

    protected override void OnLongTap(GestureEventData eventData, Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        Mysekai.RoadEditStateMachine.GetCurrentIRoadEditState(/* … */);
        if (x0 == 0) goto B11;
        if (x9 == 0) goto B14;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B14:
        UnresolvedCall();
        goto B15;

    B9:

    B15:
        CallIndirect(x9);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public override void OnPushLayoutCheckButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        Mysekai.RoadEditStateMachine.GetCurrentIRoadEditState(/* … */);
        if (x0 == 0) goto B9;
        if (x9 == 0) goto B13;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B6;

    B13:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B9:
        return;

    B14:
        TailJumpIndirect(x2);

    B11:
        UnresolvedCall();
    }

    private void OnReceiveChangeMultiPutEditModeEvent(MysekaiEventDataBase eventDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        if (x9 == 0) goto B9;
        // cmp w8, #2
        if (x0 == 0) goto B9;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    protected override void OnReceiveDuoDragEventData(GestureEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        Mysekai.RoadEditStateMachine.GetCurrentIRoadEditState(/* … */);
        if (x0 == 0) goto B9;
        if (x9 == 0) goto B14;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B6;

    B14:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B9:
        return;

    B15:
        TailJumpIndirect(x3);

    B12:
        UnresolvedCall();
    }

    protected override void OnReceiveDuoTapEventData(GestureEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        Mysekai.RoadEditStateMachine.GetCurrentIRoadEditState(/* … */);
        if (x0 == 0) goto B9;
        if (x9 == 0) goto B14;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B6;

    B14:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B9:
        return;

    B15:
        TailJumpIndirect(x3);

    B12:
        UnresolvedCall();
    }

    protected override void OnReceivePinchInOutEventData(GestureEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        Mysekai.RoadEditStateMachine.GetCurrentIRoadEditState(/* … */);
        if (x0 == 0) goto B9;
        if (x9 == 0) goto B14;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B6;

    B14:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B9:
        return;

    B15:
        TailJumpIndirect(x3);

    B12:
        UnresolvedCall();
    }

    private void OnReceiveSwitchFixtureActiveStatusEvent(MysekaiEventDataBase eventDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B12;

    B5:
        return;

    B12:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B11;
        TailCall(Sekai.Mysekai.SiteLayoutEditor.ToggleOnShowFixture);

    B9:
        if (x0 == 0) goto B11;
        TailCall(Sekai.Mysekai.SiteLayoutEditor.ToggleOffShowFixture);

    B11:
        UnresolvedCall();
    }

    private void OnRotationCameraAction(MysekaiEventDataBase obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        if (x0 == 0) goto B14;
        Mysekai.RoadEditStateMachine.GetCurrentIRoadEditState(/* … */);
        if (x0 == 0) goto B5;
        if (x9 == 0) goto B16;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B10;

    B16:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B17:
        TailJumpIndirect(x2);

    B14:
        UnresolvedCall();
    }

    protected override void OnTap(GestureEventData eventData, Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        Mysekai.RoadEditStateMachine.GetCurrentIRoadEditState(/* … */);
        if (x0 == 0) goto B11;
        if (x9 == 0) goto B14;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B14:
        UnresolvedCall();
        goto B15;

    B9:

    B15:
        CallIndirect(x9);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

    private void RemoveAroundTargetTileData(List<FixtureController> targetList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B21;
        if (x21 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B47:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B25;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B26;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B23;
        Mysekai.GridSize.op_Implicit(/* … */);
        _ = Mysekai.FixtureController.UId;
        Mysekai.GridData.RemoveJointData(/* … */);
        if (x8 == 0) goto B24;
        _ = Mysekai.FixtureController.UId;
        if (x24 == 0) goto B22;
        Mysekai.MysekaiSiteView.RemoveFixture(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        Mysekai.FixtureSiteLayoutedManager.RemoveSiteLayoutedData(/* … */);
        goto B7;

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();
        goto B28;

    B23:
        UnresolvedCall();
        goto B28;

    B24:
        UnresolvedCall();
        goto B28;

    B25:
        UnresolvedCall();
        goto B28;

    B26:
        UnresolvedCall();
        goto B28;

    B27:
        UnresolvedCall();

    B28:

    B29:
        UnresolvedCall();
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;

    B48:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B21;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void RemoveFixture()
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
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        if (x0 == 0) goto B86;
        _ = Mysekai.RoadEditModel.PlanningDataList;
        if (x0 == 0) goto B72;
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B72;
        if (x0 == 0) goto B86;
        _ = Mysekai.RoadEditModel.PlanningDataList;
        if (x0 == 0) goto B86;
        if (x9 == 0) goto B113;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B113:
        UnresolvedCall();
        goto B114;

    B12:

    B114:
        CallIndirect(x9);

    B14:
        if (x22 == 0) goto B73;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if (x22 == 0) goto B74;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        CallIndirect(x8);
        if (x0 == 0) goto B75;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B76;
        Mysekai.FixtureSiteLayoutedManager.RemoveSiteLayoutedData(/* … */);
        if (x8 == 0) goto B77;
        if (x0 == 0) goto B78;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B79;
        Mysekai.GridSize.op_Implicit(/* … */);
        if (x0 == 0) goto B80;
        _ = Mysekai.FixtureController.UId;
        if (x23 == 0) goto B82;
        Mysekai.MysekaiSiteModel.RemoveJointData(/* … */);
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B84;
        _ = Mysekai.FixtureController.UId;
        if (x22 == 0) goto B81;
        Mysekai.MysekaiSiteView.RemoveFixture(/* … */);
        goto B14;

    B41:
        if (x21 != 0) goto B44;
        goto B51;

    B43:
        if (x21 == 0) goto B51;

    B44:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);

    B51:
        if (x20 != 0) goto B87;
        // cmp w8, #8
        if (ArmCondition.NE) goto B72;
        if (x8 == 0) goto B86;
        Mysekai.LayoutEditorStateBase.SetFocus(/* … */);
        if (x0 == 0) goto B86;
        Mysekai.RoadEditModel.ClearPlanningData(/* … */);
        if (x0 == 0) goto B86;
        Mysekai.RoadEditModel.ClearSelectedTile(/* … */);
        if (x0 == 0) goto B86;
        Mysekai.RoadEditView.RemovePlannedData(/* … */);
        if (x8 == 0) goto B86;
        if (x0 == 0) goto B86;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w9 != 0) goto B117;
        UnresolvedCall();

    B117:
        Mysekai.SiteLayoutUtility.UpdateConnectRoad(/* … */);
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        Mysekai.RoadEditState.HideActionSelector(/* … */);
        Mysekai.LayoutEditorStateBase.RegisterLayoutCheckCallback(/* … */);
        if (x8 == 0) goto B86;
        if ((w9 & (1UL << 0)) == 0) goto B67;
        if ((w8 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();

    B65:
        if (x0 == 0) goto B86;
        goto B71;

    B67:
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:
        if (x0 == 0) goto B86;

    B71:
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);

    B72:
        return;

    B73:
        UnresolvedCall();
        goto B85;

    B74:
        UnresolvedCall();
        goto B85;

    B75:
        UnresolvedCall();
        goto B85;

    B76:
        UnresolvedCall();
        goto B85;

    B77:
        UnresolvedCall();
        goto B85;

    B78:
        UnresolvedCall();
        goto B85;

    B79:
        UnresolvedCall();
        goto B85;

    B80:
        UnresolvedCall();
        goto B85;

    B81:
        UnresolvedCall();
        goto B85;

    B82:
        UnresolvedCall();
        goto B85;

    B83:
        UnresolvedCall();
        goto B85;

    B84:
        UnresolvedCall();

    B85:

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;

    B107:
        // cmp w1, #1
        if (ArmCondition.NE) goto B111;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B44;
        goto B51;

    B111:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void RemoveFixtureAll()
    {
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        Mysekai.RoadEditState.RemoveFixtureList(/* … */);
        Mysekai.LayoutEditorStateBase.SetFocus(/* … */);
        Mysekai.RoadEditState.HideActionSelector(/* … */);
        Mysekai.LayoutEditorStateBase.RegisterLayoutCheckCallback(/* … */);
        if (x8 == 0) goto B10;
        if ((w9 & (1UL << 0)) == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B10;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B10;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void RemoveFixtureList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B25;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        goto B10;

    B27:
        Mysekai.MysekaiSiteView.RemoveFixture(/* … */);

    B28:
        // cmp x27, x8
        if (ArmCondition.GE) goto B24;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B32;
        _ = Mysekai.FixtureController.FixtureId;
        if (w9 == 0) goto B33;

    B31:
        Mysekai.MysekaiFixtureUtility.IsRoad(/* … */);
        if (w0 == 0) goto B28;
        goto B18;

    B32:
        UnresolvedCall();
        _ = Mysekai.FixtureController.FixtureId;
        if (w9 != 0) goto B31;

    B33:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsRoad(/* … */);
        if (w0 == 0) goto B28;

    B18:
        Mysekai.FixtureController.CanCleanUp(/* … */);
        if (w0 == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        Mysekai.FixtureSiteLayoutedManager.RemoveSiteLayoutedData(/* … */);
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B25;
        _ = Mysekai.FixtureController.CurrentGridSize;
        Mysekai.GridData.RemoveJointData(/* … */);
        if (x8 == 0) goto B25;
        if (x0 != 0) goto B27;

    B25:
        UnresolvedCall();

    B24:
        return;
    }

    public void RemoveOldRoad(FixtureController target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B19;
        if (x20 == 0) goto B13;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B13;
        Mysekai.GridData.GetTileData(/* … */);
        if (w9 == 0) goto B18;
        // tst x0, #0xff
        if (ArmCondition.EQ) goto B19;

    B9:
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B13;
        Mysekai.RoadEditState.CreateRemoveTargetList(/* … */);
        TailCall(Sekai.Mysekai.RoadEditState.RemoveAroundTargetTileData);

    B18:
        UnresolvedCall();
        // tst x22, #0xff
        if (ArmCondition.NE) goto B9;

    B19:
        return;

    B13:
        UnresolvedCall();
    }

    public void RemoveOverlapRoad()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B59:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B27;
        _ = Mysekai.FixtureController.GridSizeOrigin;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B28;
        _ = Mysekai.FixtureController.UId;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        Mysekai.SiteLayoutUtility.IsOverlapJointObject(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x8 == 0) goto B32;
        _ = Mysekai.FixtureController.UId;
        if (x22 == 0) goto B31;
        Mysekai.MysekaiSiteModel.RemoveTileData(/* … */);
        if (x8 == 0) goto B33;
        _ = Mysekai.FixtureController.UId;
        if (x22 == 0) goto B29;
        Mysekai.MysekaiSiteView.RemoveFixture(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        Mysekai.FixtureSiteLayoutedManager.RemoveSiteLayoutedData(/* … */);
        goto B5;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();
        goto B34;

    B27:
        UnresolvedCall();
        goto B34;

    B28:
        UnresolvedCall();
        goto B34;

    B29:
        UnresolvedCall();
        goto B34;

    B30:
        UnresolvedCall();
        goto B34;

    B31:
        UnresolvedCall();
        goto B34;

    B32:
        UnresolvedCall();
        goto B34;

    B33:
        UnresolvedCall();

    B34:

    B35:
        UnresolvedCall();
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;

    B60:
        // cmp w1, #1
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B25;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RemovePlannedData()
    {
        if (x0 == 0) goto B4;
        Mysekai.RoadEditModel.ClearPlanningData(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.RoadEditModel.ClearSelectedTile(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.RoadEditView.RemovePlannedData);

    B4:
        UnresolvedCall();
    }

    private void RemovePreviewFixture(FixtureController target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B34;
        _ = Mysekai.FixtureController.Center;
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        Mysekai.GridData.GetTileData(/* … */);
        if (w8 == 0) goto B8;
        _ = Mysekai.TileData.IsExists;
        if (w0 != 0) goto B9;
        goto B27;

    B8:
        UnresolvedCall();
        _ = Mysekai.TileData.IsExists;
        if (w0 == 0) goto B27;

    B9:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = Mysekai.TileData.Center;
        if (w9 == 0) goto B37;
        Mysekai.GridPosition.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        goto B27;

    B37:
        UnresolvedCall();
        Mysekai.GridPosition.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B15:
        if (w8 == 0) goto B40;
        if (x22 != 0) goto B41;

    B39:
        goto B25;

    B40:
        UnresolvedCall();
        if (x22 == 0) goto B39;

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        // cmp w22, w9
        if (ArmCondition.HS) goto B35;

    B25:
        _ = Mysekai.FixtureController.UId;
        if (w8 == 0) goto B28;
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;

    B27:
        return;

    B28:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B29:
        if (x0 == 0) goto B34;
        Mysekai.RoadEditView.HidePlacedFixture(/* … */);
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B34;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B34;
        Mysekai.GridSize.op_Implicit(/* … */);
        _ = Mysekai.FixtureController.UId;
        if (x20 == 0) goto B34;
        TailCall(Sekai.Mysekai.RoadEditModel.RemovePreviewJointData);

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
    }

    public void RemovePutData(GridPosition center, Vector3Int size, MysekaiUniqueID uid, int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B10;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.RemoveJointData);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public override void SelectFixture(FixtureController fixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B14;
        _ = Mysekai.FixtureController.UId;
        if (x19 == 0) goto B14;
        _ = Mysekai.FixtureController.UId;
        if (w8 == 0) goto B10;
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B7:
        return;

    B8:
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        if (x19 != 0) goto B12;
        goto B14;

    B10:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B11:
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);

    B12:
        Mysekai.FixtureController.GetGridPosition(/* … */);
        _ = Mysekai.FixtureController.FixtureDirection;
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutEditData>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B14;
        Mysekai.LayoutEditorStateBase.SetFocus(/* … */);
        TailCall(Sekai.Mysekai.FixtureController.PlayScaleAnimation);

    B14:
        UnresolvedCall();
    }

    protected override void SetupEditAction()
    {
        return;
    }

    public void UpdateConnectPreview()
    {
        // Generated implementations: 2, 68 bytes total.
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
        if (x0 == 0) goto B62;
        Mysekai.RoadEditModel.ClearPlanningGridData(/* … */);
        if (x0 == 0) goto B62;
        _ = Mysekai.RoadEditModel.PlanningDataList;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B25;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B105;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B105:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x21 == 0) goto B57;
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.UId;
        _ = Mysekai.FixtureController.LayoutData;
        if (x22 == 0) goto B58;
        Mysekai.RoadEditModel.AddJointData(/* … */);
        goto B14;

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B63;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        if (x20 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if ((w9 & (1UL << 0)) != 0) goto B106;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B106:
        if ((w9 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B55;
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B56;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B29;
        _ = Mysekai.FixtureController.LayoutData;
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.UId;
        Mysekai.RoadEditState.CanPutRoad(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        Mysekai.RoadEditState.RemovePreviewFixture(/* … */);
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.UId;
        _ = Mysekai.FixtureController.LayoutData;
        if (x22 == 0) goto B61;
        Mysekai.RoadEditModel.AddJointData(/* … */);
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B60;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B29;

    B42:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B43:
        if (x8 == 0) goto B62;
        if (w8 == 0) goto B108;
        if (x1 != 0) goto B110;
        goto B48;

    B108:
        UnresolvedCall();
        if (x1 != 0) goto B110;

    B48:
        if (w9 != 0) goto B109;
        UnresolvedCall();

    B109:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B110:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x8 == 0) goto B62;
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        Mysekai.SiteLayoutUtility.UpdateConnectRoad(/* … */);
        return;

    B55:
        UnresolvedCall();
        goto B68;

    B56:
        UnresolvedCall();
        goto B68;

    B57:
        UnresolvedCall();
        goto B68;

    B58:
        UnresolvedCall();
        goto B68;

    B59:
        UnresolvedCall();
        goto B68;

    B60:
        UnresolvedCall();
        goto B68;

    B61:
        UnresolvedCall();
        goto B68;

    B62:
        UnresolvedCall();

    B63:
        if ((w8 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();

    B65:
        if ((w8 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();

    B67:
        UnresolvedCall();
        UnresolvedCall();

    B68:
        goto B96;
        goto B96;
        goto B96;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;

    B96:
        // cmp w1, #1
        if (ArmCondition.NE) goto B99;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B27;
        goto B102;

    B99:
        UnresolvedCall();
        goto B104;

    B100:
        // cmp w1, #1
        if (ArmCondition.NE) goto B103;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B43;

    B102:
        UnresolvedCall();

    B103:
        UnresolvedCall();

    B104:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateConnectRoad()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w9 == 0) goto B10;
        TailCall(Sekai.Mysekai.SiteLayoutUtility.UpdateConnectRoad);

    B10:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.SiteLayoutUtility.UpdateConnectRoad);

    B7:
        UnresolvedCall();
    }

    public void UpdatePlacedRoadList()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        Mysekai.MysekaiSiteModel.GetPlacedFixtureUniqueIdList(/* … */);
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B6;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        Mysekai.MysekaiFixtureUtility.IsRoad(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        Mysekai.FixtureController.SetVisible(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        goto B6;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        if (x0 == 0) goto B25;
        Mysekai.RoadEditView.SetPlacedRoadList(/* … */);
        return;

    B22:
        UnresolvedCall();
        goto B24;

    B23:
        UnresolvedCall();

    B24:

    B25:
        UnresolvedCall();
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B20;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateTileData(FixtureController target)
    {
        if (x8 == 0) goto B4;
        if (x1 == 0) goto B4;
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.UId;
        _ = Mysekai.FixtureController.LayoutData;
        if (x20 == 0) goto B4;
        Mysekai.MysekaiSiteModel.AddJointData(/* … */);
        TailCall(Sekai.Mysekai.LayoutEditorStateBase.RegisterLayoutCheckCallback);

    B4:
        UnresolvedCall();
    }

    public RoadEditModel get_EditModel()
    {
        return Result();
    }

    public RoadEditView get_EditView()
    {
        return Result();
    }

    public LayoutEditData get_SelectedTarget()
    {
        return Result();
    }

    public MysekaiSiteType get_SiteType()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.get_SiteType);

    B3:
        UnresolvedCall();
    }

    public TutorialGuideController get_TutorialGuideController()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
