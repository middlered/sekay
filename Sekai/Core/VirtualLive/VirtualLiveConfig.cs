// Sekai.Core.VirtualLive.VirtualLiveConfig
namespace Sekai.Core.VirtualLive;

class VirtualLiveConfig
{
    static VirtualLiveConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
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

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B4;
        UnresolvedCall();

    B4:
        // fcmp s0, s1
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        // fcmp s0, s1
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        // fcmp s0, s1
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public VirtualLiveConfig()
    {
        TailCall(System.Object..ctor);
    }

    public static float get_ItemCommitIntervalSec()
    {
        _ = ClientConfig.VirtualLive.VirtualLiveItemCommitIntervalTime;
        // fcmp s0, #0.0
        return Result();
    }

}
