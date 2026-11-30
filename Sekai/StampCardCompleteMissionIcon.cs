// Sekai.StampCardCompleteMissionIcon
namespace Sekai;

class StampCardCompleteMissionIcon
{
    public StampCardCompleteMissionIcon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(AssetBundleLoader loader, string assetBundleName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        AssetBundleNames.GetStampMissionSheetRewardIcon(/* … */);
        if (x20 == 0) goto B8;

    B3:
        AssetBundleLoader.GetFullAssetName(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        AssetBundleNames.GetStampMissionSheetRewardIcon(/* … */);
        if (x20 != 0) goto B3;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B10:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(UnityEngine.Object.Instantiate<object>);
    }

}
