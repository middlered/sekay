// Sekai.UIPartsRewardConfirmDialogCellItem
namespace Sekai;

class UIPartsRewardConfirmDialogCellItem
{
    public UIPartsRewardConfirmDialogCellItem()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(ResourceBoxDetail detail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x19 == 0) goto B4;
        TailJumpIndirect(x3);

    B4:
        UnresolvedCall();
    }

}
