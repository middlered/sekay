// Sekai.ScreenLayerSupportContact
namespace Sekai;

class ScreenLayerSupportContact
{
    public ScreenLayerSupportContact()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.GetBootData<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        ScreenLayer.ScreenBootDone(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        HeaderUtility.HideMenuButton(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerSupportContactPresenter.Setup);

    B2:
        UnresolvedCall();
    }

}
