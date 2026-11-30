// Sekai.Mysekai.Inventory.DisassembleRewardPreviewItem
namespace Sekai.Mysekai.Inventory;

class DisassembleRewardPreviewItem
{
    public DisassembleRewardPreviewItem()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void RefreshQuantity(int num)
    {
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B2;
        CallIndirect(x9);
        return;

    B2:
        UnresolvedCall();
    }

    public void Setup(UserResource resource)
    {
        if (x0 == 0) goto B6;
        UIPartsItemThumbnail.Setup(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x21 == 0) goto B6;
        CallIndirect(x9);
        if (x20 == 0) goto B6;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B6;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UIPartsItemThumbnail.ShowInnerText);

    B6:
        UnresolvedCall();
    }

}
