// Sekai.ScreenLayerHeader.BoostConfigData
namespace Sekai;

class ScreenLayerHeader.BoostConfigData
{
    public BoostConfigData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        UserDataManager.GetBoostAutoRecoverMax(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

}
