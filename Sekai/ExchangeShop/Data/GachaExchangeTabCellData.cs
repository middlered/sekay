// Sekai.ExchangeShop.Data.GachaExchangeTabCellData
namespace Sekai.ExchangeShop.Data;

class GachaExchangeTabCellData
{
    public GachaExchangeTabCellData(UIPartsLeftTabListThumbnailCell.ThumbnailViewData viewData, MasterGachaCeilExchangeSummary masterGachaCeilExchangeSummary)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterGachaCeilItem(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public MasterGachaCeilExchangeSummary get_MasterGachaCeilExchangeSummary()
    {
        return Result();
    }

    public MasterGachaCeilItem get_MasterGachaCeilItem()
    {
        return Result();
    }

}
