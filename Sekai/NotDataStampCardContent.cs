// Sekai.NotDataStampCardContent
namespace Sekai;

class NotDataStampCardContent
{
    public NotDataStampCardContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void SetupContent()
    {
        BaseStampCardContent.SetupCardNumber(/* … */);
        TailJumpIndirect(x2);
    }

    protected override void SetupCover()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterPanelMission(/* … */);
        if (x0 == 0) goto B10;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        TimeUtility.IsWithinCurrentTime(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

}
