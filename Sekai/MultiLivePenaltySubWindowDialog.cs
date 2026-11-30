// Sekai.MultiLivePenaltySubWindowDialog
namespace Sekai;

class MultiLivePenaltySubWindowDialog
{
    public MultiLivePenaltySubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void Setup(long penaltyEndAt)
    {
        return;
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x8, #0x3e7
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtility.SecToTimeString(/* … */);
        if (x19 == 0) goto B8;
        TailJumpIndirect(x3);

    B8:
        UnresolvedCall();
    }

}
