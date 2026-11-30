// Sekai.UI.PresentHistoryCell
namespace Sekai.UI;

class PresentHistoryCell
{
    public PresentHistoryCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public virtual void Initialize()
    {
        return;
    }

    public void Setup(UserPresentHistoryData userPresentHistory)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        if (x0 == 0) goto B17;
        UI.PresentCellView.SetThumbnail(/* … */);
        if (x21 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LE) goto B7;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        goto B8;

    B7:

    B8:
        if (x23 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        System.String.Concat(/* … */);
        if (x23 == 0) goto B17;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp x9, #0
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B17;
        if (x8 == 0) goto B17;
        // cmp x0, #0
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

}
