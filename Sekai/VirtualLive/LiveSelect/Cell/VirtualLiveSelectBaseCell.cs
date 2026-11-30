// Sekai.VirtualLive.LiveSelect.Cell.VirtualLiveSelectBaseCell
namespace Sekai.VirtualLive.LiveSelect.Cell;

class VirtualLiveSelectBaseCell
{
    protected VirtualLiveSelectBaseCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    protected Texture LoadAsset(string assetBundleName, string assetName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B5;

    B2:
        AssetBundleNames.GetVirtualLiveBannerBundleName(/* … */);
        if (x22 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        AssetBundleNames.GetVirtualLiveBannerBundleName(/* … */);
        if (x22 == 0) goto B14;

    B6:
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B14;
        // cmp w8, #3
        if (ArmCondition.NE) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetVirtualLiveBannerBundleName(/* … */);
        if (x20 == 0) goto B14;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B14;
        UnresolvedCall();
        TailJumpIndirect(x3);

    B13:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B14:
        UnresolvedCall();
    }

    public void OnClickButton()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void OnClickCreateRoomButton()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void OnClickInfoButton()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void set_BalloonDisplay(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        return;

    B8:
        UnresolvedCall();
    }

}
