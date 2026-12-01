// Sekai.PaidVirtualLiveBuyRewardCellItem
namespace Sekai;

class PaidVirtualLiveBuyRewardCellItem
{
    public PaidVirtualLiveBuyRewardCellItem()
    {
        TailCall(Sekai.UIPartsRewardConfirmDialogCellItem..ctor);
    }

    public void SetGetIconActive(bool isActive)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

}
