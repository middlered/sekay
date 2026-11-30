// Sekai.StoreAccountSigninButtonView
namespace Sekai;

class StoreAccountSigninButtonView
{
    public StoreAccountSigninButtonView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetPosition(Vector2 position)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.set_localPosition);

    B2:
        UnresolvedCall();
    }

    public void Setup(StoreAccountLinkagePlatformType platformType, bool shouldShowSigninButton, Action onClickLink, Action onClickUnlink)
    {
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        // cmp w21, #0
        AtlasImage.set_SpriteName(/* … */);
        StoreAccountSigninButtonView.SetupUnlinkButtonText(/* … */);
        if (x0 == 0) goto B6;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B6:
        UnresolvedCall();
    }

    private void SetupLinkButtonImage(StoreAccountLinkagePlatformType accountLinkagePlatform)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        // cmp w19, #0
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B4:
        UnresolvedCall();
    }

    private void SetupUnlinkButtonText(StoreAccountLinkagePlatformType accountLinkagePlatform)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #0
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B6;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B6:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void UpdateButtonDisplay(bool shouldShowSigninButton)
    {
        if (x0 == 0) goto B3;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B3:
        UnresolvedCall();
    }

}
