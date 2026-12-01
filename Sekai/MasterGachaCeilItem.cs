// Sekai.MasterGachaCeilItem
namespace Sekai;

class MasterGachaCeilItem
{
    public MasterGachaCeilItem()
    {
        TailCall(System.Object..ctor);
    }

    public bool IsEnableHeaderExchangeButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterConfigToString(/* … */);
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        TimeUtility.ConvertYYYYMMDDHHmmssToDateTime(/* … */);
        TimeUtility.ConvertDateTimeToToUnixTimeSeconds(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterGachaCeilExchangeSummaryByGachaCeilExchangeId(/* … */);
        if (x0 == 0) goto B8;
        // cmp x8, x20

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

}
