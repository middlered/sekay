// Sekai.UI.TicketItemCell
namespace Sekai.UI;

class TicketItemCell
{
    public TicketItemCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void CleanUpThumbnailCache()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Setup(StreamingLiveTicketExchangeConfirmDialog.ViewData viewData, string itemName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UI.TicketItemCell.CleanUpThumbnailCache(/* … */);
        if (x20 == 0) goto B19;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B19;
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        if (x22 == 0) goto B19;
        CallIndirect(x9);
        if (w8 == 0) goto B13;
        if (x21 == 0) goto B19;
        CallIndirect(x9);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        CallIndirect(x9);

    B13:
        if (w8 == 0) goto B18;
        if (x19 == 0) goto B19;
        CallIndirect(x9);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        TailJumpIndirect(x3);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

}
