// Sekai.PaidVirtualLivePlayListFilterData
namespace Sekai;

class PaidVirtualLivePlayListFilterData
{
    public PaidVirtualLivePlayListFilterData()
    {
        CallConstructor<PaidVirtualLiveShopItemFilterData>(/* … */);
        return Result();
    }

    public bool Filtered()
    {
        if (w8 == 0) goto B2;
        return Result();

    B2:
        TailCall(Sekai.PaidVirtualLiveShopItemFilterData.Filtered);
    }

}
