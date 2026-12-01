// Sekai.LiveArchiveShopResultSubWindowDialog
namespace Sekai;

class LiveArchiveShopResultSubWindowDialog
{
    public LiveArchiveShopResultSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    private void OnClick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        System.String.Replace(/* … */);
        if (x19 == 0) goto B7;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Setup);

    B7:
        UnresolvedCall();
    }

    public void Setup(LiveArchiveShopListItemViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x20 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (w9 == 0) goto B17;
        if (x8 == 0) goto B16;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        AssetBundleNames.GetPaidVirtualLiveThumbnail(/* … */);
        if (x8 == 0) goto B16;
        if (w9 == 0) goto B17;
        if (x8 == 0) goto B16;
        if (x21 == 0) goto B16;
        UI.UITextureLoader.Load(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B15;
        return;

    B15:
        TailCall(Sekai.DialogBase.Open);

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

}
