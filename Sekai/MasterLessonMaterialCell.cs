// Sekai.MasterLessonMaterialCell
namespace Sekai;

class MasterLessonMaterialCell
{
    public MasterLessonMaterialCell()
    {
        TailCall(Sekai.UIPartsSelectNumberItemCell..ctor);
    }

    protected override void DecrementSelectNum()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B6;
        // cmp x8, x1
        if (ArmCondition.NE) goto B6;
        Utility.MasterLessonUtility.GetDecrementCostQuantity(/* … */);
        CallIndirect(x9);
        // cmp w20, w0
        // cmp w20, #0
        TailCall(Sekai.UIPartsSelectNumberItemCell.UpdateItemSelectNum);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    private int GetClampSelectNum(int value)
    {
        CallIndirect(x9);
        // cmp w19, w0
        // cmp w19, #0
        return Result();
    }

    protected override int GetItemSelectNumMax()
    {
        UIPartsSelectNumberItemCell.GetItemSelectNumMax(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B6;
        // cmp x8, x1
        if (ArmCondition.NE) goto B6;
        TailCall(Sekai.Utility.MasterLessonUtility.GetTotalCost);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    protected override int GetValueChangeNum(float num)
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        if (x0 == 0) goto B10;

    B4:
        // cmp w10, w9
        if (ArmCondition.LO) goto B11;
        // cmp x8, x1
        if (ArmCondition.NE) goto B11;
        // fcmp s0, s1
        Utility.MasterLessonUtility.GetNearestCost(/* … */);
        CallIndirect(x9);
        // cmp w20, w0
        // cmp w20, #0
        return Result();

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        if (x0 != 0) goto B4;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    protected override void IncrementSelectNum()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B6;
        // cmp x8, x1
        if (ArmCondition.NE) goto B6;
        Utility.MasterLessonUtility.GetIncrementCostQuantity(/* … */);
        CallIndirect(x9);
        // cmp w20, w0
        // cmp w20, #0
        TailCall(Sekai.UIPartsSelectNumberItemCell.UpdateItemSelectNum);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    private MasterLessonMaterialCell.MasterLessonMaterialCellViewData get_ViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        // cmp w10, w9
        if (ArmCondition.LO) goto B6;
        // cmp x8, x1
        if (ArmCondition.NE) goto B6;

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

}
