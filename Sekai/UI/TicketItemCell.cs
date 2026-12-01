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
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if (x21 == 0) goto B19;
        CallIndirect(x9);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        CallIndirect(x9);

    B23:
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if (x19 == 0) goto B19;
        CallIndirect(x9);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        TailJumpIndirect(x3);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

}
