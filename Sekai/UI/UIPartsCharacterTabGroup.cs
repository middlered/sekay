// Sekai.UI.UIPartsCharacterTabGroup
namespace Sekai.UI;

class UIPartsCharacterTabGroup
{
    public UIPartsCharacterTabGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.UI.UIPartsFlexibleTabGroup<object>..ctor);
    }

    public Nullable<int> GetCurrentCharacterId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UI.UIPartsFlexibleTabGroup<object>.GetCurrentCell(/* … */);
        if (x0 == 0) goto B5;
        if (x8 == 0) goto B6;

    B5:
        return Result();

    B6:
        return Result();
    }

}
