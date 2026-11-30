// Sekai.Mysekai.MysekaiGateInvitationSelectionCell.ViewData
namespace Sekai.Mysekai;

class MysekaiGateInvitationSelectionCell.ViewData
{
    public ViewData(int gameCharacterUnitId, bool inInvitation, bool isSelected, bool isSelectable, Action onSelected)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void InvokeOnSelected()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void SetSelected(bool isSelected)
    {
        return;
    }

    public int get_GameCharacterUnitId()
    {
        return Result();
    }

    public bool get_InInvitation()
    {
        return Result();
    }

    public bool get_IsHighlighted()
    {
        if (w8 == 0) goto B2;
        return Result();

    B2:
        // cmp w8, #0
        return Result();
    }

    public bool get_IsSelectable()
    {
        return Result();
    }

    public bool get_IsSelected()
    {
        return Result();
    }

    private void set_IsSelected(bool value)
    {
        return;
    }

}
