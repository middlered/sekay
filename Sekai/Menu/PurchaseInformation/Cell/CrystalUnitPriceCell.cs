// Sekai.Menu.PurchaseInformation.Cell.CrystalUnitPriceCell
namespace Sekai.Menu.PurchaseInformation.Cell;

class CrystalUnitPriceCell
{
    public CrystalUnitPriceCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(UserGamedata.PaidUnitPrice paidUnitPrice, bool isLast)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        WordingManager.Get(/* … */);
        if (x21 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B11;

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Format(/* … */);
        if (x22 == 0) goto B11;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

}
