// Sekai.Mysekai.FenceEditState
namespace Sekai.Mysekai;

class FenceEditState
{
    public FenceEditState(SiteLayoutEditor controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.FenceEditView>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.FenceEditModel>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.FenceEditStateMachine>(/* … */);
        TailCall(Unresolved);
    }

    private bool CanPutFence(FixtureLayoutData layout, int fixtureId, MysekaiUniqueID ignoreUid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B45;
        if (ArmCondition.EQ) goto B5;
        // cmp w9, #0x10, lsl #12
        if (ArmCondition.HS) goto B46;

    B5:
        goto B44;

    B46:

    B47:
        goto B9;

    B8:
        if (ArmCondition.EQ) goto B54;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B43;
        if (w8 == 0) goto B19;
        _ = Mysekai.TileData.IsExists;
        if (w0 != 0) goto B20;
        goto B31;

    B19:
        UnresolvedCall();
        _ = Mysekai.TileData.IsExists;
        if (w0 == 0) goto B31;

    B20:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        _ = Mysekai.TileData.FixtureId;
        if (w9 != 0) goto B50;
        UnresolvedCall();

    B50:
        Mysekai.MysekaiFixtureUtility.IsFence(/* … */);
        if (w0 == 0) goto B43;
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        _ = Mysekai.TileData.UId;
        if (w9 == 0) goto B53;
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        goto B31;

    B53:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B31:
        if (w8 == 0) goto B34;
        _ = Mysekai.TileData.IsJointExists;
        if (w0 == 0) goto B8;
        goto B35;

    B34:
        UnresolvedCall();
        _ = Mysekai.TileData.IsJointExists;
        if (w0 == 0) goto B8;

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        _ = Mysekai.TileData.JointFixtureUIDs;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B8;
        _ = Mysekai.FixtureController.FixtureId;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B8;
        goto B43;

    B54:
        // cmp w26, w10
        if (ArmCondition.NE) goto B47;
        goto B44;

    B43:

    B44:
        return Result();

    B45:
        UnresolvedCall();
    }

    public bool CanPutFence(FixtureLayoutData layout, int fixtureId, bool simulate)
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

    B2:
        if (x25 == 0) goto B81;
        Mysekai.GridSize.op_Implicit(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B77;
        // cmp w1, #1
        if (ArmCondition.LT) goto B65;

    B6:
        goto B9;

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B8:
        // cmp w25, w1
        if (ArmCondition.EQ) goto B94;

    B9:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x9 == 0) goto B81;
        if (x8 == 0) goto B81;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B79;
        if (w8 == 0) goto B19;
        _ = Mysekai.TileData.IsExists;
        if (w0 != 0) goto B20;
        goto B25;

    B19:
        UnresolvedCall();
        _ = Mysekai.TileData.IsExists;
        if (w0 == 0) goto B25;

    B20:
        if (w8 != 0) goto B88;
        UnresolvedCall();

    B88:
        _ = Mysekai.TileData.FixtureId;
        if (w9 != 0) goto B90;
        UnresolvedCall();

    B90:
        Mysekai.MysekaiFixtureUtility.IsFence(/* … */);
        if (w0 == 0) goto B80;

    B25:
        if (w8 == 0) goto B28;
        _ = Mysekai.TileData.IsJointExists;
        if (w0 == 0) goto B8;
        goto B29;

    B28:
        UnresolvedCall();
        _ = Mysekai.TileData.IsJointExists;
        if (w0 == 0) goto B8;

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        Mysekai.GridPosition.op_Equality(/* … */);
        if (w0 == 0) goto B37;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        _ = Mysekai.TileData.Center;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B79;

    B37:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        _ = Mysekai.TileData.JointFixtureUIDs;
        if (x0 == 0) goto B81;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B41:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B7;
        if ((w9 & (1UL << 0)) != 0) goto B91;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B46;
        goto B47;

    B91:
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
        if (x22 == 0) goto B53;
        _ = Mysekai.FixtureController.FixtureId;
        // cmp w0, w23
        if (ArmCondition.EQ) goto B41;
        goto B78;

    B52:
        UnresolvedCall();
        goto B82;

    B53:
        UnresolvedCall();
        goto B82;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;

    B92:
        // cmp w1, #1
        if (ArmCondition.NE) goto B97;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B8;
        goto B96;

    B94:
        // cmp w8, w0
        if (ArmCondition.NE) goto B6;

