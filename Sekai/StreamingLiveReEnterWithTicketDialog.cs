// Sekai.StreamingLiveReEnterWithTicketDialog
namespace Sekai;

class StreamingLiveReEnterWithTicketDialog
{
    public StreamingLiveReEnterWithTicketDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void Setup(string ticketName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        if (x20 == 0) goto B6;
        TailJumpIndirect(x3);

    B6:
        UnresolvedCall();
    }

}
