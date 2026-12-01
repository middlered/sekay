// Sekai.Mysekai.HUD.Grid2DTileTable
namespace Sekai.Mysekai.HUD;

class Grid2DTileTable
{
    public Grid2DTileTable(Grid2DBound bound2d)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        CallConstructor<Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();
    }

    public void AddState(Grid2DBound targetBound, GridFillState value)
    {
        // cmp w21, w26
        if (ArmCondition.GT) goto B2;
        // cmp w27, w8
        if (ArmCondition.LE) goto B11;

    B2:
        return;

    B11:
        goto B5;

    B12:
        // cmp w21, w26
        if (ArmCondition.EQ) goto B2;

    B5:
        goto B7;

    B13:
        // cmp w28, w25
        if (ArmCondition.EQ) goto B12;

    B7:
        CallConstructor<Mysekai.HUD.Grid2DPosition>(/* … */);
        Mysekai.HUD.Grid2DBound.IsOutSide(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        CallConstructor<Mysekai.HUD.Grid2DIndex>(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToGridIndex(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToArrayIndex(/* … */);
        goto B13;
    }

    public void AddState(Grid2DIndex index2d, GridFillState value)
    {
        Mysekai.ValueObjectConvertExtensions.ToArrayIndex(/* … */);
        return;
    }

    public void AddState(int index, GridFillState value)
    {
        return;
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);
        return;
    }

    public void OverwriteState(int index, GridFillState value)
    {
        return;
    }

    public void Reset(Grid2DIndex index2d)
    {
        Mysekai.ValueObjectConvertExtensions.ToArrayIndex(/* … */);
        return;
    }

    public void Resize(Grid2DBound bound2d)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, w1
        if (ArmCondition.GE) goto B4;
        TailCall(UnityEngine.Rendering.ArrayExtensions.ResizeArray<__Il2CppFullySharedGenericStructType>);

    B4:
        return;
    }

    private Grid2DTileCount get_TileCount()
    {
        return Result();
    }

    public NativeArray<GridFillState> get_TileViewStates()
    {
        return Result();
    }

}
