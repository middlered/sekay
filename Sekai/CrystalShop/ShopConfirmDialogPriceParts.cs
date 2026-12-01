// Sekai.CrystalShop.ShopConfirmDialogPriceParts
namespace Sekai.CrystalShop;

class ShopConfirmDialogPriceParts
{
    public ShopConfirmDialogPriceParts()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(string quantity, BillingShopItemExchangeCostResourceType type)
    {
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        // cmp w19, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public bool get_IsPaidJewel()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

}
