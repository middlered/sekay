// Sekai.Mysekai.ScreenLayerMysekaiDelivery
namespace Sekai.Mysekai;

class ScreenLayerMysekaiDelivery
{
    public ScreenLayerMysekaiDelivery()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 != 0) goto B7;
        UnresolvedCall();
        CallConstructor<Mysekai.ScreenLayerMysekaiDeliveryPresenter>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;

    B7:
        Mysekai.ScreenLayerMysekaiDeliveryPresenter.Setup(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B5:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiDeliveryPresenter.Dispose);

    B5:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        return;
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public void RegisterDeliveryEndAction(Action action)
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiDeliveryPresenter.RegisterDeliveryEndAction);

    B6:
        UnresolvedCall();
    }

    public void RegisterDeliveryStartAction(Action<int> action)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiDeliveryPresenter.RegisterDeliveryStartAction);

    B5:
        UnresolvedCall();
    }

    public void RemoveAllAndAddInformationListener(Action action)
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiDeliveryPresenter.RemoveAllAndAddInformationListener);

    B6:
        UnresolvedCall();
    }

}
