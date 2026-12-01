// Sekai.MasterLessonMaterialCell.MasterLessonMaterialCellViewData
namespace Sekai;

class MasterLessonMaterialCell.MasterLessonMaterialCellViewData
{
    public MasterLessonMaterialCellViewData(int resourceId, IEnumerable<MasterLessonCost> masterLessonCosts)
    {
        // Generated implementations: 2, 60 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B32;
        CallConstructor<UIPartsSelectNumberItemCell.ViewData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;
        goto B7;

    B6:

    B7:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x22 != 0) goto B13;
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B32;
        UnresolvedCall();
        Utility.MasterLessonUtility.GetCostQuantityTable(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B32;
        Utility.MasterLessonUtility.GetMaxCostCount(/* … */);
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x21 == 0) goto B32;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B18:
        if (w8 == 0) goto B33;
        UnresolvedCall();
        if (x22 == 0) goto B32;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B32;

    B25:
        UnresolvedCall();
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B27:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B33;
        UnresolvedCall();
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        WordingManager.GetFormat(/* … */);
        UIPartsSelectNumberItemCell.ViewData.SetData(/* … */);
        UnresolvedCall();
        return Result();

    B31:
        CallIndirect(x8);
        if (x0 != 0) goto B25;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
    }

    public int GetNearestCost(int value)
    {
        TailCall(Sekai.Utility.MasterLessonUtility.GetNearestCost);
    }

    public IEnumerable<int> GetSelectedMasterLessonCostIds(int selectedMasterRank)
    {
        // Generated implementations: 2, 60 bytes total.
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
        if (x21 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        Utility.MasterLessonUtility.GetMasterLessonCostCount(/* … */);
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        TailCall(System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    public int GetTotalCost(int count)
    {
        TailCall(Sekai.Utility.MasterLessonUtility.GetTotalCost);
    }

    public override void SetSliderMaxValueByMaxExp(int maxExp)
    {
        // cmp w1, w8
        // cmp w1, #0
        Utility.MasterLessonUtility.GetTotalCost(/* … */);
        return;
    }

    private IReadOnlyDictionary<int, int> get_CostQuantityTable()
    {
        return Result();
    }

    public int get_DecrementCostQuantity()
    {
        TailCall(Sekai.Utility.MasterLessonUtility.GetDecrementCostQuantity);
    }

    public int get_IncrementCostQuantity()
    {
        TailCall(Sekai.Utility.MasterLessonUtility.GetIncrementCostQuantity);
    }

    private IReadOnlyList<MasterLessonCost> get_MasterLessonCosts()
    {
        return Result();
    }

    public int get_MaxSelectableCostCount()
    {
        return Result();
    }

    public PracticeCostTargetType get_PracticeCostTargetType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B10;

    B8:
        return Result();

    B9:
        CallIndirect(x8);
        if (x0 != 0) goto B8;

    B10:
        UnresolvedCall();
    }

    public int get_SelectedMasterLessonCostCount()
    {
        TailCall(Sekai.Utility.MasterLessonUtility.GetMasterLessonCostCount);
    }

    public IEnumerable<int> get_SelectedMasterLessonCostIds()
    {
        TailCall(Sekai.Utility.MasterLessonUtility.GetMasterLessonCostIds);
    }

}
