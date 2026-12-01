// Sekai.Mysekai.FenceEditModel
namespace Sekai.Mysekai;

class FenceEditModel
{
    public FenceEditModel()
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
        if ((w8 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B71:
        if ((w8 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();

    B72:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        goto B54;

    B8:
        if (x20 == 0) goto B59;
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
        if (x0 == 0) goto B34;

    B17:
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
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if (x20 == 0) goto B56;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        if (x0 == 0) goto B55;
        if (x0 == 0) goto B57;
        _ = Mysekai.FixtureController.GlobalPosition;
        if (x20 != 0) goto B17;

    B34:
        UnresolvedCall();
        goto B58;

    B35:
        if (x21 == 0) goto B43;

    B36:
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

    B43:
        if (x20 != 0) goto B60;
        // cmp w22, #5
        if (ArmCondition.EQ) goto B46;
        if (w22 != 0) goto B54;

    B46:
        if (x19 == 0) goto B59;
        if (x9 == 0) goto B51;

    B49:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B49;

    B51:
        UnresolvedCall();
        goto B53;

    B52:

    B53:
        CallIndirect(x8);

    B54:
        return Result();

    B55:
        UnresolvedCall();
        goto B58;

    B56:
        UnresolvedCall();
        goto B58;

    B57:
        UnresolvedCall();

    B58:

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B36;
        goto B43;

    B76:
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

    public void SetTargetData(FenceTargetData targetData)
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

    public FenceTargetData get_TargetData()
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

    private void set_TargetData(FenceTargetData value)
    {
        TailCall(Unresolved);
    }

}
