// Sekai.Mysekai.MysekaiConvertFurnitureConsumedResourceCell
namespace Sekai.Mysekai;

class MysekaiConvertFurnitureConsumedResourceCell
{
    public MysekaiConvertFurnitureConsumedResourceCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MysekaiConvertFurnitureConsumedResourceCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        if (x0 == 0) goto B16;
        UIPartsItemThumbnail.Setup(/* … */);
        if (x0 == 0) goto B16;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x8 == 0) goto B16;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B16;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B16;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x20 == 0) goto B16;
        // cmp w19, #0
        CallIndirect(x9);
        return;

    B16:
        UnresolvedCall();
    }

}
