// Sekai.VirtualBoothShop.Dialog.Parts.ProvisionRateCell
namespace Sekai.VirtualBoothShop.Dialog.Parts;

class ProvisionRateCell
{
    public ProvisionRateCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(string itemName, float pickRate, bool isLastCell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B6;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

}
