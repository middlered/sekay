// Sekai.UIPartsCharacterSelectorCell.ViewData
namespace Sekai;

class UIPartsCharacterSelectorCell.ViewData
{
    public ViewData(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.UI.UIPartsSelectorCellBase.ViewDataBase<object>..ctor);
    }

    public Color get_BackgroundColor()
    {
        return Result();
    }

    public Nullable<int> get_CharacterId()
    {
        return Result();
    }

    public bool get_IsPiapro()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B8:
        return Result();

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        // cmp w19, #1
        return Result();
    }

    public Nullable<UnitType> get_UnitType()
    {
        return Result();
    }

    public void set_BackgroundColor(Color value)
    {
        return;
    }

    public void set_CharacterId(Nullable<int> value)
    {
        return;
    }

    public void set_UnitType(Nullable<UnitType> value)
    {
        return;
    }

}
