// Sekai.EventExchangeShop.Data.EventExchangeTabCellData
namespace Sekai.EventExchangeShop.Data;

class EventExchangeTabCellData
{
    public EventExchangeTabCellData(UIPartsLeftTabListThumbnailCell.ThumbnailViewData viewData, MasterEventExchangeSummary masterEventExchangeSummary)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B16;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterEvent(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B16;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B9:
        if (w8 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B12:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B17;
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
    }

    public MasterEvent get_MasterEvent()
    {
        return Result();
    }

    public MasterEventExchangeSummary get_MasterEventExchangeSummary()
    {
        return Result();
    }

}
