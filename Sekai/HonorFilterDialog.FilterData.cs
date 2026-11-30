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
        // cmp w8, #0
        // tst x1, #0xff
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        // cmp w8, #0
        // tst x1, #0xff00
        return Result();
    }

    public bool IsFiltering()
    {
        if (w8 == 0) goto B2;
        // cmp w8, #0
        return Result();

    B2:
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
