// Sekai.DebugTalkLogWindowCell
namespace Sekai;

class DebugTalkLogWindowCell
{
    public DebugTalkLogWindowCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void OnClickJump()
    {
        if (x8 == 0) goto B3;
        if (x9 == 0) goto B4;
        CallIndirect(x9);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void Setup(DebugTalkLogWindowCell.ViewData data, Action<int> onClickJump)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x21 == 0) goto B10;
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x20 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x19 == 0) goto B10;
        TailJumpIndirect(x3);

    B10:
        UnresolvedCall();
    }

    private void UpdateBodyOutlineText()
    {
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        if (x19 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

    private void UpdateNameOutlineText()
    {
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        if (x19 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

}
