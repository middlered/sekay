// Sekai.CommonButtonContent
namespace Sekai;

class CommonButtonContent
{
    public CommonButtonContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ResisterEvent()
    {
        // Generated implementations: 3, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    private void SetEnableChangeVocalButton(bool enableChangeVocal)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    public void Setup(CommonButtonContent.EnableButtonInfo enableButtonInfo)
    {
        CommonButtonContent.ResisterEvent(/* … */);
        TailCall(Sekai.CommonButtonContent.SetupButton);
    }

    private void SetupButton(CommonButtonContent.EnableButtonInfo enableButtonInfo)
    {
        if (x1 == 0) goto B6;
        if (x0 == 0) goto B6;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B6:
        UnresolvedCall();
    }

    public void SetupEmpty()
    {
        if (x0 == 0) goto B3;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

}
