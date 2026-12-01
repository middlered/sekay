// Sekai.HonorFilterDialog.FilterData
namespace Sekai;

class HonorFilterDialog.FilterData
{
    public FilterData(bool bonusON, bool bonusOFF)
    {
        return Result();
    }

    public bool IsChanged(HonorFilterDialog.FilterData target)
    {
        // cmp w9, w8
        if (ArmCondition.EQ) goto B5;
        return Result();

    B5:
        return Result();
    }

    public bool IsFiltering()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        return Result();

    B5:
        return Result();
    }

    public bool get_BonusOFF()
    {
        return Result();
    }

    public bool get_BonusON()
    {
        return Result();
    }

    public void set_BonusOFF(bool value)
    {
        return;
    }

    public void set_BonusON(bool value)
    {
        return;
    }

}
