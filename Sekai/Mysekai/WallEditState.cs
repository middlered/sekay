// Sekai.Mysekai.WallEditState
namespace Sekai.Mysekai;

class WallEditState
{
    public WallEditState(SiteLayoutEditor controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<Mysekai.LayoutEditorStateBase>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        CallConstructor<Mysekai.MysekaiEventAction>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private bool CanMoveFixture(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        if (x8 == 0) goto B6;
        // cmp x8, x20
        return Result();

    B6:
        UnresolvedCall();
    }

    private UniTask ChangeWallAppearance(int fixtureId, int textureId, CancellationToken ct)
    {
        // Async MoveNext: 1140 bytes, 84 blocks, 33 conditional branches.
        // Async call: Sekai.Mysekai.LayoutEditorStateBase.RegisterLayoutCheckCallback x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.SetSurfaceAppearanceWallId x1
        // Async call: Sekai.Mysekai.RoomController.ChangeDoor x1
        // Async call: Sekai.Mysekai.RoomController.ChangeWallAppearance x1
        // Generated implementations: 2, 1152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<FixtureController> CreateFixtureController(FixtureSelectorEventData eventData, CancellationToken token)
    {
        // Async MoveNext: 3440 bytes, 232 blocks, 69 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterCustomFixtures x1
        // Async call: Sekai.MasterDataManager.GetMasterFixture x1
        // Async call: Sekai.Mysekai.FixtureSelectorEventData.IsCanvas x1
        // Async call: Sekai.Mysekai.FixtureSelectorEventData.get_FixtureId x7
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCanvasFixture x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCustomizedBondsHonorFixture x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCustomizedFixture x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCustomizedHonorFixture x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCustomizedMusicRecordFixture x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateFixture x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 3592 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private int GetCurrentLayerMaxHeight()
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B4;

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    private GridPosition GetPlaceableTile(GridPosition gridPosition, FixtureController fixtureController)
    {
        // Generated implementations: 1, 140 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B63;
        if (x8 == 0) goto B63;
        if (x0 == 0) goto B63;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B63;
        if (x0 == 0) goto B63;
        Mysekai.TileDataDictionary.GetTilesOnWallAsList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B63;
        if (x9 == 0) goto B82;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B10;

    B82:
        UnresolvedCall();
        goto B83;

    B13:

    B83:
        CallIndirect(x9);

    B15:
        if (x23 == 0) goto B56;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if (x23 == 0) goto B57;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B58;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        Mysekai.FieldUtility.ConvertWallPositionToPosition(/* … */);
        if (x19 == 0) goto B61;
        Mysekai.FixtureController.SetGridPosition(/* … */);
        if (x24 == 0) goto B59;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        Mysekai.SiteLayoutUtility.CanPutWall(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if (x20 != 0) goto B42;
        goto B49;

    B41:
        if (x20 == 0) goto B49;

    B42:
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        goto B48;

    B47:

    B48:
        CallIndirect(x8);

    B49:
        if (x19 != 0) goto B64;
        // cmp w21, #5
        if (ArmCondition.EQ) goto B52;
        if (w21 != 0) goto B55;

    B52:
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:

    B55:
        return Result();

    B56:
        UnresolvedCall();
        goto B62;

    B57:
        UnresolvedCall();
        goto B62;

    B58:
        UnresolvedCall();
        goto B62;

    B59:
        UnresolvedCall();
        goto B62;

    B60:
        UnresolvedCall();
        goto B62;

    B61:
        UnresolvedCall();

    B62:

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;

    B84:
        // cmp w1, #1
        if (ArmCondition.NE) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B42;
        goto B49;

    B86:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private GridPosition GetSelectTile(Ray ray)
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
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B70:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.RaycastHit.collider;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (x20 == 0) goto B41;
        if (x8 == 0) goto B42;
        // cmp w9, w10
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B44;
        _ = UnityEngine.Transform.position;
        Mysekai.FieldPosition.FromRaycastHit(/* … */);
        Mysekai.FieldPosition.ToGridPosition(/* … */);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B46;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        Mysekai.FieldUtility.AdjustWallPosition(/* … */);
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B72;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:

    B72:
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
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;

    B73:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B30;
        UnresolvedCall();

    B76:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override FixtureController GetTouchedFixture(Ray ray)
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
        if (w8 == 0) goto B36;
        if (x21 == 0) goto B37;

    B6:
        if (x20 == 0) goto B40;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if ((w9 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B79:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.RaycastHit.collider;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B44;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B42;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B46;
        if (x0 == 0) goto B45;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B26;
        // cmp x8, x20
        if (ArmCondition.NE) goto B8;

    B26:
        Mysekai.FixtureController.GetSettableLayoutType(/* … */);
        if (w0 != 0) goto B8;
        if (x8 == 0) goto B48;
        _ = Mysekai.FixtureController.UId;
        if (x21 == 0) goto B47;
        Mysekai.MysekaiSiteModel.GetPlacedLayoutType(/* … */);
        Mysekai.BitUtility.HasFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;
        if (x8 == 0) goto B49;
        Mysekai.BitUtility.HasAnyFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B34;

    B33:

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:
        return Result();

    B36:
        UnresolvedCall();
        if (x21 != 0) goto B6;

    B37:
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B7;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        goto B50;

    B42:
        UnresolvedCall();
        goto B50;

    B43:
        UnresolvedCall();
        goto B50;

    B44:
        UnresolvedCall();
        goto B50;

    B45:
        UnresolvedCall();
        goto B50;

    B46:
        UnresolvedCall();
        goto B50;

    B47:
        UnresolvedCall();
        goto B50;

    B48:
        UnresolvedCall();
        goto B50;

    B49:
        UnresolvedCall();

    B50:
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;

    B80:
        // cmp w1, #1
        if (ArmCondition.NE) goto B83;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B82;
        goto B35;

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private GridBound GetWallBound(FixtureController fixtureController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B56;
        if (x22 == 0) goto B61;
        _ = Mysekai.FixtureController.GridSizeOrigin;
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        CallConstructor<Mysekai.GridBound>(/* … */);
        Mysekai.GridBound.GetCenter(/* … */);
        if (w9 != 0) goto B50;
        UnresolvedCall();

    B50:
        if ((w8 & (1UL << 0)) == 0) goto B57;
        if (w9 == 0) goto B58;

    B52:
        // cmp w22, #0
        if ((w8 & (1UL << 0)) == 0) goto B59;

    B53:
        if (w8 == 0) goto B60;

    B54:
        // cmp w26, #0
        if (x8 == 0) goto B61;

    B19:
        // cmp w8, #0x20
        if (ArmCondition.HI) goto B25;
        // cmp w8, #0x10
        if (ArmCondition.EQ) goto B32;
        // cmp w8, #0x20
        if (ArmCondition.NE) goto B31;
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        Mysekai.GridPosition.op_Addition(/* … */);
        goto B64;

    B56:
        goto B66;

    B57:
        UnresolvedCall();
        if (w9 != 0) goto B52;

    B58:
        UnresolvedCall();
        // cmp w22, #0
        if ((w8 & (1UL << 0)) != 0) goto B53;

    B59:
        UnresolvedCall();
        if (w8 != 0) goto B54;

    B60:
        UnresolvedCall();
        // cmp w26, #0
        if (x8 != 0) goto B19;

    B61:
        UnresolvedCall();

    B25:
        // cmp w8, #0x40
        if (ArmCondition.EQ) goto B35;
        // cmp w8, #0x80
        if (ArmCondition.NE) goto B31;
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        Mysekai.GridPosition.op_Addition(/* … */);
        goto B65;

    B31:
        goto B66;

    B32:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        Mysekai.GridPosition.op_Addition(/* … */);

    B64:
        goto B65;

    B35:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        Mysekai.GridPosition.op_Addition(/* … */);

    B65:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.GridPosition.op_Subtraction(/* … */);
        CallConstructor<Mysekai.GridBound>(/* … */);

    B66:
        return Result();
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
        Mysekai.WallEditState.Reset(/* … */);
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B3;
        Mysekai.LayoutEditorStateBase.SetFocus(/* … */);
        Mysekai.WallEditState.HideActionSelector(/* … */);
        if (x8 == 0) goto B3;
        TailCall(Sekai.Mysekai.LayoutEditorStateBase.SetFocus);

    B3:
        UnresolvedCall();
    }

    private void OnChangeTargetWall(MysekaiEventDataBase dataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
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
        Mysekai.WallEditState.Reset(/* … */);
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B20;
        Mysekai.LayoutEditorStateBase.SetFocus(/* … */);
        Mysekai.WallEditState.HideActionSelector(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B20;
        Mysekai.WallEditState.SetActiveAllFixture(/* … */);
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B20;
        // cmp w10, #0x20
        if (ArmCondition.NE) goto B14;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        Mysekai.RoomController.HideDoor(/* … */);
        goto B17;

    B14:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        Mysekai.RoomController.ShowDoor(/* … */);

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<Mysekai.ChangeEditLayoutEventData>(/* … */);
        if (x19 == 0) goto B20;
        Mysekai.EventDispatcher.Publish(/* … */);
        TailCall(Sekai.Mysekai.WallEditState.HideActionSelector);

    B20:
        UnresolvedCall();
    }

    public override void OnClickCancelButton()
    {
        Mysekai.WallEditState.Reset(/* … */);
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B2;
        Mysekai.LayoutEditorStateBase.SetFocus(/* … */);
        Mysekai.WallEditState.HideActionSelector(/* … */);
        TailCall(Sekai.Mysekai.WallEditState.HideActionSelector);

    B2:
        UnresolvedCall();
    }

    public override void OnClickDecideButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B18;
        Mysekai.WallEditState.RemovePutData(/* … */);
        if (x8 == 0) goto B19;
        if (x20 == 0) goto B19;
        _ = Mysekai.FixtureController.LayoutData;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        Mysekai.FixtureLayoutData.SetLayoutType(/* … */);
        if (x8 == 0) goto B19;
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.UId;
        _ = Mysekai.FixtureController.LayoutData;
        if (x21 == 0) goto B19;
        Mysekai.MysekaiSiteModel.AddTileData(/* … */);
        Mysekai.LayoutEditorStateBase.RegisterLayoutCheckCallback(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        Mysekai.FixtureController.ShowPutEffect(/* … */);
        if (x8 == 0) goto B19;
        if (x9 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        if (x20 == 0) goto B19;
        Mysekai.FixtureController.SetLocatedSiteType(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        SoundManager.PlaySEOneShot(/* … */);
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        Mysekai.WallEditState.HideActionSelector(/* … */);
        if (x8 == 0) goto B19;
        TailCall(Sekai.Mysekai.LayoutEditorStateBase.SetFocus);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public override UniTask OnClickFixtureSelectCell(FixtureSelectorEventData eventData, CancellationToken ct)
    {
        // Async MoveNext: 1736 bytes, 104 blocks, 45 conditional branches.
        // Async call: Sekai.Mysekai.FixtureSelectorEventData.get_FixtureId x1
        // Async call: Sekai.Mysekai.LayoutEditorStateBase.SetFocus x1
        // Async call: Sekai.Mysekai.LayoutEditorStateBase.UnSelectFixture x1
        // Async call: Sekai.Mysekai.WallEditState.HideActionSelector x1
        // Async call: Sekai.Mysekai.WallEditState.PutFixture x1
        // Async call: Sekai.Mysekai.WallEditState.Reset x1
        // Generated implementations: 2, 1748 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B54;
        if (w8 == 0) goto B6;
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B54;

    B6:
        UnresolvedCall();
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B54;

    B7:
        Mysekai.WallEditState.GetSelectTile(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B54;
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        _ = Mysekai.FixtureController.Center;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.GridPosition.op_Subtraction(/* … */);
        Mysekai.WallEditState.PlayDragMoveSE(/* … */);
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        _ = Mysekai.FixtureController.Center;
        Mysekai.GridPosition.op_Addition(/* … */);
        Mysekai.GridPosition.op_Subtraction(/* … */);
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B48;
        if (x9 == 0) goto B48;
        if (x8 == 0) goto B48;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B23;
        goto B50;

    B23:

    B50:
        // cmp w21, w9
        if (x8 == 0) goto B48;
        Mysekai.WallEditState.GetWallBound(/* … */);
        if (x8 == 0) goto B48;
        // cmp w8, #0x20
        if (ArmCondition.HI) goto B32;
        // cmp w8, #0x10
        if (ArmCondition.EQ) goto B29;
        // cmp w8, #0x20
        if (ArmCondition.NE) goto B37;

    B29:
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        // cmp w8, w27
        // cmp w8, w26
        goto B37;

    B32:
        // cmp w8, #0x40
        if (ArmCondition.EQ) goto B34;
        // cmp w8, #0x80
        if (ArmCondition.NE) goto B37;

    B34:
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        // cmp w8, w27
        // cmp w8, w26

    B37:
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        // cmp w21, #0
        Mysekai.FixtureController.SetGridPosition(/* … */);
        if (x20 == 0) goto B48;
        if (x8 == 0) goto B48;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        Mysekai.SiteLayoutUtility.CanPutWall(/* … */);
        if (x8 == 0) goto B48;
        if (x9 == 0) goto B48;
        Mysekai.LayoutEditorStateBase.SetFocus(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutEditEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        Mysekai.EventDispatcher.Publish(/* … */);

    B54:
        return;

    B48:
        UnresolvedCall();
    }

    protected override void OnDragEnd(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.WallEditState.UpdateActionSelector(/* … */);
        Mysekai.LayoutEditorStateBase.LockCamera(/* … */);
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B7;
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutEditEventData>(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = Mysekai.FixtureController.UId;
        if (x20 == 0) goto B15;
        Mysekai.LayoutEditEventData.SetUID(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B15:
        UnresolvedCall();
    }

    protected override void OnDragStart(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.SiteLayoutUtility.HideLongTouchGauge(/* … */);
        Mysekai.WallEditState.HideActionSelector(/* … */);
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        CallIndirect(x9);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 != 0) goto B10;
        if (x8 == 0) goto B21;
        // cmp x8, x21
        if (ArmCondition.EQ) goto B11;

    B10:
        return;

    B11:
        Mysekai.WallEditState.GetSelectTile(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        Mysekai.LayoutEditorStateBase.LockCamera(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = Mysekai.FixtureController.Center;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = Mysekai.FixtureController.Center;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        Mysekai.GridPosition.op_Subtraction(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<Mysekai.ChangeEditLayoutEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        Mysekai.EventDispatcher.Publish(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        Mysekai.EventDispatcher.Register(/* … */);
        Mysekai.LayoutEditorStateBase.SetFocus(/* … */);
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.RoomController.HideEntrance);

    B9:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.SiteLayoutUtility.HideLongTouchGauge(/* … */);
        Mysekai.WallEditState.Reset(/* … */);
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B17;
        Mysekai.LayoutEditorStateBase.SetFocus(/* … */);
        Mysekai.WallEditState.HideActionSelector(/* … */);
        Mysekai.WallEditState.HideActionSelector(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        Mysekai.EventDispatcher.Remove(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        Mysekai.MysekaiSiteView.ShowFixtureAll(/* … */);
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        Mysekai.RoomController.ShowDoor(/* … */);
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        TailCall(Sekai.Mysekai.RoomController.ShowEntrance);

    B17:
        UnresolvedCall();
    }

    protected override void OnLongTap(GestureEventData eventData, Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B9;
        if (w8 == 0) goto B5;

    B4:
        return;

    B5:
        if (x8 != 0) goto B4;
        Mysekai.LayoutEditorStateBase.SelectFixtureIfNeeded(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        Mysekai.SiteLayoutUtility.HideLongTouchGauge(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public override void OnPushLayoutCheckButton()
    {
        Mysekai.WallEditState.Reset(/* … */);
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B2;
        Mysekai.LayoutEditorStateBase.SetFocus(/* … */);
        TailCall(Sekai.Mysekai.WallEditState.HideActionSelector);

    B2:
        UnresolvedCall();
    }

    protected override void OnReceiveDuoTapEventData(GestureEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (w8 == 0) goto B5;
        return;

    B5:
        if (w8 == 0) goto B7;
        TailCall(Sekai.Mysekai.SiteLayoutUtility.HideLongTouchGauge);

    B7:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.SiteLayoutUtility.HideLongTouchGauge);

    B8:
        UnresolvedCall();
    }

    protected override void OnTap(GestureEventData eventData, Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        if (w8 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.Mysekai.SiteLayoutUtility.HideLongTouchGauge);

    B7:
        CallIndirect(x9);
        if (x8 != 0) goto B12;
        if (x0 == 0) goto B12;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.SiteLayoutUtility.ShowLongTouchGauge(/* … */);
        UnresolvedCall();

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

    private void PlayDragMoveSE(GridPosition touchedGrid, GestureEventData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.GridPosition.op_Subtraction(/* … */);
        // tst w0, #0xff00
        if (ArmCondition.NE) goto B14;
        goto B22;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.GridPosition.op_Subtraction(/* … */);
        // tst w0, #0xff00
        if (ArmCondition.NE) goto B14;

    B22:
        if (w9 == 0) goto B23;
        if (w8 == 0) goto B24;
        goto B14;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B24:
        if (w9 == 0) goto B26;
        // cmp w0, #0x10, lsl #12
        if (ArmCondition.HS) goto B14;

    B12:
        return;

    B26:
        UnresolvedCall();
        // cmp w0, #0x10, lsl #12
        if (ArmCondition.LO) goto B12;

    B14:
        if (x21 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // fcmp s8, s9
        if (ArmCondition.LE) goto B18;
        if (x0 == 0) goto B21;
        goto B20;

    B18:
        if (x0 == 0) goto B21;

    B20:
        SoundManager.PlaySEOneShot(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    private UniTask PutFixture(FixtureSelectorEventData eventData, CancellationToken ct)
    {
        // Async MoveNext: 2944 bytes, 189 blocks, 57 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Sekai.Mysekai.ActionSelectorVisibility.FromFixture x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x2
        // Async call: Sekai.Mysekai.FieldCamera.get_LockAt x1
        // Async call: Sekai.Mysekai.FieldPosition..ctor x1
        // Async call: Sekai.Mysekai.FieldPosition.ToGridPosition x1
        // Async call: Sekai.Mysekai.FieldUtility.ConvertPositionToWallPosition x1
        // Async call: Sekai.Mysekai.FieldUtility.ConvertWallPositionToPosition x1
        // Async call: Sekai.Mysekai.FixtureController.ForceSetRotate x1
        // Async call: Sekai.Mysekai.FixtureController.GetGridPosition x1
        // Async call: Sekai.Mysekai.FixtureController.PlayScaleAnimation x1
        // Async call: Sekai.Mysekai.FixtureController.SetGridPosition x1
        // Async call: Sekai.Mysekai.FixtureController.SetLocatedSiteType x1
        // Async call: Sekai.Mysekai.FixtureController.SetVisible x1
        // Async call: Sekai.Mysekai.FixtureController.ShowPutEffect x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureDirection x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x1
        // Async call: Sekai.Mysekai.FixtureController.get_LayoutData x3
        // Async call: Sekai.Mysekai.FixtureController.get_UId x2
        // Async call: Sekai.Mysekai.FixtureLayoutData.SetLayoutType x2
        // Async call: Sekai.Mysekai.FixtureManager.AddFixture x1
        // Async call: Sekai.Mysekai.FixtureSiteLayoutedManager.AddSiteLayoutedData x1
        // Async call: Sekai.Mysekai.GridPosition.op_Equality x1
        // Async call: Sekai.Mysekai.LayoutEditData..ctor x1
        // Async call: Sekai.Mysekai.LayoutEditData.SetCanReset x1
        // Async call: Sekai.Mysekai.LayoutEditData.SetPrePlacement x2
        // Async call: Sekai.Mysekai.LayoutEditEventData..ctor x1
        // Async call: Sekai.Mysekai.LayoutEditEventData.SetUID x1
        // Async call: Sekai.Mysekai.LayoutEditorStateBase.CantPutFixture x1
        // Async call: Sekai.Mysekai.LayoutEditorStateBase.RegisterLayoutCheckCallback x1
        // Async call: Sekai.Mysekai.LayoutEditorStateBase.SetFocus x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.AddTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetCurrentSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.Mysekai.SiteLayoutUtility.GetDirectionFromLayerType x1
        // Async call: Sekai.Mysekai.UpdateEditActionSelectorEventData..ctor x1
        // Async call: Sekai.Mysekai.WallEditState.CreateFixtureController x1
        // Async call: Sekai.Mysekai.WallEditState.GetPlaceableTile x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Transform.get_position x1
        // Generated implementations: 2, 2956 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override void RemoveFixture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        Mysekai.FixtureSiteLayoutedManager.RemoveSiteLayoutedData(/* … */);
        if (x8 == 0) goto B16;
        if (x9 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = Mysekai.FixtureController.UId;
        if (x20 == 0) goto B16;
        Mysekai.MysekaiSiteModel.RemoveTileData(/* … */);
        if (x8 == 0) goto B16;
        if (x9 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = Mysekai.FixtureController.UId;
        if (x20 == 0) goto B16;
        Mysekai.MysekaiSiteView.RemoveFixture(/* … */);
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        Mysekai.WallEditState.HideActionSelector(/* … */);
        TailCall(Sekai.Mysekai.LayoutEditorStateBase.RegisterLayoutCheckCallback);

    B16:
        UnresolvedCall();
    }

    public override void RemoveFixtureAll()
    {
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        Mysekai.WallEditState.RemoveFixtureList(/* … */);
        if (x8 == 0) goto B4;
        Mysekai.LayoutEditorStateBase.SetFocus(/* … */);
        Mysekai.WallEditState.HideActionSelector(/* … */);
        TailCall(Sekai.Mysekai.LayoutEditorStateBase.RegisterLayoutCheckCallback);

    B4:
        UnresolvedCall();
    }

    private void RemoveFixtureList(GridData targetWallData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        goto B9;

    B7:
        Mysekai.MysekaiSiteView.RemoveFixture(/* … */);
        Mysekai.GridData.RemoveTileData(/* … */);

    B8:
        // cmp x24, x8
        if (ArmCondition.GE) goto B16;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B8;
        Mysekai.FixtureController.CanCleanUp(/* … */);
        if (w0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        Mysekai.FixtureSiteLayoutedManager.RemoveSiteLayoutedData(/* … */);
        if (x8 == 0) goto B15;
        if (x0 != 0) goto B7;

    B15:
        UnresolvedCall();

    B16:
        return;
    }

    private void RemovePutData(LayoutEditData target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x20 == 0) goto B14;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x21 == 0) goto B14;
        if (x20 == 0) goto B14;
        _ = Mysekai.FixtureController.UId;
        if (x21 == 0) goto B14;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B14;
        _ = Mysekai.FixtureController.UId;
        if (x19 == 0) goto B14;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.RemoveTileData);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void Reset(LayoutEditData target)
    {
        if (x1 == 0) goto B8;
        if (x8 == 0) goto B11;
        // cmp w9, #1
        if (ArmCondition.NE) goto B9;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = Mysekai.FixtureController.UId;
        if (x19 == 0) goto B11;
        Mysekai.MysekaiSiteView.RemoveFixture(/* … */);
        if (x8 == 0) goto B11;
        TailCall(Sekai.Mysekai.LayoutEditorStateBase.SetFocus);

    B8:
        return;

    B9:
        if (x0 == 0) goto B11;
        Mysekai.FixtureController.SetGridPosition(/* … */);
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    private void ResetSelectFixture()
    {
        Mysekai.WallEditState.Reset(/* … */);
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B2;
        Mysekai.LayoutEditorStateBase.SetFocus(/* … */);
        TailCall(Sekai.Mysekai.WallEditState.HideActionSelector);

    B2:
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp x8, x19
        if (ArmCondition.EQ) goto B15;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        SoundManager.PlaySEOneShot(/* … */);
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        if (x19 == 0) goto B16;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        _ = Mysekai.FixtureController.FixtureDirection;
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutEditData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutEditEventData>(/* … */);
        _ = Mysekai.FixtureController.UId;
        if (x22 == 0) goto B16;
        Mysekai.LayoutEditEventData.SetUID(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x8 == 0) goto B16;
        Mysekai.LayoutEditorStateBase.SetFocus(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        Mysekai.FixtureController.PlayScaleAnimation(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        Mysekai.FixtureController.PlayPutSound(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        Mysekai.ActionSelectorVisibility.FromFixture(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void SetActiveAllFixture(MysekaiLayoutType layoutType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.SiteLayoutUtility.GetReverseWallLayerType(/* … */);
        if (x8 != 0) goto B6;
        goto B43;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.SiteLayoutUtility.GetReverseWallLayerType(/* … */);
        if (x8 == 0) goto B43;

    B6:
        if (x0 == 0) goto B43;
        Mysekai.MysekaiSiteModel.GetPlacedFixtureUniqueIdList(/* … */);
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        Mysekai.MysekaiSiteModel.GetPlacedFixtureUniqueIdList(/* … */);
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x22 == 0) goto B37;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if ((w9 & (1UL << 0)) != 0) goto B84;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B84:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B54;
        _ = Mysekai.FixtureController.UId;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        _ = Mysekai.FixtureController.ViewObject;
        _ = Mysekai.FixtureController.UId;
        if (x21 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (x26 == 0) goto B42;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B14;

    B25:
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B46;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        _ = Mysekai.FixtureController.BoundingBox;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        Mysekai.SiteLayoutUtility.IsNearWall(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        goto B34;

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        Mysekai.SiteLayoutUtility.IsNearWall(/* … */);

    B34:
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B45;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B14;

    B36:
        goto B39;

    B37:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B48;

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B44;
        return;

    B41:
        UnresolvedCall();
        goto B56;

    B42:
        UnresolvedCall();
        goto B56;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        goto B56;

    B46:
        UnresolvedCall();
        goto B56;

    B47:
        UnresolvedCall();
        goto B56;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        if ((w9 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B55;

    B54:
        UnresolvedCall();
        goto B56;

    B55:
        _ = Mysekai.FixtureController.UId;
        UnresolvedCall();

    B56:
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;

    B85:
        // cmp w1, #1
        if (ArmCondition.NE) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        goto B39;

    B87:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void SetupEditAction()
    {
        return;
    }

    private void UpdateActionSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B12;
        Mysekai.FixtureController.CanCleanUp(/* … */);
        if (x2 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        Mysekai.SiteLayoutUtility.CanPutWall(/* … */);
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CallConstructor<Mysekai.ActionSelectorVisibility>(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        Mysekai.EventDispatcher.Publish(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

}
