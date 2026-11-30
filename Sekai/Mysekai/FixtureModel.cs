// Sekai.Mysekai.FixtureModel
namespace Sekai.Mysekai;

class FixtureModel
{
    public FixtureModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureCustomData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void AddStackFixtureUid(MysekaiUniqueID uid)
    {
        if (x20 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B5;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add);

    B5:
        return;
    }

    public void AttachMeta(FixtureBundleMeta meta, FixtureColorDataCollection fixtureColorDataCollection)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureStackData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.Mysekai.FixtureModel.SetupGridCountList);
    }

    public void ClearStackFixtureUidList()
    {
        if (x19 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B5;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear);

    B5:
        return;
    }

    public void ClearUnderFixtureUid()
    {
        if (x0 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void CreateStackEnableData()
    {
        // Generated implementations: 2, 256 bytes total.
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
        if (x19 == 0) goto B34;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        _ = CP.D2Array<__Il2CppFullySharedGenericType>.RowCount;
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        _ = CP.D2Array<__Il2CppFullySharedGenericType>.ColumnCount;
        // cmp w8, #0
        // cmp w9, #0
        // cmp w10, #1
        // ccmp w0, #1, #8, ge
        if (ArmCondition.GE) goto B15;

    B12:
        if (w8 == 0) goto B35;
        if (x20 != 0) goto B39;
        goto B36;

    B15:
        goto B17;

    B16:
        // cmp w28, w8
        if (ArmCondition.EQ) goto B12;

    B17:
        goto B20;

    B18:
        UnresolvedCall();

    B19:
        // cmp w8, w19
        if (ArmCondition.EQ) goto B16;

    B20:
        if (x0 == 0) goto B34;
        if (w9 != 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B23:
        _ = Mysekai.FixtureLayoutData.MaxY;
        if (x8 == 0) goto B34;
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x0 == 0) goto B34;
        Mysekai.FixtureLayoutData.GetSquareMin(/* … */);
        if (x8 == 0) goto B34;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        Mysekai.SiteLayoutUtility.CalculateRotatedPosition(/* … */);
        if (x8 == 0) goto B34;
        Mysekai.GridSize.op_Implicit(/* … */);
        if (x8 == 0) goto B34;
        Mysekai.SiteLayoutUtility.AdjustRotatePosition(/* … */);
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        CP.D2Array<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<Mysekai.StackEnableData>(/* … */);
        if (w8 == 0) goto B19;
        if (x0 != 0) goto B18;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        if (x20 != 0) goto B39;

    B36:
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B39:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x20 != 0) goto B45;
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B45:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    public GridBound GetBoundingBox()
    {
        if (x9 == 0) goto B2;
        TailCall(Sekai.Mysekai.GridBound..ctor);

    B2:
        UnresolvedCall();
    }

    public GridAreaData GetCurrentAddUsingGridList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        TailCall(Sekai.Mysekai.FixtureModel.GetGridAreaDataWithCurrentRotation);

    B4:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    public GridAreaData GetCurrentCutsceneAreaGridList(bool isCenterZero = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        TailCall(Sekai.Mysekai.FixtureModel.GetGridAreaDataWithCurrentRotation);

    B4:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    public Vector3Int GetCurrentGridSize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        Mysekai.FixtureLayoutData.GetCurrentGridSize(/* … */);
        return Result();

    B4:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B6:
        if (w8 == 0) goto B16;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    public GridAreaData GetCurrentMotionAreaGridList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        TailCall(Sekai.Mysekai.FixtureModel.GetGridAreaDataWithCurrentRotation);

    B4:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    public FieldPosition GetFieldPosition()
    {
        if (x0 == 0) goto B2;
        Mysekai.FixtureLayoutData.GetFieldPosition(/* … */);
        CallConstructor<Mysekai.FieldPosition>(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    private GridAreaData GetGridAreaDataWithCurrentRotation(GridAreaData gridAreaData, bool isCenterZero = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<Mysekai.GridAreaData>(/* … */);
        if (x8 == 0) goto B18;
        if (x22 == 0) goto B18;
        Mysekai.GridAreaData.Rotate(/* … */);
        return Result();

    B6:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B18:
        UnresolvedCall();
    }

    public HashSet<MysekaiUniqueID> GetStackFixtureUidList()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public MysekaiUniqueID GetUnderFixtureUid()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public bool IsWithInGridPosition(GridPosition gridPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B21;
        if (w8 == 0) goto B6;
        // cmp w8, w22, sxtb
        if (ArmCondition.LE) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        // cmp w8, w22, sxtb
        if (ArmCondition.GT) goto B5;

    B7:
        if (x8 == 0) goto B21;
        if (w8 == 0) goto B11;
        // cmp w8, w22, sxtb
        if (ArmCondition.GE) goto B12;

    B10:
        return Result();

    B11:
        UnresolvedCall();
        // cmp w8, w22, sxtb
        if (ArmCondition.LT) goto B10;

    B12:
        if (x8 == 0) goto B21;
        if (w8 == 0) goto B16;
        // cmp w8, w19, asr #24
        if (ArmCondition.LE) goto B17;

    B15:
        return Result();

    B16:
        UnresolvedCall();
        // cmp w8, w19, asr #24
        if (ArmCondition.GT) goto B15;

    B17:
        if (x8 == 0) goto B21;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        // cmp w8, w19, asr #24
        return Result();

    B21:
        UnresolvedCall();
    }

    public void RemoveStackFixtureUid(MysekaiUniqueID uid)
    {
        if (x20 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        return;

    B5:
        if (x0 == 0) goto B7;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove);

    B7:
        UnresolvedCall();
    }

    public void RotationSquareToRight()
    {
        if (x0 == 0) goto B2;
        Mysekai.FixtureLayoutData.RotationSquareToRight(/* … */);
        TailCall(Sekai.Mysekai.FixtureModel.CreateStackEnableData);

    B2:
        UnresolvedCall();
    }

    public void SetCenter(GridPosition grid)
    {
        if (x0 == 0) goto B2;
        Mysekai.FixtureLayoutData.SetCenter(/* … */);

    B2:
        TailCall(Sekai.Mysekai.FixtureModel.CreateStackEnableData);
    }

    public void SetCustomFixtureRotation(float rotation)
    {
        if (x8 == 0) goto B2;

    B2:
        return;
    }

    public void SetGimmickFixtureStateType(GimmickFixtureStateType type)
    {
        return;
    }

    public void SetLocatedSiteType(MysekaiSiteType siteType)
    {
        return;
    }

    public void SetRotate(Direction direction)
    {
        if (x0 == 0) goto B2;
        Mysekai.FixtureLayoutData.SetRotate(/* … */);
        TailCall(Sekai.Mysekai.FixtureModel.CreateStackEnableData);

    B2:
        UnresolvedCall();
    }

    public void SetUnderFixtureUid(MysekaiUniqueID uid)
    {
        if (x0 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void Setup(int fixtureId, int colorId, MysekaiUniqueID uId, MysekaiLayoutType layoutType, IReadOnlyList<FixtureAttachPoint> viewActionPoints)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterSystemFixture(/* … */);
        if (x0 == 0) goto B8;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B9;

    B8:

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureLayoutData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.FixtureModel.SetupSlots(/* … */);
        Mysekai.FixtureModel.SetupPlayerTimelineLocateIndexes(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void SetupCustom(int id, int customFixtureId, MysekaiUniqueID uId, MysekaiLayoutType layoutType)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B36;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B16;
        goto B24;

    B8:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B10:
        if (w8 == 0) goto B30;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        goto B27;

    B16:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B18:
        if (w8 == 0) goto B34;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogError(/* … */);

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureLayoutData>(/* … */);
        UnresolvedCall();

    B27:
        return;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B36:
        UnresolvedCall();
    }

    public void SetupDummy(int id, int colorId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUniqueID>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterFixture(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureLayoutData>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    private void SetupGridCountList(FixtureBundleMeta meta)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.GridAreaData>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B13;
        if (x1 == 0) goto B6;
        if (x0 == 0) goto B13;
        Mysekai.GridAreaData.Setup(/* … */);

    B6:
        UnresolvedCall();
        CallConstructor<Mysekai.GridAreaData>(/* … */);
        UnresolvedCall();
        if (x1 == 0) goto B9;
        if (x0 == 0) goto B13;
        Mysekai.GridAreaData.Setup(/* … */);

    B9:
        UnresolvedCall();
        CallConstructor<Mysekai.GridAreaData>(/* … */);
        UnresolvedCall();
        if (x1 == 0) goto B12;
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.GridAreaData.Setup);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void SetupPlayerTimelineLocateIndexes(IReadOnlyList<FixtureAttachPoint> viewActionPoints)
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
        // cmp w8, #2
        if (ArmCondition.NE) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterMysekaiFixturePlayerTimelines(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B14;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B7:
        if (w8 == 0) goto B37;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B39;
        goto B17;

    B16:

    B17:
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.LT) goto B24;
        goto B13;

    B23:
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.GE) goto B13;

    B24:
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
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        Mysekai.MysekaiTalkUtility.TryGenerateFixturePlayerActionLocateData(/* … */);
        if (w0 == 0) goto B16;
        if (x0 == 0) goto B39;
        UnresolvedCall();
        goto B16;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B39:
        UnresolvedCall();
    }

    private void SetupSlots(IReadOnlyList<FixtureAttachPoint> viewActionPoints)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B45;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B41;
        goto B12;

    B11:
        if (x20 == 0) goto B41;

    B12:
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
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (x20 == 0) goto B42;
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
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        Mysekai.MysekaiTalkUtility.TryParseActionPointNameToSlotId(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (x0 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryAdd(/* … */);
        goto B11;

    B31:
        if (x20 == 0) goto B39;

    B32:
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);

    B39:
        if (x19 != 0) goto B46;
        return;

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();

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
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B32;
        goto B39;

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateCutsceneAreaOverlap(FixtureController fixtureController, List<FixtureController> otherFixtureList)
    {
        Mysekai.FixtureModel.GetCurrentCutsceneAreaGridList(/* … */);
        if (x0 == 0) goto B3;
        Mysekai.GridAreaData.GetOverlapState(/* … */);
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void UpdateCutsceneAreaWithinGrid(GridData gridData)
    {
        Mysekai.FixtureModel.GetCurrentCutsceneAreaGridList(/* … */);
        if (x0 == 0) goto B2;
        Mysekai.GridAreaData.GetInnerState(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    public void UpdateMotionAreaOverlap(FixtureController fixtureController, List<FixtureController> otherFixtureList)
    {
        Mysekai.FixtureModel.GetCurrentMotionAreaGridList(/* … */);
        if (x0 == 0) goto B3;
        Mysekai.GridAreaData.GetOverlapState(/* … */);
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public Dictionary<int, bool> get_ActionSlots()
    {
        return Result();
    }

    private GridAreaData get_AddUsingGrid()
    {
        return Result();
    }

    public string get_AssetBundleName()
    {
        return Result();
    }

    public int get_ColorId()
    {
        return Result();
    }

    public FixtureCustomData get_CustomData()
    {
        return Result();
    }

    private GridAreaData get_CutsceneArea()
    {
        return Result();
    }

    public FixtureColorDataCollection get_FixtureColorDataCollection()
    {
        return Result();
    }

    public MysekaiFixtureHandleType get_FixtureHandleType()
    {
        return Result();
    }

    public int get_FixtureId()
    {
        return Result();
    }

    public MysekaiFixturePutType get_FixturePutType()
    {
        return Result();
    }

    public MysekaiFixtureType get_FixtureType()
    {
        return Result();
    }

    public GimmickFixtureStateType get_GimmickFixtureStateType()
    {
        return Result();
    }

    public bool get_HasCutsceneArea()
    {
        return Result();
    }

    public bool get_IsCutsceneAreaOverlap()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool get_IsCutsceneAreaWithinGrid()
    {
        return Result();
    }

    public bool get_IsGameCharacterAction()
    {
        return Result();
    }

    public bool get_IsMotionAreaOverlap()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public FixtureLayoutData get_LayoutData()
    {
        return Result();
    }

    public MysekaiSiteType get_LocatedSiteType()
    {
        return Result();
    }

    private GridAreaData get_MotionArea()
    {
        return Result();
    }

    public MysekaiFixturePlayerActionType get_PlayerFixtureActionType()
    {
        return Result();
    }

    public List<FixturePlayerActionLocateData> get_PlayerTimelineLocates()
    {
        return Result();
    }

    public int get_PutSoundId()
    {
        return Result();
    }

    public MysekaiSettableLayoutType get_SettableLayoutType()
    {
        return Result();
    }

    private FixtureStackData get_StackData()
    {
        return Result();
    }

    public List<StackEnableData> get_StackEnableData()
    {
        return Result();
    }

    public float get_StackHeight()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public Nullable<MysekaiSystemFixtureType> get_SystemFixtureType()
    {
        return Result();
    }

    public MysekaiUniqueID get_UId()
    {
        return Result();
    }

    private void set_ActionSlots(Dictionary<int, bool> value)
    {
        TailCall(Unresolved);
    }

    private void set_AddUsingGrid(GridAreaData value)
    {
        TailCall(Unresolved);
    }

    private void set_AssetBundleName(string value)
    {
        TailCall(Unresolved);
    }

    private void set_ColorId(int value)
    {
        return;
    }

    private void set_CustomData(FixtureCustomData value)
    {
        TailCall(Unresolved);
    }

    private void set_CutsceneArea(GridAreaData value)
    {
        TailCall(Unresolved);
    }

    private void set_FixtureColorDataCollection(FixtureColorDataCollection value)
    {
        TailCall(Unresolved);
    }

    private void set_FixtureHandleType(MysekaiFixtureHandleType value)
    {
        return;
    }

    private void set_FixtureId(int value)
    {
        return;
    }

    private void set_FixturePutType(MysekaiFixturePutType value)
    {
        return;
    }

    private void set_FixtureType(MysekaiFixtureType value)
    {
        return;
    }

    private void set_GimmickFixtureStateType(GimmickFixtureStateType value)
    {
        return;
    }

    private void set_HasCutsceneArea(bool value)
    {
        return;
    }

    private void set_IsCutsceneAreaWithinGrid(bool value)
    {
        return;
    }

    private void set_IsGameCharacterAction(bool value)
    {
        return;
    }

    private void set_LayoutData(FixtureLayoutData value)
    {
        TailCall(Unresolved);
    }

    private void set_LocatedSiteType(MysekaiSiteType value)
    {
        return;
    }

    private void set_MotionArea(GridAreaData value)
    {
        TailCall(Unresolved);
    }

    private void set_PlayerFixtureActionType(MysekaiFixturePlayerActionType value)
    {
        return;
    }

    private void set_PlayerTimelineLocates(List<FixturePlayerActionLocateData> value)
    {
        TailCall(Unresolved);
    }

    private void set_PutSoundId(int value)
    {
        return;
    }

    private void set_SettableLayoutType(MysekaiSettableLayoutType value)
    {
        return;
    }

    private void set_StackData(FixtureStackData value)
    {
        TailCall(Unresolved);
    }

    private void set_SystemFixtureType(Nullable<MysekaiSystemFixtureType> value)
    {
        return;
    }

    private void set_UId(MysekaiUniqueID value)
    {
        TailCall(Unresolved);
    }

}
