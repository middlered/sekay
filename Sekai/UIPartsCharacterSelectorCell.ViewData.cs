// Sekai.UIPartsCharacterSelectorCell.ViewData
namespace Sekai;

class UIPartsCharacterSelectorCell.ViewData
{
    public ViewData(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if (w8 == 0) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B8:
        return Result();

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        // cmp w19, #1
        // ccmp w8, #0, #4, eq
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
