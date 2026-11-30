// Sekai.Core.VirtualLive.StampView
namespace Sekai.Core.VirtualLive;

class StampView
{
    public StampView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void PlayAsOtherPlayer(MasterStampModel masterStamp, float stageBaseScale, float stageAmplification, Transform cameraTransform, PlayerView followPlayer)
    {
        CallIndirect(x9);
        if (x22 == 0) goto B5;
        _ = MasterStampModel.IsIllustration;
        if ((w0 & (1UL << 0)) == 0) goto B3;
        goto B4;

    B3:
        _ = MasterStampModel.IsNoCharacterIllustration;

    B4:
        _ = MasterStampModel.AssetBundleName;
        _ = MasterStampModel.BalloonAssetBundleName;
        CallIndirect(x9);
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

}
