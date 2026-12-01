// Sekai.UI.SiteEnvironmentSelectCell
namespace Sekai.UI;

class SiteEnvironmentSelectCell
{
    public SiteEnvironmentSelectCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void SetSelected(bool isSelected)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetSelected(int phenomenaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        _ = Mysekai.UIPartsSiteEnvironmentThumbnail.MasterPhenomena;
        if (x0 == 0) goto B9;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w9 & (1UL << 0)) == 0) goto B10;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B12;
        // cmp w8, w19
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B10:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B7;
        goto B6;

    B12:
        UnresolvedCall();
    }

    public void Setup(UIPartsSiteEnvironmentThumbnail.ThumbnailData thumbnailData, Action onClick, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail.Setup);

    B5:
        UnresolvedCall();
    }

}
