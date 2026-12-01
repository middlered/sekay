// Sekai.Mysekai.FloorEditState
namespace Sekai.Mysekai;

class FloorEditState
{
    public FloorEditState(SiteLayoutEditor controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailJumpIndirect(x2);
    }

    private GridPosition AdjustSelectTileHeight(GridPosition targetGrid, FixtureController fixtureController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B27;
        if (w8 == 0) goto B37;
        // cmp w24, #1
        if (ArmCondition.LT) goto B21;

    B29:

    B30:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = Mysekai.TileData.IsNull;
        if (w0 != 0) goto B23;
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        Mysekai.SiteLayoutUtility.IsExistsObj(/* … */);
        if (w0 == 0) goto B26;
        // cmp w24, w27, sxtb
        if (ArmCondition.GT) goto B30;
        goto B38;

    B37:
        UnresolvedCall();
        // cmp w24, #1
        if (ArmCondition.GE) goto B29;

    B21:

    B38:
        goto B26;

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:

    B26:
        return Result();

    B27:
        UnresolvedCall();
    }

    private void ApplyPlacementIfNeeded(LayoutEditData editTarget, bool canPutInFloor)
    {
        if (x1 == 0) goto B5;
        if (w2 == 0) goto B5;
        Mysekai.LayoutEditorStateBase.IsTutorialGuid(/* … */);
        if (w0 == 0) goto B6;
        Mysekai.LayoutEditorStateBase.CanFinishTutorialGuide(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        Mysekai.LayoutEditorStateBase.IsTutorialNotAnimationNavigation(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return;

    B6:
        Mysekai.FloorEditState.UpdateTileData(/* … */);
        TailCall(Sekai.Mysekai.LayoutEditorStateBase.RegisterLayoutCheckCallback);
    }

    private GridPosition CalcSelectTile(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(Sekai.Mysekai.MysekaiUtility.PositionToGridPosition);

    B9:
        UnresolvedCall();
    }

    private ActionSelectorVisibility CalculateActionSelectorVisibility(FixtureController fixture, bool isEnableDecide, bool isEnableCancel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B11;
        Mysekai.FixtureController.CanCleanUp(/* … */);
        Mysekai.FixtureController.CanRotation(/* … */);
        if ((w22 & (1UL << 0)) != 0) goto B6;
        if ((w23 & (1UL << 0)) != 0) goto B6;
        goto B10;

    B6:
        if (x8 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.SiteLayoutUtility.HasStackedFixtureCrossingMultipleBaseFixtures(/* … */);

    B10:
        CallConstructor<Mysekai.ActionSelectorVisibility>(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    private bool CanMoveFixture(Ray ray)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        CallIndirect(x9);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        if (x8 == 0) goto B9;
        // cmp x9, x10
        if (ArmCondition.EQ) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private void ChangeFloorAppearance(int fixtureId, int textureId)
    {
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        Mysekai.MysekaiSiteModel.SetSurfaceAppearanceFloorId(/* … */);
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        Mysekai.RoomController.ChangeFloorAppearance(/* … */);
        TailCall(Sekai.Mysekai.LayoutEditorStateBase.RegisterLayoutCheckCallback);

    B6:
        UnresolvedCall();
    }

    private GridPosition ClampPosition(GridPosition target, FixtureController fixture, FixtureLayoutData layoutData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B10;
        _ = Mysekai.FixtureController.Center;
        if (x21 == 0) goto B10;
        if (w9 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.GridPosition.op_Subtraction(/* … */);
        Mysekai.GridPosition.op_Subtraction(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B10;
        // cmp w12, w10
        // cmp w12, w8
        // cmp w8, w10
        // cmp w8, w9
        CallConstructor<Mysekai.GridPosition>(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    private UniTask<FixtureController> CreateFixtureController(FixtureSelectorEventData eventData, CancellationToken token)
    {
        // Async MoveNext: 3864 bytes, 262 blocks, 79 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterCustomFixtures x1
        // Async call: Sekai.MasterDataManager.GetMasterFixture x1
        // Async call: Sekai.Mysekai.FixtureSelectorEventData.IsCanvas x1
        // Async call: Sekai.Mysekai.FixtureSelectorEventData.get_FixtureId x8
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCanvasFixture x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCustomizedBondsHonorFixture x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCustomizedFixture x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCustomizedHonorFixture x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCustomizedMusicRecordFixture x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateCustomizedPhotoFixture x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateFixture x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 4016 bytes total.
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

    private GridPosition GetCurrentLockAtGrid(Vector3 lookAtPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B30;
        if (x0 == 0) goto B30;
        Mysekai.TileDataDictionary.GetTilesOnGroundAsList(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B30;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B30;
        if (x9 == 0) goto B39;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B10;

    B39:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B15;
        goto B30;

    B40:
        CallIndirect(x9);
        if (x0 == 0) goto B30;

    B15:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Transform.position;
        CallConstructor<Mysekai.FieldPosition>(/* … */);
        Mysekai.FieldPosition.ToGridPosition(/* … */);
        if (x19 == 0) goto B30;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B18:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        Mysekai.GridPosition.op_Subtraction(/* … */);
        _ = Mysekai.GridPosition.Magnitude;
        // fcmp s8, s0
        if (ArmCondition.LE) goto B18;
        goto B18;

    B28:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B29:
        return Result();

    B30:
        UnresolvedCall();
        goto B42;
        goto B42;
        goto B42;
        goto B42;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B29;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private GridPosition GetPlaceableTile(GridPosition gridPosition, FixtureController fixtureController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B43;
        _ = Mysekai.FixtureController.FixtureId;
        if (x23 == 0) goto B43;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B46;
        // cmn w8, #2
        if (x21 != 0) goto B10;
        goto B43;

    B46:
        if (x21 == 0) goto B43;

    B10:
        if (x0 == 0) goto B43;
        Mysekai.TileDataDictionary.ContainsKey(/* … */);
        if (w0 == 0) goto B52;
        Mysekai.FixtureController.SetGridPosition(/* … */);
        if (x2 == 0) goto B43;
        if (w9 == 0) goto B51;
        Mysekai.SiteLayoutUtility.CanPutFloor(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        goto B42;

    B51:
        UnresolvedCall();
        Mysekai.SiteLayoutUtility.CanPutFloor(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B42;

    B52:
        // cmp w8, w9
        // cmp w9, #0x1e
        // cmp w9, #1
        if ((w20 & (1UL << 0)) == 0) goto B25;
        if (ArmCondition.LT) goto B37;
        // cmp w8, #1

    B20:
        Mysekai.FloorEditState.SearchSpiralOnPlane(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        Mysekai.GridPosition.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B41;
        if (ArmCondition.NE) goto B20;
        goto B37;

    B25:
        if (ArmCondition.LT) goto B37;
        // cmp w8, #1
        goto B57;

    B56:
        // cmp w23, w9
        if (ArmCondition.EQ) goto B37;

    B57:
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        // cmp w9, w10
        // cmp w8, w20
        if (ArmCondition.GT) goto B56;

    B59:
        Mysekai.FloorEditState.SearchSpiralOnPlane(/* … */);
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        Mysekai.GridPosition.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B41;
        // cmp w28, w20
        if (ArmCondition.LT) goto B59;
        goto B56;

    B37:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        goto B42;

    B41:

    B42:
        return Result();

    B43:
        UnresolvedCall();
    }

    private GridPosition GetSelectTile(Ray ray)
    {
        // Generated implementations: 2, 504 bytes total.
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Physics.RaycastAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B24;
        if (x22 == 0) goto B25;

    B6:
        if (x21 == 0) goto B28;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        if (w8 == 0) goto B59;
        if (x1 == 0) goto B30;

    B57:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        if (w8 == 0) goto B33;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B58:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Transform.position;
        Mysekai.FieldPosition.FromRaycastHit(/* … */);
        Mysekai.FieldPosition.ToGridPosition(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B38;

    B24:
        UnresolvedCall();
        if (x22 != 0) goto B6;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 != 0) goto B7;

    B28:
        UnresolvedCall();

    B59:
        UnresolvedCall();
        if (x1 != 0) goto B57;

    B30:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        if (w8 != 0) goto B10;

    B33:
        Mysekai.FloorEditState.CalcSelectTile(/* … */);
        goto B38;

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:

    B38:
        return Result();

    B39:
        UnresolvedCall();
        goto B42;

    B40:
        UnresolvedCall();
        goto B42;

    B41:
        UnresolvedCall();

    B42:
        goto B52;
        goto B52;
        goto B52;
        goto B52;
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
        if (x19 == 0) goto B35;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private GridPosition GetSelectTileOnFixture(FixtureController fixtureController, Ray ray)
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
        if (w8 == 0) goto B35;
        if (x22 == 0) goto B36;

    B6:
        if (x21 == 0) goto B39;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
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
        _ = UnityEngine.RaycastHit.collider;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x21 == 0) goto B45;
        if (x20 == 0) goto B44;
        _ = Mysekai.FixtureController.UId;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        Mysekai.MysekaiUniqueID.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B48;
        _ = UnityEngine.Transform.position;
        Mysekai.FieldPosition.FromRaycastHit(/* … */);
        Mysekai.FieldPosition.ToGridPosition(/* … */);
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B77;

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:

    B77:
        return Result();

    B35:
        UnresolvedCall();
        if (x22 != 0) goto B6;

    B36:
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 != 0) goto B7;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        goto B49;

    B41:
        UnresolvedCall();
        goto B49;

    B42:
        UnresolvedCall();
        goto B49;

    B43:
        UnresolvedCall();
        goto B49;

    B44:
        UnresolvedCall();
        goto B49;

    B45:
        UnresolvedCall();
        goto B49;

    B46:
        UnresolvedCall();
        goto B49;

    B47:
        UnresolvedCall();
        goto B49;

    B48:
        UnresolvedCall();

    B49:
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;

    B78:
        // cmp w1, #1
        if (ArmCondition.NE) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B31;
        UnresolvedCall();

    B81:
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
        if (w8 == 0) goto B50;
        if (x21 == 0) goto B51;

    B6:
        if (x20 == 0) goto B54;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if ((w9 & (1UL << 0)) != 0) goto B94;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B94:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.RaycastHit.collider;
        if (x0 == 0) goto B57;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B58;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B55;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B56;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x21 == 0) goto B59;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B60;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B97;
        UnresolvedCall();

    B97:
        if ((w8 & (1UL << 0)) == 0) goto B37;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        Mysekai.MysekaiFixtureUtility.IsGateFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B37:
        if (x8 == 0) goto B39;
        // cmp x8, x21
        if (ArmCondition.NE) goto B8;

    B39:
        Mysekai.FixtureController.GetSettableLayoutType(/* … */);
        if (w0 == 0) goto B8;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        Mysekai.MysekaiFixtureUtility.IsFence(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        Mysekai.MysekaiFixtureUtility.IsRoad(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        goto B48;

    B47:

    B48:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B49:
        return Result();

    B50:
        UnresolvedCall();
        if (x21 != 0) goto B6;

    B51:
        if (w9 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B7;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        goto B61;

    B56:
        UnresolvedCall();
        goto B61;

    B57:
        UnresolvedCall();
        goto B61;

    B58:
        UnresolvedCall();
        goto B61;

    B59:
        UnresolvedCall();
        goto B61;

    B60:
        UnresolvedCall();

    B61:
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;

    B98:
        // cmp w1, #1
        if (ArmCondition.NE) goto B101;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B100;
        goto B49;

    B100:
        UnresolvedCall();

    B101:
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
        Mysekai.FloorEditState.Reset(/* … */);
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        UnresolvedCall();
        Mysekai.FloorEditState.HideActionSelector(/* … */);
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.HUD.MysekaiGridController.SetFocus);

    B3:
        UnresolvedCall();
    }

    private bool IsEnableDecideButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x9 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        Mysekai.TutorialGuideController.CanFinishTutorialGuide(/* … */);
        if (w0 == 0) goto B13;
        if (x2 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (w9 == 0) goto B18;
        TailCall(Sekai.Mysekai.SiteLayoutUtility.CanPutFloor);

    B13:
        return Result();

    B18:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.SiteLayoutUtility.CanPutFloor);

    B11:
        UnresolvedCall();
    }

    private bool IsRemoveTarget(MysekaiUniqueID uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B10;
        _ = Mysekai.FixtureController.FixtureId;
        if (w9 == 0) goto B16;
        Mysekai.MysekaiFixtureUtility.IsFence(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        goto B10;

    B16:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsFence(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B17:
        _ = Mysekai.FixtureController.FixtureId;
        if (w9 == 0) goto B19;
        Mysekai.MysekaiFixtureUtility.IsRoad(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B10:
        return Result();

    B19:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsRoad(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B12:
        TailCall(Sekai.Mysekai.FixtureController.CanCleanUp);

    B13:
        UnresolvedCall();
    }

    public override void OnClickCancelButton()
    {
        Mysekai.FloorEditState.Reset(/* … */);
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        UnresolvedCall();
        Mysekai.FloorEditState.HideActionSelector(/* … */);
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.TutorialGuideController.RemoveGuideFixture);

    B3:
        UnresolvedCall();
    }

    private void OnClickCancelButtonCaseTutorial()
    {
        if ((w8 & (1UL << 0)) == 0) goto B38;
        if ((w8 & (1UL << 0)) == 0) goto B39;

    B37:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        goto B34;

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B39:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B34;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B35;
        _ = Mysekai.ScreenLayerSiteEditMode.SaveButton;
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B20;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B14:
        _ = Mysekai.ScreenLayerSiteEditMode.SaveButton;
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;
        goto B20;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B18:
        if (x20 == 0) goto B35;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B20:
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        Mysekai.TutorialGuideController.SaveNavigatedData(/* … */);
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        Mysekai.TutorialGuideController.RemoveGuideFixture(/* … */);
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        Mysekai.TutorialGuideController.IsSaveButtonFocus(/* … */);
        if (w0 == 0) goto B34;
        if (w8 == 0) goto B33;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B34;

    B29:
        if (x8 == 0) goto B35;
        if (x20 == 0) goto B35;
        _ = UnityEngine.Component.gameObject;
        if (x19 == 0) goto B35;
        TailCall(Sekai.Mysekai.TutorialGuideController.ShowUITapNavigate);

    B33:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;

    B34:
        return;

    B35:
        UnresolvedCall();
    }

    public override void OnClickDecideButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B19;
        Mysekai.FloorEditState.RemovePutData(/* … */);
        Mysekai.FloorEditState.UpdateTileData(/* … */);
        Mysekai.LayoutEditorStateBase.RegisterLayoutCheckCallback(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        Mysekai.FixtureController.ShowPutEffect(/* … */);
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        if (x20 == 0) goto B15;
        Mysekai.FixtureController.SetLocatedSiteType(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SoundManager.PlaySEOneShot(/* … */);
        Mysekai.FloorEditState.SetStackDataIfNeeded(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = Mysekai.FixtureController.UId;
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutEditEventData>(/* … */);
        if (x22 == 0) goto B15;
        Mysekai.EventDispatcher.Publish(/* … */);
        Mysekai.FloorEditState.HideActionSelector(/* … */);
        TailCall(Sekai.Mysekai.FloorEditState.OnClickCancelButtonCaseTutorial);

    B19:
        return;

    B15:
        UnresolvedCall();
    }

    public override UniTask OnClickFixtureSelectCell(FixtureSelectorEventData eventData, CancellationToken ct)
    {
        // Async MoveNext: 1684 bytes, 113 blocks, 47 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterSystemFixture x1
        // Async call: Sekai.Mysekai.FixtureSelectorEventData.get_FixtureId x1
        // Async call: Sekai.Mysekai.FloorEditState.ChangeFloorAppearance x1
        // Async call: Sekai.Mysekai.FloorEditState.HideActionSelector x1
        // Async call: Sekai.Mysekai.FloorEditState.OnReceiveHouseSelectorEvent x1
        // Async call: Sekai.Mysekai.FloorEditState.PutFixture x1
        // Async call: Sekai.Mysekai.FloorEditState.Reset x1
        // Async call: Sekai.Mysekai.LayoutEditorStateBase.UnSelectFixture x1
        // Generated implementations: 2, 1696 bytes total.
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
        if (x8 == 0) goto B10;
        if (w8 == 0) goto B6;
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B10;

    B6:
        UnresolvedCall();
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B7:
        Mysekai.FloorEditState.GetSelectTile(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B10:
        return;

    B11:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        Mysekai.FloorEditState.UpdateEditTargetPosition(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        Mysekai.GridPosition.op_Subtraction(/* … */);
        Mysekai.FloorEditState.PlayDragSE(/* … */);
        Mysekai.FloorEditState.UpdateEditTargetStackFixture(/* … */);
        if (x2 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        Mysekai.SiteLayoutUtility.CanPutFloor(/* … */);
        if (x1 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        Mysekai.HUD.MysekaiGridController.SetFocus(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutEditEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B26:
        UnresolvedCall();
    }

    protected override void OnDragEnd(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.FloorEditState.UpdateActionSelector(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        TailCall(Sekai.Mysekai.FloorEditState.OnDragEndCaseTutorial);

    B8:
        return;

    B17:
        TailCall(Sekai.Mysekai.FloorEditState.OnDragEndCaseNormal);

    B11:
        UnresolvedCall();
    }

    private void OnDragEndCaseNormal()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;

    B6:
        if (x8 == 0) goto B10;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnDragEndCaseTutorial()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B25;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B25;

    B6:
        if (x20 == 0) goto B25;
        Mysekai.TutorialGuideController.IsTutorialNavigation(/* … */);
        if (w0 == 0) goto B9;
        Mysekai.TutorialGuideController.IsNotAnimation(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        if (x8 == 0) goto B25;

    B14:
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        Mysekai.TutorialGuideController.IsTutorialGuid(/* … */);
        if (w0 == 0) goto B18;
        TailCall(Sekai.Mysekai.FloorEditState.ShowTapNavigationDecideButton);

    B18:
        return;

    B19:
        if (x8 == 0) goto B25;
        Mysekai.TutorialGuideController.CanFinishTutorialGuide(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        Mysekai.FloorEditState.Reset(/* … */);
        if (x1 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        Mysekai.HUD.MysekaiGridController.SetFocus(/* … */);
        Mysekai.FloorEditState.UpdateActionSelector(/* … */);
        goto B14;

    B25:
        UnresolvedCall();
    }

    protected override void OnDragStart(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.SiteLayoutUtility.HideLongTouchGauge(/* … */);
        Mysekai.FloorEditState.HideActionSelector(/* … */);
        if (x8 == 0) goto B23;
        Mysekai.FloorEditState.CanMoveFixture(/* … */);
        if (w0 == 0) goto B23;
        Mysekai.FloorEditState.GetSelectTile(/* … */);
        if (w8 == 0) goto B9;
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B23;

    B9:
        UnresolvedCall();
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        Mysekai.FixtureController.SetLongPressHighlight(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        _ = Mysekai.FixtureController.Center;
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutEditEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        Mysekai.TutorialGuideController.IsTutorialGuide(/* … */);
        if (w0 == 0) goto B23;
        TailCall(Sekai.Mysekai.MysekaiTutorialUtility.HideFingerNavigation);

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.ChangeEditLayoutEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x1 == 0) goto B9;
        if (x0 == 0) goto B9;
        Mysekai.HUD.MysekaiGridController.SetFocus(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        Mysekai.TreeFixtureDitherManager.SetCanUpdate(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        Mysekai.MysekaiSiteView.ResetAllFixturesDither(/* … */);
        Mysekai.MysekaiTutorialUtility.SetupTutorialEditActionSelector(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B9:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.SiteLayoutUtility.HideLongTouchGauge(/* … */);
        Mysekai.FloorEditState.Reset(/* … */);
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        UnresolvedCall();
        Mysekai.FloorEditState.HideActionSelector(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        Mysekai.TutorialGuideController.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        Mysekai.TreeFixtureDitherManager.SetCanUpdate(/* … */);
        TailCall(Sekai.Mysekai.MysekaiTutorialUtility.ResetTutorialEditActionSelector);

    B8:
        UnresolvedCall();
    }

    protected override void OnLongTap(GestureEventData eventData, Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B9;
        if (w8 != 0) goto B5;
        if (x8 == 0) goto B6;

    B5:
        return;

    B6:
        Mysekai.LayoutEditorStateBase.SelectFixtureIfNeeded(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(Sekai.Mysekai.SiteLayoutUtility.HideLongTouchGauge);

    B9:
        UnresolvedCall();
    }

    public override void OnPushLayoutCheckButton()
    {
        Mysekai.FloorEditState.Reset(/* … */);
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.FloorEditState.HideActionSelector);
    }

    private void OnPushRotationButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B32:
        if (x9 == 0) goto B24;
        if (x8 == 0) goto B25;
        if (w8 == 0) goto B37;
        Mysekai.SiteLayoutUtility.HasStackedFixtureCrossingMultipleBaseFixtures(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        goto B24;

    B37:
        UnresolvedCall();
        Mysekai.SiteLayoutUtility.HasStackedFixtureCrossingMultipleBaseFixtures(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B2:
        if (x8 == 0) goto B25;
        if (x20 == 0) goto B25;
        Mysekai.FixtureController.RotationSquareToRight(/* … */);
        _ = Mysekai.FixtureController.LocatedSiteType;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B25;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        Mysekai.MysekaiFixtureUtility.AdjustStackPosition(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.GridPosition.op_Inequality(/* … */);
        if (w0 == 0) goto B13;
        Mysekai.FloorEditState.UpdateEditRotateTargetPosition(/* … */);

    B13:
        if (x8 == 0) goto B25;
        Mysekai.FloorEditState.RotationToRightStackedFixture(/* … */);
        if (x2 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        Mysekai.SiteLayoutUtility.CanPutFloor(/* … */);
        if (x1 == 0) goto B25;
        if (x0 == 0) goto B25;
        Mysekai.HUD.MysekaiGridController.SetFocus(/* … */);
        Mysekai.LayoutEditorStateBase.RegisterLayoutCheckCallback(/* … */);
        Mysekai.FloorEditState.UpdateActionSelector(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        Mysekai.TutorialGuideController.IsTutorialGuid(/* … */);
        if (w0 == 0) goto B24;
        TailCall(Sekai.Mysekai.FloorEditState.ShowTapNavigationDecideButton);

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    protected override void OnReceiveDuoDragEventData(GestureEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x19 == 0) goto B8;
        // cmp w8, #2
        if (ArmCondition.NE) goto B5;
        TailCall(Sekai.Mysekai.FloorEditState.UpdateActionSelector);

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.SiteLayoutUtility.HideLongTouchGauge(/* … */);
        TailCall(Sekai.Mysekai.FloorEditState.HideActionSelector);

    B8:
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

    private UniTask OnReceiveHouseSelectorEvent(FixtureSelectorEventData eventData, CancellationToken token)
    {
        // Async MoveNext: 3536 bytes, 203 blocks, 82 conditional branches.
        // Async call: CP.LogUtility.LogException x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x1
        // Async call: Sekai.Mysekai.FixtureController.get_CurrentGridSize x1
        // Async call: Sekai.Mysekai.FixtureController.get_GlobalPosition x1
        // Async call: Sekai.Mysekai.FixtureManager.GetHomeFixture x1
        // Async call: Sekai.Mysekai.FloorEditState.PutFixture x1
        // Async call: Sekai.Mysekai.FloorEditState.SwitchHouse x1
        // Async call: Sekai.Mysekai.FocusOnLayoutEditEventData..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture x1
        // Async call: System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw x1
        // Generated implementations: 4, 3572 bytes total.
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

    protected override void OnReceivePinchInOutEventData(GestureEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x19 == 0) goto B8;
        // cmp w8, #2
        if (ArmCondition.NE) goto B5;
        TailCall(Sekai.Mysekai.FloorEditState.UpdateActionSelector);

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.SiteLayoutUtility.HideLongTouchGauge(/* … */);
        TailCall(Sekai.Mysekai.FloorEditState.HideActionSelector);

    B8:
        UnresolvedCall();
    }

    protected override void OnTap(GestureEventData eventData, Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        if (w8 == 0) goto B8;
        // cmp w8, #2
        if (ArmCondition.NE) goto B9;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.SiteLayoutUtility.HideLongTouchGauge(/* … */);
        return;

    B8:
        if (x8 == 0) goto B10;

    B9:
        return;

    B10:
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.SiteLayoutUtility.ShowLongTouchGauge(/* … */);

    B14:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B5;
        goto B9;

    B16:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

    private void PlayDragSE(GridPosition targetGrid, GestureEventData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.GridPosition.op_Subtraction(/* … */);
        // tst w0, #0xff00
        if (ArmCondition.NE) goto B10;
        goto B18;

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
        if (ArmCondition.NE) goto B10;

    B18:
        if (w9 == 0) goto B19;
        if (w8 != 0) goto B10;

    B8:
        return;

    B19:
        UnresolvedCall();
        if (w8 == 0) goto B8;

    B10:
        if (x21 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // fcmp s8, s9
        if (ArmCondition.LE) goto B14;
        if (x0 == 0) goto B17;
        goto B16;

    B14:
        if (x0 == 0) goto B17;

    B16:
        SoundManager.PlaySEOneShot(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    private UniTask PutFixture(FixtureSelectorEventData eventData, CancellationToken token)
    {
        // Async MoveNext: 4356 bytes, 324 blocks, 108 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x7
        // Async call: Sekai.Mysekai.ActionSelectorVisibility.FromFixture x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x3
        // Async call: Sekai.Mysekai.FieldCamera.get_LockAt x1
        // Async call: Sekai.Mysekai.FixtureController.ForceSetRotate x1
        // Async call: Sekai.Mysekai.FixtureController.PlayScaleAnimation x1
        // Async call: Sekai.Mysekai.FixtureController.SetGridPosition x1
        // Async call: Sekai.Mysekai.FixtureController.SetLocatedSiteType x1
        // Async call: Sekai.Mysekai.FixtureController.SetVisible x1
        // Async call: Sekai.Mysekai.FixtureController.ShowPutEffect x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureDirection x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x4
        // Async call: Sekai.Mysekai.FixtureController.get_LayoutData x3
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.FixtureLayoutData.GetCurrentGridSize x1
        // Async call: Sekai.Mysekai.FixtureLayoutData.GetFieldPosition x1
        // Async call: Sekai.Mysekai.FixtureLayoutData.SetLayoutType x1
        // Async call: Sekai.Mysekai.FixtureManager.AddFixture x1
        // Async call: Sekai.Mysekai.FixtureSiteLayoutedManager.AddSiteLayoutedData x1
        // Async call: Sekai.Mysekai.FloorEditState.CreateFixtureController x1
        // Async call: Sekai.Mysekai.FloorEditState.GetCurrentLockAtGrid x1
        // Async call: Sekai.Mysekai.FloorEditState.GetPlaceableTile x1
        // Async call: Sekai.Mysekai.FloorEditState.UpdateTileData x1
        // Async call: Sekai.Mysekai.FocusOnLayoutEditEventData..ctor x1
        // Async call: Sekai.Mysekai.GridPosition.op_Equality x1
        // Async call: Sekai.Mysekai.HUD.MysekaiGridController.SetFocus x1
        // Async call: Sekai.Mysekai.LayoutEditData..ctor x1
        // Async call: Sekai.Mysekai.LayoutEditEventData..ctor x1
        // Async call: Sekai.Mysekai.LayoutEditEventData.SetUID x1
        // Async call: Sekai.Mysekai.LayoutEditorStateBase.CanFinishTutorialGuide x1
        // Async call: Sekai.Mysekai.LayoutEditorStateBase.CantPutFixture x1
        // Async call: Sekai.Mysekai.LayoutEditorStateBase.IsTutorialGuid x1
        // Async call: Sekai.Mysekai.LayoutEditorStateBase.IsTutorialNotAnimationNavigation x1
        // Async call: Sekai.Mysekai.LayoutEditorStateBase.RegisterLayoutCheckCallback x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.GetPutLayoutType x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.IsBlock x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.RotationToDirection x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.SiteLayoutUtility.CanPutFloor x1
        // Async call: Sekai.Mysekai.TutorialGuideController.CanFinishTutorialGuide x1
        // Async call: Sekai.Mysekai.TutorialGuideController.GetPutPosition x1
        // Async call: Sekai.Mysekai.TutorialGuideController.IsTutorialNavigation x1
        // Async call: Sekai.Mysekai.TutorialGuideController.PublishNavigation x1
        // Async call: Sekai.Mysekai.TutorialGuideController.SetupGuild x1
        // Async call: Sekai.Mysekai.UpdateEditActionSelectorEventData..ctor x1
        // Async call: UnityEngine.Component.get_transform x3
        // Async call: UnityEngine.Transform.get_position x3
        // Generated implementations: 2, 4368 bytes total.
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
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x9 == 0) goto B13;
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B14;
        Mysekai.SiteLayoutUtility.HasStackedFixtureCrossingMultipleBaseFixtures(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;

    B13:
        return;

    B14:
        UnresolvedCall();
        Mysekai.SiteLayoutUtility.HasStackedFixtureCrossingMultipleBaseFixtures(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B15:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        Mysekai.TutorialGuideController.RemoveGuideFixture(/* … */);
        if (x8 == 0) goto B6;
        Mysekai.FloorEditState.RemoveFixture(/* … */);
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        Mysekai.FloorEditState.HideActionSelector(/* … */);
        TailCall(Sekai.Mysekai.LayoutEditorStateBase.RegisterLayoutCheckCallback);

    B6:
        UnresolvedCall();
    }

    public void RemoveFixture(FixtureController fixture)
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
        if (x19 == 0) goto B23;
        Mysekai.FixtureController.GetStackFixtureUidList(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x21 == 0) goto B23;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B32:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x1 == 0) goto B6;
        Mysekai.FloorEditState.RemoveFixture(/* … */);
        goto B6;

    B15:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        Mysekai.FixtureController.ClearStackFixtureUidList(/* … */);
        Mysekai.FixtureController.ClearUnderFixtureUid(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        Mysekai.FixtureSiteLayoutedManager.RemoveSiteLayoutedData(/* … */);
        if (x8 == 0) goto B23;
        _ = Mysekai.FixtureController.UId;
        if (x21 == 0) goto B23;
        Mysekai.MysekaiSiteModel.RemoveTileData(/* … */);
        if (x8 == 0) goto B23;
        _ = Mysekai.FixtureController.UId;
        if (x20 == 0) goto B23;
        Mysekai.MysekaiSiteView.RemoveFixture(/* … */);
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B16;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void RemoveFixtureAll()
    {
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        Mysekai.FloorEditState.RemoveFixtureList(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        Mysekai.FloorEditState.RemoveFixtureList(/* … */);
        if (x1 == 0) goto B7;
        if (x0 == 0) goto B7;
        Mysekai.HUD.MysekaiGridController.SetFocus(/* … */);
        Mysekai.FloorEditState.HideActionSelector(/* … */);
        TailCall(Sekai.Mysekai.LayoutEditorStateBase.RegisterLayoutCheckCallback);

    B7:
        UnresolvedCall();
    }

    private void RemoveFixtureList(GridData gridData)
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
        if (x0 == 0) goto B38;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x19 == 0) goto B38;
        if (x0 == 0) goto B38;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B63:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.FloorEditState.IsRemoveTarget(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B36;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B6;

    B15:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        if (x0 == 0) goto B38;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B18:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B64:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B18;
        _ = Mysekai.FixtureController.BoundingBox;
        Mysekai.GridData.RemoveTileData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        Mysekai.FixtureSiteLayoutedManager.RemoveSiteLayoutedData(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B35;
        Mysekai.MysekaiSiteView.RemoveFixture(/* … */);
        goto B18;

    B30:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        return;

    B32:
        UnresolvedCall();
        goto B37;

    B33:
        UnresolvedCall();
        goto B37;

    B34:
        UnresolvedCall();
        goto B37;

    B35:
        UnresolvedCall();
        goto B37;

    B36:
        UnresolvedCall();

    B37:

    B38:
        UnresolvedCall();
        goto B58;
        goto B58;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B58;
        goto B54;
        goto B58;

    B54:
        // cmp w1, #1
        if (ArmCondition.NE) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B31;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        goto B62;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B16;
        UnresolvedCall();

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RemovePutData(LayoutEditData target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x20 == 0) goto B23;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x22 == 0) goto B23;
        if (x21 == 0) goto B23;
        _ = Mysekai.FixtureController.UId;
        if (x22 == 0) goto B23;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B22;
        if (x8 == 0) goto B23;
        _ = Mysekai.FixtureController.UId;
        if (x22 == 0) goto B23;
        Mysekai.MysekaiSiteModel.RemoveTileData(/* … */);
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.FloorEditState.RemovePutData(/* … */);
        goto B14;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B22;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Reset(LayoutEditData target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        Mysekai.FixtureSiteLayoutedManager.RemoveSiteLayoutedData(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        _ = Mysekai.FixtureController.UId;
        if (x20 == 0) goto B29;
        Mysekai.MysekaiSiteView.RemoveFixture(/* … */);
        if (x1 == 0) goto B29;
        if (x0 == 0) goto B29;
        TailCall(Sekai.Mysekai.HUD.MysekaiGridController.SetFocus);

    B11:
        if (x0 == 0) goto B29;
        Mysekai.FixtureController.ForceSetRotate(/* … */);
        if (x0 == 0) goto B29;
        Mysekai.FixtureController.SetGridPosition(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        if (x8 == 0) goto B29;
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        Mysekai.MysekaiFixtureUtility.AdjustStackPosition(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.FloorEditState.Reset(/* … */);
        goto B20;

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B28:
        return;

    B29:
        UnresolvedCall();
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B28;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ResetSelectFixture()
    {
        Mysekai.FloorEditState.Reset(/* … */);
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.FloorEditState.HideActionSelector);
    }

    private void RotationToRightStackedFixture(FixtureController baseObject, IReadOnlyList<LayoutEditData> stackedEditData)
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
        if (x20 == 0) goto B55;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B55;
        Mysekai.FixtureLayoutData.GetSquareMin(/* … */);
        _ = Mysekai.FixtureController.GridSizeOrigin;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x19 == 0) goto B55;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        if (x0 == 0) goto B39;

    B15:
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
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if (x20 == 0) goto B51;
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
        if (x0 == 0) goto B52;
        if (x20 == 0) goto B53;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B50;
        Mysekai.FixtureLayoutData.GetSquareMin(/* … */);
        _ = Mysekai.FixtureController.GridSizeOrigin;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        _ = Mysekai.FixtureController.Center;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        Mysekai.SiteLayoutUtility.CalculateRotatedPosition(/* … */);
        _ = Mysekai.FixtureController.Center;
        Mysekai.GridPosition.op_Subtraction(/* … */);
        _ = Mysekai.FixtureController.Center;
        Mysekai.SiteLayoutUtility.CalculateRotatedPosition(/* … */);
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.GridPosition.op_Subtraction(/* … */);
        Mysekai.FixtureController.SetGridPosition(/* … */);
        Mysekai.FixtureController.RotationSquareToRight(/* … */);
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        Mysekai.MysekaiFixtureUtility.AdjustStackPosition(/* … */);
        if (x20 != 0) goto B15;

    B39:
        UnresolvedCall();
        goto B54;

    B40:
        if (x20 == 0) goto B48;

    B41:
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B47;

    B46:

    B47:
        CallIndirect(x8);

    B48:
        if (x19 != 0) goto B56;
        return;

    B50:
        UnresolvedCall();
        goto B54;

    B51:
        UnresolvedCall();
        goto B54;

    B52:
        UnresolvedCall();
        goto B54;

    B53:
        UnresolvedCall();

    B54:

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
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
        if (x20 != 0) goto B41;
        goto B48;

    B87:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private GridPosition SearchSpiralOnPlane(GridData gridData, GridPosition center, int radius, int y, FixtureController fixtureController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, w23
        if (ArmCondition.GT) goto B8;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.FloorEditState.TryPlaceAt(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        // cmp w27, w23
        if (ArmCondition.LE) goto B4;

    B8:
        // cmp w28, w23
        if (ArmCondition.GT) goto B14;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.FloorEditState.TryPlaceAt(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        // cmp w28, w23
        if (ArmCondition.LE) goto B10;

    B14:
        // cmp w27, w8
        if (ArmCondition.LT) goto B20;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.FloorEditState.TryPlaceAt(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        // cmp w28, w8
        if (ArmCondition.GE) goto B16;

    B20:
        // cmp w27, w8
        if (ArmCondition.LE) goto B26;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.FloorEditState.TryPlaceAt(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        // cmp w27, w8
        if (ArmCondition.GT) goto B22;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:

    B29:
        return Result();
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp x8, x20
        if (ArmCondition.EQ) goto B47;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        SoundManager.PlaySEOneShot(/* … */);
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        if (x8 == 0) goto B36;
        if (x20 == 0) goto B36;
        _ = Mysekai.FixtureController.FixtureId;
        if (x22 == 0) goto B36;
        Mysekai.TutorialGuideController.SetupGuild(/* … */);
        Mysekai.FixtureController.GetGridPosition(/* … */);
        _ = Mysekai.FixtureController.FixtureDirection;
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutEditData>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        _ = Mysekai.FixtureController.FixtureId;
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        Mysekai.MysekaiFixtureUtility.GetPutLayoutType(/* … */);
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        Mysekai.TutorialGuideController.IsTutorialNavigation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        _ = Mysekai.FixtureController.FixtureId;
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        Mysekai.MysekaiFixtureUtility.IsBlock(/* … */);
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B36;
        Mysekai.FixtureLayoutData.GetFieldPosition(/* … */);
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Transform.position;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B36;
        Mysekai.FixtureLayoutData.GetCurrentGridSize(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.FocusOnLayoutEditEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        Mysekai.EventDispatcher.Publish(/* … */);

    B24:
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutEditEventData>(/* … */);
        _ = Mysekai.FixtureController.UId;
        if (x22 == 0) goto B36;
        Mysekai.LayoutEditEventData.SetUID(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        Mysekai.EventDispatcher.Publish(/* … */);
        Mysekai.FloorEditState.CalculateActionSelectorVisibility(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x1 == 0) goto B36;
        if (x0 == 0) goto B36;
        Mysekai.HUD.MysekaiGridController.SetFocus(/* … */);
        Mysekai.FixtureController.PlayScaleAnimation(/* … */);
        Mysekai.FixtureController.PlayPutSound(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        Mysekai.SiteLayoutUtility.GetStackedFixtures(/* … */);
        if (x0 == 0) goto B36;
        Mysekai.LayoutEditData.SetStackedFixtures(/* … */);
        _ = Mysekai.FixtureController.FixtureId;
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B47:
        return;

    B36:
        UnresolvedCall();
    }

    private void SetStackDataIfNeeded()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        Mysekai.FixtureController.GetUnderFixtureUid(/* … */);
        if (w8 == 0) goto B7;
        Mysekai.MysekaiUniqueID.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B16;

    B7:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        _ = Mysekai.FixtureController.UId;
        Mysekai.FixtureController.RemoveStackFixtureUid(/* … */);

    B13:
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        Mysekai.FixtureController.ClearUnderFixtureUid(/* … */);

    B16:
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (w9 == 0) goto B49;
        // cmp w8, #1
        if (ArmCondition.GE) goto B22;

    B20:
        return;

    B49:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;

    B22:
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x9 == 0) goto B47;
        if (x8 == 0) goto B47;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 == 0) goto B31;
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B20;
        goto B32;

    B31:
        UnresolvedCall();
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        _ = Mysekai.TileData.IsExists;
        if (w0 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        _ = Mysekai.TileData.UId;
        if (x20 == 0) goto B47;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B20;
        _ = Mysekai.FixtureController.FixtureId;
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        Mysekai.MysekaiFixtureUtility.IsPutBase(/* … */);
        if (w0 == 0) goto B20;
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        _ = Mysekai.FixtureController.UId;
        Mysekai.FixtureController.AddStackFixtureUid(/* … */);
        if (x8 == 0) goto B47;
        _ = Mysekai.FixtureController.UId;
        if (x19 == 0) goto B47;
        Mysekai.FixtureController.SetUnderFixtureUid(/* … */);
        return;

    B47:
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

    private void ShowTapNavigationDecideButton()
    {
        // Generated implementations: 1, 324 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        Mysekai.FloorEditState.IsEnableDecideButton(/* … */);
        if (w0 == 0) goto B22;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B23;
        _ = Mysekai.ScreenLayerSiteEditMode.DecideButton;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B23;
        ScreenManager.DisableTapScreen(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.MysekaiUtility.EnableGestureLayer(/* … */);
        Mysekai.FloorEditState.HideActionSelector(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B23;
        Mysekai.FixtureLayoutData.GetFieldPosition(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B23;
        Mysekai.FixtureLayoutData.GetCurrentGridSize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.FocusOnLayoutEditEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        Mysekai.EventDispatcher.Publish(/* … */);
        TailCall(Sekai.Mysekai.MysekaiTutorialUtility.HideAllEditNavigation);

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    private UniTask ShowTutorialGuide(int fixtureId)
    {
        // Async MoveNext: 1316 bytes, 98 blocks, 38 conditional branches.
        // Async call: Sekai.Mysekai.ScreenLayerSiteEditMode.get_SaveButton x1
        // Async call: Sekai.Mysekai.TutorialGuideController.IsTutorialGuid x1
        // Async call: Sekai.Mysekai.TutorialGuideController.ShowTutorialGuideFixture x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 2, 1328 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SwitchHouse(FixtureController currentHouse, FixtureSelectorEventData eventData)
    {
        // Async MoveNext: 2932 bytes, 187 blocks, 53 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Sekai.Mysekai.ActionSelectorVisibility.FromFixture x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x4
        // Async call: Sekai.Mysekai.FixtureController.GetGridPosition x4
        // Async call: Sekai.Mysekai.FixtureController.get_ColorId x3
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureDirection x4
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x3
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.FixtureSelectorEventData.get_FixtureId x1
        // Async call: Sekai.Mysekai.FloorEditState.GetPlaceableTile x1
        // Async call: Sekai.Mysekai.FloorEditState.RemovePutData x1
        // Async call: Sekai.Mysekai.FloorEditState.UpdateTileData x2
        // Async call: Sekai.Mysekai.GridPosition.op_Equality x1
        // Async call: Sekai.Mysekai.HUD.MysekaiGridController.SetFocus x1
        // Async call: Sekai.Mysekai.LayoutEditData..ctor x4
        // Async call: Sekai.Mysekai.LayoutEditEventData..ctor x1
        // Async call: Sekai.Mysekai.LayoutEditEventData.SetUID x1
        // Async call: Sekai.Mysekai.LayoutEditorStateBase.CantPutFixture x1
        // Async call: Sekai.Mysekai.LayoutEditorStateBase.RegisterLayoutCheckCallback x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.ShowPutEffect x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.UpdateFixture x2
        // Async call: Sekai.Mysekai.SiteLayoutUtility.CanPutFloor x1
        // Async call: Sekai.Mysekai.UpdateEditActionSelectorEventData..ctor x1
        // Async call: Sekai.Mysekai.UpdateFixtureEventData..ctor x2
        // Generated implementations: 2, 2944 bytes total.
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

    private bool TryPlaceAt(GridData gridData, GridPosition pos, FixtureController fixtureController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B11;
        if (x0 == 0) goto B11;
        Mysekai.TileDataDictionary.ContainsKey(/* … */);
        if (w0 == 0) goto B10;
        if (x19 == 0) goto B11;
        Mysekai.FixtureController.SetGridPosition(/* … */);
        if (x2 == 0) goto B11;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(Sekai.Mysekai.SiteLayoutUtility.CanPutFloor);

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    private void UpdateActionSelector(bool isUpdatePosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B36;
        if (x21 == 0) goto B26;
        if (w8 == 0) goto B37;
        Mysekai.SiteLayoutUtility.CanPutFloor(/* … */);
        if (w0 == 0) goto B16;

    B10:
        if (x9 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        Mysekai.TutorialGuideController.CanFinishTutorialGuide(/* … */);
        goto B17;

    B36:
        return;

    B37:
        UnresolvedCall();
        Mysekai.SiteLayoutUtility.CanPutFloor(/* … */);
        if (w0 != 0) goto B10;

    B16:

    B17:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        Mysekai.TutorialGuideController.IsTutorialGuid(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if (x8 == 0) goto B26;
        goto B38;

    B22:
        if (x8 == 0) goto B26;

    B38:
        Mysekai.FloorEditState.CalculateActionSelectorVisibility(/* … */);
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B26:
        UnresolvedCall();
    }

    private void UpdateEditRotateTargetPosition(GridPosition targetGrid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x20 == 0) goto B11;
        _ = Mysekai.FixtureController.LayoutData;
        Mysekai.FloorEditState.ClampPosition(/* … */);
        Mysekai.FixtureController.SetGridPosition(/* … */);
        if (x23 == 0) goto B11;
        Mysekai.FloorEditState.AdjustSelectTileHeight(/* … */);
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.FixtureController.SetGridPosition(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        if (x8 == 0) goto B11;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        Mysekai.MysekaiFixtureUtility.AdjustStackPosition(/* … */);
        Mysekai.GridPosition.op_Subtraction(/* … */);
        Mysekai.FloorEditState.UpdateStackedFixturesPositions(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void UpdateEditTargetPosition(GridPosition targetGrid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x19 == 0) goto B11;
        _ = Mysekai.FixtureController.LayoutData;
        Mysekai.FloorEditState.ClampPosition(/* … */);
        Mysekai.FixtureController.SetGridPosition(/* … */);
        if (x22 == 0) goto B11;
        Mysekai.FloorEditState.AdjustSelectTileHeight(/* … */);
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.FixtureController.SetGridPosition(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        if (x8 == 0) goto B11;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        Mysekai.MysekaiFixtureUtility.AdjustStackPosition(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void UpdateEditTargetStackFixture(GridPosition currentMoveValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B5:
        Mysekai.MysekaiFixtureUtility.AdjustStackPosition(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x22 == 0) goto B21;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        Mysekai.GridPosition.op_Addition(/* … */);
        Mysekai.FixtureController.SetGridPosition(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
        goto B22;

    B21:
        UnresolvedCall();

    B22:

    B23:
        UnresolvedCall();
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateStackedFixturesPositions(GridPosition offset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B32:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B18;
        if (x22 == 0) goto B19;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        Mysekai.GridPosition.op_Addition(/* … */);
        Mysekai.FixtureController.SetGridPosition(/* … */);
        goto B5;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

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
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateTileData(LayoutEditData target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x21 == 0) goto B17;
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.UId;
        _ = Mysekai.FixtureController.LayoutData;
        if (x22 == 0) goto B17;
        Mysekai.MysekaiSiteModel.AddTileData(/* … */);
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.FloorEditState.UpdateTileData(/* … */);
        goto B8;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
