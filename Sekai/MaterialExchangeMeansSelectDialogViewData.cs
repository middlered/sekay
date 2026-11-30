// Sekai.MaterialExchangeMeansSelectDialogViewData
namespace Sekai;

class MaterialExchangeMeansSelectDialogViewData
{
    public MaterialExchangeMeansSelectDialogViewData(MasterMaterialExchange materialExchange, ExchangeMeansSelectDialogCellViewData[] cellViewDataArray, MasterResourceBox resourceBox)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B13;
        MasterResourceBox.IsExistDetails(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if (x21 == 0) goto B41;
        System.String.IsNullOrEmpty(/* … */);
        if (x8 == 0) goto B41;
        if (w9 == 0) goto B42;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if (x23 == 0) goto B41;
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B26;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        AssetBundleNames.GetMaterialExchangeThumbnailName(/* … */);
        UnresolvedCall();
        goto B28;

    B13:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B15:
        if (w8 == 0) goto B23;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        TailCall(CP.LogUtility.LogError);

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B26:
        if (x23 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B30;
        return Result();

    B30:
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B32:
        if (w8 == 0) goto B39;

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B20;
        goto B19;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
    }

    public ExchangeMeansSelectDialogCellViewData[] get_CellViewDataArray()
    {
        return Result();
    }

    public bool get_IsUseTargetResourceThumbnailAssetBundle()
    {
        return Result();
    }

    public string get_TargetResourceName()
    {
        return Result();
    }

    public string get_TargetResourceThumbnailAssetBundleName()
    {
        return Result();
    }

    public string get_TargetResourceThumbnailFileName()
    {
        return Result();
    }

    public UserResource get_TargetUserResource()
    {
        return Result();
    }

}
