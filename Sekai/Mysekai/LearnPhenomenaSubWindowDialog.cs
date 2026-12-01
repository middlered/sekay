// Sekai.Mysekai.LearnPhenomenaSubWindowDialog
namespace Sekai.Mysekai;

class LearnPhenomenaSubWindowDialog
{
    public LearnPhenomenaSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    private void OnClick()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Setup);

    B5:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B5:
        UnresolvedCall();
    }

    public void Setup(string balloonText, Texture image)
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
        if (x0 == 0) goto B13;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        if (x19 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B7:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        WordingManager.GetFormat(/* … */);
        if (x21 == 0) goto B13;
        CallIndirect(x9);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

}
