// Sekai.ResourceShortageDialogCell
namespace Sekai;

class ResourceShortageDialogCell
{
    public ResourceShortageDialogCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(ResourceShortageDialogCell.CellData data)
    {
        if (x1 == 0) goto B10;
        if (x0 == 0) goto B10;
        UIPartsItemThumbnail.Setup(/* … */);
        if (x0 == 0) goto B10;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        Utility.UserResourceUtility.GetResourceName(/* … */);
        if (x21 == 0) goto B10;
        UI.CustomTextMesh.SetText(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        // cmp w19, #0
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B10;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

}