    B65:
        if (w22 == 0) goto B77;
        // cmp w1, #1
        if (ArmCondition.LT) goto B77;

    B68:

    B69:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x25 == 0) goto B81;
        if (x0 == 0) goto B81;
        _ = Mysekai.FenceEditModel.SelectedTileList;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B79;
        // cmp w8, w24
        if (ArmCondition.NE) goto B69;
        // cmp w20, w9
        if (ArmCondition.NE) goto B68;
        goto B80;

    B77:
        goto B80;

    B78:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B79:

    B80:
        return Result();

    B81:
        UnresolvedCall();

    B96:
        UnresolvedCall();

    B82:

    B97:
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

    public UniTask<FixtureController> CreateFence()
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
        if (x19 == 0) goto B61;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B61;
        if (ArmCondition.EQ) goto B6;
        // cmp w9, #0x10, lsl #12
        if (ArmCondition.HS) goto B7;

    B6:
        return Result();

    B7:
        if (x9 == 0) goto B62;
        goto B10;

    B9:
        // cmp w9, w8
        if (ArmCondition.EQ) goto B6;

    B10:
        goto B13;

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B68:
        // cmp w28, w8
        if (ArmCondition.EQ) goto B9;

    B13:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        Mysekai.GridPosition.op_Addition(/* … */);
        Mysekai.GridData.GetTileData(/* … */);
        if (w8 == 0) goto B18;
        _ = Mysekai.TileData.IsJointExists;
        if (w0 == 0) goto B68;
        goto B19;

    B18:
        UnresolvedCall();
        _ = Mysekai.TileData.IsJointExists;
        if (w0 == 0) goto B68;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = Mysekai.TileData.JointFixtureUIDs;
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if ((w9 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B70:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B23;
        _ = Mysekai.FixtureController.UId;
        _ = Mysekai.FixtureController.UId;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.FixtureId;
        // cmp w26, w0
        if (ArmCondition.NE) goto B38;
        _ = Mysekai.FixtureController.Center;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        Mysekai.GridPosition.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B38:
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        goto B23;

    B41:
        UnresolvedCall();
        goto B74;

    B42:
        UnresolvedCall();
        goto B74;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B68;
        UnresolvedCall();

    B61:
        UnresolvedCall();

    B62:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        Mysekai.GridPosition.op_Addition(/* … */);
        UnresolvedCall();

    B74:

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerable<FixtureController> GetFixturesWithoutFence()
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
        Mysekai.FenceEditState.GetSelectTileOnField(/* … */);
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

    private FixtureController GetTouchedEditTarget(List<RaycastHit> result)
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
        if (x0 == 0) goto B94;
        _ = Mysekai.FenceEditModel.PlanningDataList;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B144;
        if (x21 == 0) goto B94;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B113;
        if ((w9 & (1UL << 0)) != 0) goto B121;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B121:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.RaycastHit.collider;
        if (x0 == 0) goto B87;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B86;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B85;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B84;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B88;
        _ = Mysekai.FenceEditModel.PlanningDataList;
        if (x0 == 0) goto B138;
        if (x9 == 0) goto B125;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B125:
        UnresolvedCall();
        goto B126;

    B26:

    B126:
        CallIndirect(x9);

    B28:
        if (x21 == 0) goto B63;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B129;
        if (x21 == 0) goto B64;
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);
        if (x0 == 0) goto B66;
        if (x0 == 0) goto B65;
        _ = Mysekai.FixtureController.UId;
        if (x20 == 0) goto B67;
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if (x22 != 0) goto B52;
        goto B130;

    B129:
        if (x22 == 0) goto B130;

    B52:
        if (x9 == 0) goto B56;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;

    B56:
        UnresolvedCall();
        goto B58;

    B57:

    B58:
        CallIndirect(x8);

    B130:
        if (x21 != 0) goto B137;
        // cmp w23, #3
        if (ArmCondition.EQ) goto B6;
        if (w23 == 0) goto B6;
        goto B81;

    B63:
        UnresolvedCall();
        goto B139;

    B64:
        UnresolvedCall();
        goto B139;

    B65:
        UnresolvedCall();
        goto B139;

    B66:
        UnresolvedCall();
        goto B139;

    B67:
        UnresolvedCall();
        goto B139;
        goto B133;
        goto B133;
        goto B133;
        goto B133;
        goto B133;
        goto B133;
        goto B133;
        goto B133;
        goto B133;

    B133:
        // cmp w1, #1
        if (ArmCondition.NE) goto B135;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B52;
        goto B130;

    B135:

    B136:
        UnresolvedCall();
        goto B99;

    B84:
        UnresolvedCall();
        goto B139;

    B85:
        UnresolvedCall();
        goto B139;

    B86:
        UnresolvedCall();
        goto B139;

    B87:
        UnresolvedCall();
        goto B139;

    B137:
        UnresolvedCall();
        goto B139;

    B138:
        UnresolvedCall();
        goto B139;

    B88:
        UnresolvedCall();

    B139:

    B94:
        UnresolvedCall();
        goto B136;
        goto B142;
        goto B142;
        goto B142;
        goto B142;
        goto B141;

    B141:

    B99:
        goto B142;
        goto B142;
        goto B142;
        goto B142;
        goto B142;
        goto B142;
        goto B142;
        goto B142;
        goto B142;
        goto B142;
        goto B142;
        goto B142;
        goto B142;

    B142:
        // cmp w1, #1
        if (ArmCondition.NE) goto B116;
        UnresolvedCall();
        UnresolvedCall();

    B113:

    B81:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B145;

    B144:
        return Result();

    B145:
        UnresolvedCall();

    B116:
        UnresolvedCall();
        UnresolvedCall();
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
        if (w8 == 0) goto B32;
        if (x21 == 0) goto B33;

    B6:
        if (x20 == 0) goto B36;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        Mysekai.FenceEditState.GetTouchedEditTarget(/* … */);
        if (x0 != 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if ((w9 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B76:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = UnityEngine.RaycastHit.collider;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B44;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B42;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B40;
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x8 == 0) goto B45;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 != 0) goto B38;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B46;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B9;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        Mysekai.MysekaiFixtureUtility.IsFence(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        goto B38;

    B32:
        UnresolvedCall();
        if (x21 != 0) goto B6;

    B33:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B7;

    B36:
        UnresolvedCall();

    B37:

    B38:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B39:
        return Result();

    B40:
        UnresolvedCall();
        goto B48;

    B41:
        UnresolvedCall();
        goto B48;

    B42:
        UnresolvedCall();
        goto B48;

    B43:
        UnresolvedCall();
        goto B48;

    B44:
        UnresolvedCall();
        goto B48;

    B45:
        UnresolvedCall();
        goto B48;

    B46:
        UnresolvedCall();
        goto B48;

    B47:
        UnresolvedCall();

    B48:
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;

    B77:
        // cmp w1, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B79;
        goto B39;

    B79:
        UnresolvedCall();

    B80:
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
        if (x0 == 0) goto B5;
        Mysekai.FenceEditModel.ClearPlanningData(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.FenceEditView.ClearPlannedFixtureList(/* … */);
        if (x1 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.HUD.MysekaiGridController.SetFocus);

    B5:
        UnresolvedCall();
    }

    private bool IsRemoveTarget(FixtureController fixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        _ = Mysekai.FixtureController.FixtureId;
        if (w9 == 0) goto B12;
        Mysekai.MysekaiFixtureUtility.IsFence(/* … */);
        if (w0 == 0) goto B13;

    B11:
        TailCall(Sekai.Mysekai.FixtureController.CanCleanUp);

    B12:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsFence(/* … */);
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
        if (x0 == 0) goto B21;
        Mysekai.FenceEditStateMachine.GetCurrentIFenceEditState(/* … */);
        if (x0 == 0) goto B26;
        if (x9 == 0) goto B24;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B24:
        UnresolvedCall();
        goto B25;

    B9:

    B25:
        CallIndirect(x9);

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        if (x0 == 0) goto B21;
        Mysekai.FenceEditModel.ClearTargetData(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        Mysekai.TutorialGuideController.RemoveGuideFixture(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x8 == 0) goto B21;

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    public override void OnClickDecideButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        Mysekai.FenceEditStateMachine.GetCurrentIFenceEditState(/* … */);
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
        // Async MoveNext: 2268 bytes, 176 blocks, 67 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FenceEditModel.SetTargetData x1
        // Async call: Sekai.Mysekai.FenceTargetData..ctor x1
        // Async call: Sekai.Mysekai.FixtureSelectorEventData.get_FixtureId x3
        // Async call: Sekai.Mysekai.LayoutEditorStateBase.UnSelectFixture x1
        // Async call: Sekai.Mysekai.TutorialGuideController.IsTutorialNavigation x1
        // Async call: Sekai.Mysekai.TutorialGuideController.PublishForcusCamera x1
        // Async call: Sekai.Mysekai.TutorialGuideController.PublishTapNavigation x1
        // Async call: Sekai.Mysekai.TutorialGuideController.SetupGuild x1
        // Async call: Sekai.Mysekai.TutorialGuideController.ShowTutorialGuideFixture x1
        // Async call: Sekai.Mysekai.TutorialGuideController.UpdateGuideStatus x1
        // Async call: UnityEngine.Component.get_transform x2
        // Async call: UnityEngine.Transform.get_position x2
        // Generated implementations: 2, 2280 bytes total.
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

    B2:
        if (x0 == 0) goto B12;
        Mysekai.FenceEditStateMachine.GetCurrentIFenceEditState(/* … */);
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

    protected override void OnDragEnd(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        Mysekai.FenceEditStateMachine.GetCurrentIFenceEditState(/* … */);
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
        UnresolvedCall();

    B2:
        Mysekai.FenceEditState.GetSelectTile(/* … */);
        if (w8 == 0) goto B5;
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x0 == 0) goto B15;
        Mysekai.FenceEditStateMachine.GetCurrentIFenceEditState(/* … */);
        if (x0 == 0) goto B4;
        if (x9 == 0) goto B17;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B10;

    B17:
        UnresolvedCall();
        goto B18;

    B13:

    B18:
        CallIndirect(x9);
        return;

    B15:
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
        Mysekai.FenceEditModel.ChangeLayoutType(/* … */);
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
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
        if (x0 == 0) goto B16;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x0 == 0) goto B16;
        Mysekai.FenceEditModel.ClearTargetData(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        Mysekai.GridData.SetupGridData(/* … */);
        Mysekai.FenceEditState.HideActionSelector(/* … */);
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
        if (x0 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Exit(/* … */);
        if (x0 == 0) goto B12;
        Mysekai.FenceEditModel.SetTargetData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        Mysekai.EventDispatcher.Remove(/* … */);
        if (x0 == 0) goto B12;
        Mysekai.FenceEditModel.ClearPlanningData(/* … */);
        if (x0 == 0) goto B12;
        Mysekai.FenceEditView.ClearPlannedFixtureList(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        TailCall(Sekai.Mysekai.TutorialGuideController.Dispose);

    B12:
        UnresolvedCall();
    }

    protected override void OnLongTap(GestureEventData eventData, Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        Mysekai.FenceEditStateMachine.GetCurrentIFenceEditState(/* … */);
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
        Mysekai.FenceEditStateMachine.GetCurrentIFenceEditState(/* … */);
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

    private void OnPushRotationButton()
    {
        // Generated implementations: 1, 180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x8 == 0) goto B17;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = Mysekai.FixtureController.UId;
        if (x20 == 0) goto B17;
        Mysekai.FixtureManager.GetFixture(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B17;
        _ = Mysekai.FixtureController.FixtureDirection;
        if (x0 == 0) goto B17;
        Mysekai.FixtureController.RotationSquareToRight(/* … */);
        Mysekai.FenceEditState.<OnPushRotationButton>g__IsRotationEnd|45_0(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B11:
        if (x0 == 0) goto B17;
        Mysekai.FixtureController.RotationSquareToRight(/* … */);
        Mysekai.FenceEditState.<OnPushRotationButton>g__IsRotationEnd|45_0(/* … */);
        if (w0 == 0) goto B11;

    B13:
        if (x1 == 0) goto B17;
        if (x0 == 0) goto B17;
        Mysekai.HUD.MysekaiGridController.SetFocus(/* … */);
        Mysekai.FenceEditState.UpdateConnectPreview(/* … */);

    B16:
        return;

    B17:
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
        Mysekai.FenceEditStateMachine.GetCurrentIFenceEditState(/* … */);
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
        Mysekai.FenceEditStateMachine.GetCurrentIFenceEditState(/* … */);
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
        Mysekai.FenceEditStateMachine.GetCurrentIFenceEditState(/* … */);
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
        Mysekai.FenceEditStateMachine.GetCurrentIFenceEditState(/* … */);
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
        Mysekai.FenceEditStateMachine.GetCurrentIFenceEditState(/* … */);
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

    B2:
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        if (x0 == 0) goto B88;
        _ = Mysekai.FenceEditModel.PlanningDataList;
        if (x0 == 0) goto B74;
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B74;
        if (x0 == 0) goto B88;
        _ = Mysekai.FenceEditModel.PlanningDataList;
        if (x0 == 0) goto B88;
        if (x9 == 0) goto B115;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B115:
        UnresolvedCall();
        goto B116;

    B12:

    B116:
        CallIndirect(x9);

    B14:
        if (x22 == 0) goto B75;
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
        if (x22 == 0) goto B76;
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
        if (x0 == 0) goto B77;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B78;
        Mysekai.FixtureSiteLayoutedManager.RemoveSiteLayoutedData(/* … */);
        if (x8 == 0) goto B79;
        if (x0 == 0) goto B80;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B81;
        Mysekai.GridSize.op_Implicit(/* … */);
        if (x0 == 0) goto B82;
        _ = Mysekai.FixtureController.UId;
        if (x23 == 0) goto B84;
        Mysekai.MysekaiSiteModel.RemoveJointData(/* … */);
        if (x8 == 0) goto B85;
        if (x0 == 0) goto B86;
        _ = Mysekai.FixtureController.UId;
        if (x22 == 0) goto B83;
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
        if (x20 != 0) goto B89;
        // cmp w8, #8
        if (ArmCondition.NE) goto B74;
        if (x1 == 0) goto B88;
        if (x0 == 0) goto B88;
        Mysekai.HUD.MysekaiGridController.SetFocus(/* … */);
        if (x0 == 0) goto B88;
        Mysekai.FenceEditModel.ClearPlanningData(/* … */);
        if (x0 == 0) goto B88;
        Mysekai.FenceEditView.ClearPlannedFixtureList(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();

    B59:
        if (x8 == 0) goto B88;
        if (x0 == 0) goto B88;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w9 != 0) goto B119;
        UnresolvedCall();

    B119:
        Mysekai.SiteLayoutUtility.UpdateConnectFence(/* … */);
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        Mysekai.FenceEditState.HideActionSelector(/* … */);
        Mysekai.LayoutEditorStateBase.RegisterLayoutCheckCallback(/* … */);
        if (x8 == 0) goto B88;
        if ((w9 & (1UL << 0)) == 0) goto B69;
        if ((w8 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();

    B67:
        if (x0 == 0) goto B88;
        goto B73;

    B69:
        if ((w8 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();

    B71:
        if (x0 == 0) goto B88;

    B73:
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);

    B74:
        return;

    B75:
        UnresolvedCall();
        goto B87;

    B76:
        UnresolvedCall();
        goto B87;

    B77:
        UnresolvedCall();
        goto B87;

    B78:
        UnresolvedCall();
        goto B87;

    B79:
        UnresolvedCall();
        goto B87;

    B80:
        UnresolvedCall();
        goto B87;

    B81:
        UnresolvedCall();
        goto B87;

    B82:
        UnresolvedCall();
        goto B87;

    B83:
        UnresolvedCall();
        goto B87;

    B84:
        UnresolvedCall();
        goto B87;

    B85:
        UnresolvedCall();
        goto B87;

    B86:
        UnresolvedCall();

    B87:

    B88:
        UnresolvedCall();

    B89:
        UnresolvedCall();
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;

    B109:
        // cmp w1, #1
        if (ArmCondition.NE) goto B113;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B44;
        goto B51;

    B113:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void RemoveFixtureAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        Mysekai.FenceEditState.RemoveFixtureList(/* … */);
        if (x1 == 0) goto B17;
        if (x0 == 0) goto B17;
        Mysekai.HUD.MysekaiGridController.SetFocus(/* … */);
        Mysekai.FenceEditState.HideActionSelector(/* … */);
        Mysekai.LayoutEditorStateBase.RegisterLayoutCheckCallback(/* … */);
        if (x8 == 0) goto B17;
        if ((w9 & (1UL << 0)) == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B17;
        goto B14;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B17;

    B14:
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        Mysekai.FixtureManager.GetAllFixture(/* … */);
        if (x19 == 0) goto B17;
        Mysekai.MysekaiFenceDrawManager.RefreshFenceMatrix(/* … */);
        return;

    B17:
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
        if (x0 == 0) goto B24;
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
        Mysekai.MysekaiFixtureUtility.IsFence(/* … */);
        if (w0 == 0) goto B28;
        goto B18;

    B32:
        UnresolvedCall();
        _ = Mysekai.FixtureController.FixtureId;
        if (w9 != 0) goto B31;

    B33:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsFence(/* … */);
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

    public void RemoveOldFence(FixtureController target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B9;
        if (x20 == 0) goto B13;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B13;
        Mysekai.GridData.GetTileData(/* … */);
        if (w8 == 0) goto B10;
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B9:
        return;

    B10:
        UnresolvedCall();
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B11:
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B13;
        Mysekai.FenceEditState.CreateRemoveTargetList(/* … */);
        Mysekai.FenceEditState.RemoveAroundTargetTileData(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    public void RemoveOverlapFence()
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
        if (x0 == 0) goto B3;
        Mysekai.FenceEditModel.ClearPlanningData(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.FenceEditView.ClearPlannedFixtureList);

    B3:
        UnresolvedCall();
    }

    private void RemovePreviewFixture(FixtureController target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B25;
        _ = Mysekai.FixtureController.Center;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        Mysekai.GridData.GetTileData(/* … */);
        if (w8 == 0) goto B8;
        _ = Mysekai.TileData.IsExists;
        if (w0 != 0) goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();
        _ = Mysekai.TileData.IsExists;
        if (w0 == 0) goto B7;

    B9:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = Mysekai.TileData.Center;
        if (w9 == 0) goto B27;
        Mysekai.GridPosition.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        goto B15;

    B27:
        UnresolvedCall();
        Mysekai.GridPosition.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = Mysekai.TileData.UId;
        _ = Mysekai.FixtureController.UId;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B25;
        Mysekai.FenceEditView.HidePlacedFixture(/* … */);
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B25;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B25;
        Mysekai.GridSize.op_Implicit(/* … */);
        if (x20 == 0) goto B25;
        Mysekai.FenceEditModel.RemovePreviewJointData(/* … */);
        return;

    B25:
        UnresolvedCall();
    }

    public void RemovePutData(GridPosition center, Vector3Int size, MysekaiUniqueID uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B10;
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

    public override void SelectFixture(FixtureController fixtureController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp x8, x19
        if (ArmCondition.EQ) goto B11;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        SoundManager.PlaySEOneShot(/* … */);
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        if (x19 == 0) goto B12;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        _ = Mysekai.FixtureController.FixtureDirection;
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutEditData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutEditEventData>(/* … */);
        _ = Mysekai.FixtureController.UId;
        if (x21 == 0) goto B12;
        Mysekai.LayoutEditEventData.SetUID(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x1 == 0) goto B12;
        if (x0 == 0) goto B12;
        Mysekai.HUD.MysekaiGridController.SetFocus(/* … */);
        TailCall(Sekai.Mysekai.FixtureController.PlayScaleAnimation);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void SetEditTarget(FixtureController fixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        _ = Mysekai.FixtureController.FixtureDirection;
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutEditData>(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    protected override void SetupEditAction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
    }

    public void UpdateConnectFence()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w9 == 0) goto B10;
        TailCall(Sekai.Mysekai.SiteLayoutUtility.UpdateConnectFence);

    B10:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.SiteLayoutUtility.UpdateConnectFence);

    B7:
        UnresolvedCall();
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
        Mysekai.FenceEditModel.ClearPlanningGridData(/* … */);
        if (x0 == 0) goto B62;
        _ = Mysekai.FenceEditModel.PlanningDataList;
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
        Mysekai.FenceEditModel.AddJointData(/* … */);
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
        Mysekai.FenceEditState.CanPutFence(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        Mysekai.FenceEditState.RemovePreviewFixture(/* … */);
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.UId;
        _ = Mysekai.FixtureController.LayoutData;
        if (x22 == 0) goto B61;
        Mysekai.FenceEditModel.AddJointData(/* … */);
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
        Mysekai.SiteLayoutUtility.UpdateConnectFence(/* … */);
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

    public void UpdatePlacedFenceList()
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
        Mysekai.MysekaiFixtureUtility.IsFence(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        Mysekai.FixtureController.SetVisible(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        goto B6;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        if (x0 == 0) goto B25;
        Mysekai.FenceEditView.SetPlacedFenceList(/* … */);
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
        if (x19 == 0) goto B4;
        Mysekai.MysekaiSiteModel.AddJointData(/* … */);
        TailCall(Sekai.Mysekai.LayoutEditorStateBase.RegisterLayoutCheckCallback);

    B4:
        UnresolvedCall();
    }

    public FenceEditModel get_EditorModel()
    {
        return Result();
    }

    public FenceEditView get_EditorView()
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

    private void set_EditorModel(FenceEditModel value)
    {
        TailCall(Unresolved);
    }

    private void set_EditorView(FenceEditView value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 1.
}
