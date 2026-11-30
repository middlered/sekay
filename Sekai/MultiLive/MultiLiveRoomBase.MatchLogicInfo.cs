// Sekai.MultiLive.MultiLiveRoomBase.MatchLogicInfo
namespace Sekai.MultiLive;

class MultiLiveRoomBase.MatchLogicInfo
{
    public MatchLogicInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        _ = MasterDataManager.IsValid;
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterConfigToInt(/* … */);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public float get_ScaleUpSecond()
    {
        return Result();
    }

    public void set_ScaleUpSecond(float value)
    {
        return;
    }

}
