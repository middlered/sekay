// Sekai.Mysekai.HUD.WallGridModel
namespace Sekai.Mysekai.HUD;

class WallGridModel
{
    public WallGridModel(GridBound bound)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B9;

    B12:
        // cmp x24, x9
        if (ArmCondition.GE) goto B10;
        UnresolvedCall();
        CallConstructor<Mysekai.HUD.Grid2DModel>(/* … */);
        if (x27 == 0) goto B9;
        // cmp x24, x8
        if (ArmCondition.HS) goto B11;
        UnresolvedCall();
        if (x8 != 0) goto B12;

    B9:
        UnresolvedCall();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public Grid2DModel GetModel(GridType type)
    {
        // cmp w1, #3
        if (ArmCondition.GT) goto B22;
        // cmp w1, #2
        if (ArmCondition.EQ) goto B2;
        // cmp w1, #3
        if (ArmCondition.NE) goto B16;
        if (x8 == 0) goto B14;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B15;
        return Result();

    B22:
        // cmp w1, #4
        if (ArmCondition.EQ) goto B5;
        // cmp w1, #5
        if (ArmCondition.NE) goto B16;
        if (x8 == 0) goto B14;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B15;
        return Result();

    B2:
        if (x8 == 0) goto B14;
        if (w9 == 0) goto B15;
        return Result();

    B5:
        if (x8 == 0) goto B14;
        // cmp w9, #2
        if (ArmCondition.LS) goto B15;
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ResetFill()
    {
        if (x19 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        Mysekai.HUD.Grid2DFillDataTable.ResetFill(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

}
