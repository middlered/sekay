// Sekai.UI.UIPartsHashTagViewModel
namespace Sekai.UI;

class UIPartsHashTagViewModel
{
    public UIPartsHashTagViewModel(MasterMysekaiFixtureTag masterMysekaiFixtureTag, bool isHighlighted, Action<UIPartsHashTagViewModel> onSelect)
    {
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B2;
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void Dispose()
    {
        TailCall(Unresolved);
    }

    public void InvokeOnSelect()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public bool get_IsSelectable()
    {
        // cmp x8, #0
        return Result();
    }

}
