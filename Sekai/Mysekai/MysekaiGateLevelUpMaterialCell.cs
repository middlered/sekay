// Sekai.Mysekai.MysekaiGateLevelUpMaterialCell
namespace Sekai.Mysekai;

class MysekaiGateLevelUpMaterialCell
{
    public MysekaiGateLevelUpMaterialCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MysekaiGateLevelUpMaterialCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        if (x0 == 0) goto B17;
        UIPartsItemThumbnail.Setup(/* … */);
        if (x0 == 0) goto B17;
        UIPartsItemThumbnail.set_Interactable(/* … */);
        if (x0 == 0) goto B17;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B17;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B17;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B17;
        UI.CustomTextMesh.SetText(/* … */);
        if (w9 == 0) goto B14;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B17;

    B13:
        CallIndirect(x9);
        return;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x20 != 0) goto B13;

    B17:
        UnresolvedCall();
    }

}
