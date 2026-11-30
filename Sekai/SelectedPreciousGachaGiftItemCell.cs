// Sekai.SelectedPreciousGachaGiftItemCell
namespace Sekai;

class SelectedPreciousGachaGiftItemCell
{
    public SelectedPreciousGachaGiftItemCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private string CreateItemName(UserResource userResource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B7:
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        TailCall(System.String.Concat);

    B8:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);
        TailCall(System.String.Concat);

    B12:
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    private void CreateItemThumbnail(UserResource userResource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetCommonMaterialThumbnailName(/* … */);
        TailCall(Sekai.Utility.ResourceBoxUtility.CreateThumbnail);

    B8:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B10:
        if (w8 != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        TailCall(Sekai.Utility.ResourceBoxUtility.CreateThumbnail);

    B13:
        System.String.op_Equality(/* … */);
        if (w9 != 0) goto B12;
        goto B11;

    B15:
        UnresolvedCall();
    }

    public void Setup(UserResource userResource)
    {
        SelectedPreciousGachaGiftItemCell.CreateItemThumbnail(/* … */);
        SelectedPreciousGachaGiftItemCell.CreateItemName(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B2:
        UnresolvedCall();
    }

}
