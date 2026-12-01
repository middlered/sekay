// Sekai.Mysekai.RoadEditModel
namespace Sekai.Mysekai;

class RoadEditModel
{
    public RoadEditModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.GridData>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void AddJointData(int fixtureId, MysekaiUniqueID uId, FixtureLayoutData layoutData)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.GridData.AddJointData);

    B5:
        UnresolvedCall();
    }

    public void AddPlanningData(LayoutPlanningData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void AddSelectedTile(FixtureLayoutData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void ChangeEditMode(bool isSelectMode)
    {
        return;
    }

    public void ChangeLayoutType(MysekaiLayoutType layoutType)
    {
        return;
    }

    public void ClearDragStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    public void ClearPlanningData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        TailCall(System.Array.Clear);

    B6:

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void ClearPlanningGridData()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.GridData.RemoveAllTileData);

    B5:
        UnresolvedCall();
    }

    public void ClearSelectedTile()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        TailCall(System.Array.Clear);

    B6:

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void ClearTargetData()
    {
        TailCall(Unresolved);
    }

    public GridBound CreateGridBound()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.Mysekai.FieldUtility.CreateGridBound);
    }

    public Vector3 GetSelectedFixtureCenterPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        goto B22;

    B8:
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B24;
        _ = Mysekai.FixtureController.GlobalPosition;
        goto B10;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        if (x8 == 0) goto B26;

    B22:
        return Result();

    B23:
        UnresolvedCall();
        goto B25;

    B24:
        UnresolvedCall();

    B25:

    B26:
        UnresolvedCall();
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsSingleTarget()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        if (x8 == 0) goto B6;
        // cmp w8, #1
        return Result();

    B6:
        UnresolvedCall();
    }

    public void RemovePreviewJointData(GridPosition min, Vector3Int size, MysekaiUniqueID uid)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.GridData.RemoveJointData);

    B5:
        UnresolvedCall();
    }

    public void SetDragEnd(GridPosition dragEnd)
    {
        return;
    }

    public void SetDragStart(GridPosition dragStart)
    {
        return;
    }

    public void SetTargetData(RoadTargetData targetData)
    {
        TailCall(Unresolved);
    }

    public GridPosition get_DragEnd()
    {
        return Result();
    }

    public GridPosition get_DragStart()
    {
        return Result();
    }

    public MysekaiLayoutType get_LayoutType()
    {
        return Result();
    }

    public IReadOnlyList<LayoutPlanningData> get_PlanningDataList()
    {
        return Result();
    }

    public GridData get_PlanningGridData()
    {
        return Result();
    }

    public IReadOnlyList<FixtureLayoutData> get_SelectedTileList()
    {
        return Result();
    }

    public RoadTargetData get_TargetData()
    {
        return Result();
    }

    private List<LayoutPlanningData> get__planningDataList()
    {
        return Result();
    }

    private List<FixtureLayoutData> get__selectedTileList()
    {
        return Result();
    }

    private void set_DragEnd(GridPosition value)
    {
        return;
    }

    private void set_DragStart(GridPosition value)
    {
        return;
    }

    private void set_LayoutType(MysekaiLayoutType value)
    {
        return;
    }

    private void set_PlanningGridData(GridData value)
    {
        TailCall(Unresolved);
    }

    private void set_TargetData(RoadTargetData value)
    {
        TailCall(Unresolved);
    }

}
