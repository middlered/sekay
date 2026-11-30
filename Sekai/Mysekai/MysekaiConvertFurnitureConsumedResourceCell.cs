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
        if (w9 == 0) goto B13;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B16;

    B12:
        CallIndirect(x9);
        return;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x20 != 0) goto B12;

    B16:
        UnresolvedCall();
    }

}
