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
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x20 == 0) goto B17;
        // cmp w19, #0
        CallIndirect(x9);
        return;

    B17:
        UnresolvedCall();
    }

}
