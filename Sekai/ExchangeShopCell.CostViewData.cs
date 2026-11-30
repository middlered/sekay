// Sekai.ExchangeShopCell.CostViewData
namespace Sekai;

class ExchangeShopCell.CostViewData
{
    public CostViewData(MasterMaterialExchangeCost[] exchangeCosts, string iconAssetBundleName, string iconAssetAtlasName, string imageName, int quantity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ExchangeShopExchangeCostParts.ViewData>(/* … */);
        TailCall(Unresolved);
    }

    public ExchangeShopExchangeCostParts.ViewData get_CostPartsViewData()
    {
        return Result();
    }

    public MasterMaterialExchangeCost[] get_ExchangeCosts()
    {
        return Result();
    }

}
