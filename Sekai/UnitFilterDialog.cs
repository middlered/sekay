// Sekai.UnitFilterDialog
namespace Sekai;

class UnitFilterDialog
{
    public UnitFilterDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override void Close()
    {
        UnresolvedCall();
        TailCall(Sekai.DialogBase.Close);
    }

    private UnitType ConvertFilterTypeToUnitType(UnitFilterDialog.FilterType filterUnitType)
    {
        // cmp w1, #8
        if (ArmCondition.HS) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private UnitFilterDialog.FilterType ConvertUnitTypeToFilterType(UnitType unitType)
    {
        // cmp w1, #8
        if (ArmCondition.HS) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        TailCall(Unresolved);
    }

    private UnitType GetCurrentSelectedUnitType()
    {
        if (x0 == 0) goto B2;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        TailCall(Sekai.UnitFilterDialog.ConvertFilterTypeToUnitType);

    B2:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B4;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        UnitFilterDialog.ConvertFilterTypeToUnitType(/* … */);
        CallIndirect(x8);

    B8:
        Common2ButtonDialog.OnClickOK(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void Setup(UnitType unitType, Action<UnitType> onFiltered)
    {
        UnitFilterDialog.ConvertUnitTypeToFilterType(/* … */);
        if (x0 == 0) goto B2;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

}
