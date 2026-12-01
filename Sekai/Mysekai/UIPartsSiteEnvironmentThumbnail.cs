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
        if (x0 == 0) goto B7;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        AssetBundleNames.GetMysekaiPhenomenaThumbnail(/* … */);
        goto B26;

    B9:
        if (x23 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        AssetBundleNames.GetMysekaiPhenomenaThumbnail(/* … */);
        if (x8 == 0) goto B7;

    B26:
        CallIndirect(x9);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B7:
        UnresolvedCall();
    }

    public bool get_Interactable()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MasterMysekaiPhenomena get_MasterPhenomena()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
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
