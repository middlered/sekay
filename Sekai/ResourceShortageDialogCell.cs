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
        if (w8 == 0) goto B8;
        if (w8 == 0) goto B9;

    B6:
        // cmp w19, #0
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B10;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        goto B6;

    B10:
        UnresolvedCall();
    }

}
