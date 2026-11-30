// Sekai.ScreenLayerSupportContacTitletView
namespace Sekai;

class ScreenLayerSupportContacTitletView
{
    public ScreenLayerSupportContacTitletView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(SupportContactForm.Type type, Action<string, string> onReadySendMail)
    {
        // Generated implementations: 1, 152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        SupportContactForm.Initialize(/* … */);
        if (x0 == 0) goto B12;
        LoadingBackgroundViewBase.Setup(/* … */);
        if (w8 == 0) goto B7;
        if (x20 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B11:
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B12:
        UnresolvedCall();
    }

}
