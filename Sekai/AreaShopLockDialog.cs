// Sekai.AreaShopLockDialog
namespace Sekai;

class AreaShopLockDialog
{
    public AreaShopLockDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Setup(MasterAreaItem masterAreaItem, Texture texture, int releaseConditionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x22 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailJumpIndirect(x3);

    B9:
        UnresolvedCall();
    }

}
