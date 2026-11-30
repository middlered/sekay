// Sekai.ItemDetailDialog
namespace Sekai;

class ItemDetailDialog
{
    public ItemDetailDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Setup(UserResource resource, string description)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x22 == 0) goto B7;
        UIPartsIcon.Setup(/* … */);
        if (x0 == 0) goto B7;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

}
