// Sekai.UIPartsPhotoEffectThumbnail
namespace Sekai;

class UIPartsPhotoEffectThumbnail
{
    public UIPartsPhotoEffectThumbnail()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnSelected()
    {
        if (x8 == 0) goto B4;
        if (x9 == 0) goto B3;
        CallIndirect(x8);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void Setup(UIPartsPhotoEffectThumbnail.ViewData viewData)
    {
        UnresolvedCall();
        UIPartsPhotoEffectThumbnail.SetupThumbnail(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B5:
        UnresolvedCall();
    }

    private void SetupSelected()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    private void SetupSelectedButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    private void SetupThumbnail()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterMysekaiPhotoEffect(/* … */);
        if (x0 == 0) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetMysekaiPhotoEffectThumbnailName(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B8:
        return;

    B9:
        if (x0 == 0) goto B11;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B11:
        UnresolvedCall();
    }

}
