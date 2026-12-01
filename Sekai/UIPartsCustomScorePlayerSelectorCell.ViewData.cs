// Sekai.UIPartsCustomScorePlayerSelectorCell.ViewData
namespace Sekai;

class UIPartsCustomScorePlayerSelectorCell.ViewData
{
    public ViewData(int index, string title)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<UI.UIPartsSelectorCellBase.ViewDataBase<object>>(/* … */);
        TailCall(Unresolved);
    }

    public int get_MemberIndex()
    {
        return Result();
    }

    public void set_MemberIndex(int value)
    {
        return;
    }

}
