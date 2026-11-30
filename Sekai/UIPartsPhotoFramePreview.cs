// Sekai.UIPartsPhotoFramePreview
namespace Sekai;

class UIPartsPhotoFramePreview
{
    public UIPartsPhotoFramePreview()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void HideFrame()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void RefreshFrame(int frameId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterMysekaiPhotoFilm(/* … */);
        if (x0 == 0) goto B15;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMysekaiPhotoFramePreview(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B23;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B9:
        if (w8 == 0) goto B31;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B15:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B17:
        if (w8 == 0) goto B27;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        return;

    B23:
        if (x0 == 0) goto B33;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B33:
        UnresolvedCall();
    }

    public void Setup(Texture2D photoTexture, int frameId)
    {
        UIPartsPhotoFramePreview.SetupPhoto(/* … */);
        TailCall(Sekai.UIPartsPhotoFramePreview.RefreshFrame);
    }

    private void SetupPhoto(Texture2D photoTexture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w8 == 0) goto B10;
        if (x0 == 0) goto B15;
        _ = UI.UITextureLoader.RawImage;
        if (x0 == 0) goto B15;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B15;
        _ = UI.UITextureLoader.RawImage;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B10:
        if (x0 == 0) goto B15;
        _ = UI.UITextureLoader.RawImage;
        if (x0 == 0) goto B15;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B15;
        _ = UI.UITextureLoader.RawImage;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B15:
        UnresolvedCall();
    }

    public void Show()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void ShowFrame()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

}
