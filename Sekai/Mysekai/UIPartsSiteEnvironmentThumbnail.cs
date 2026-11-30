// Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail
namespace Sekai.Mysekai;

class UIPartsSiteEnvironmentThumbnail
{
    public UIPartsSiteEnvironmentThumbnail()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(Sekai.UIPartsThumbnail..ctor);
    }

    public void Setup(UIPartsSiteEnvironmentThumbnail.ThumbnailData thumbnailData, Action onClick, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x9 == 0) goto B16;
        if (w9 == 0) goto B9;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleNames.GetMysekaiPhenomenaThumbnail(/* … */);
        goto B15;

    B9:
        if (x23 == 0) goto B16;
        if (x9 == 0) goto B16;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        AssetBundleNames.GetMysekaiPhenomenaThumbnail(/* … */);
        if (x8 == 0) goto B16;

    B15:
        CallIndirect(x9);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B16:
        UnresolvedCall();
    }

    public bool get_Interactable()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public MasterMysekaiPhenomena get_MasterPhenomena()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public void set_Interactable(bool value)
    {
        if (x0 == 0) goto B3;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

}
