// Sekai.MusicShopResultSubWindowDialog
namespace Sekai;

class MusicShopResultSubWindowDialog
{
    public MusicShopResultSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    private void OnClick()
    {
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x19 == 0) goto B2;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Setup);

    B2:
        UnresolvedCall();
    }

    public void Setup(string musicTitle, Texture2D image)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        if (x0 == 0) goto B7;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B7:
        UnresolvedCall();
    }

}
