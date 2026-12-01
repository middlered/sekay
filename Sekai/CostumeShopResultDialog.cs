// Sekai.CostumeShopResultDialog
namespace Sekai;

class CostumeShopResultDialog
{
    public CostumeShopResultDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Setup(MasterCostume3DShopItem shopItem, MasterCostume3D costume3D)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x21 == 0) goto B12;
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (w21 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);

    B8:
        if (w20 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B12:
        UnresolvedCall();
    }

}
