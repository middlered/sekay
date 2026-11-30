// Sekai.ScreenLayerCollectionGachaResaleModel.TabCellData
namespace Sekai;

class ScreenLayerCollectionGachaResaleModel.TabCellData
{
    public TabCellData(MasterCustomProfileCollectionGacha collectionGacha)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetCollectionGachaLogoName(/* … */);
        CallConstructor<UI.UIPartsLeftTabListThumbnailCell.ThumbnailViewData>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public int get_CollectionGachaId()
    {
        return Result();
    }

}
