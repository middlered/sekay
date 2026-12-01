// Sekai.ScreenLayerMysekaiSecretShop
namespace Sekai;

class ScreenLayerMysekaiSecretShop
{
    public ScreenLayerMysekaiSecretShop()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void BootProcess()
    {
        if (x0 == 0) goto B2;
        Mysekai.MysekaiSecretShopPresenter.Setup(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B2:
        UnresolvedCall();
        goto B12;
        // cmp w1, #1
        if (ArmCondition.NE) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B11:
        UnresolvedCall();
        UnresolvedCall();

    B12:

    B13:
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiUtility.SetMysekaiCommonEnable(/* … */);
        Mysekai.MysekaiUtility.ConvertActionButtonTypeToStatusIconType(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B13;
        if (x9 == 0) goto B15;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B15:
        UnresolvedCall();
        goto B16;

    B11:

    B16:
        CallIndirect(x9);
        TailCall(Sekai.ScreenLayerMysekaiSecretShop.BootProcess);

    B13:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        Mysekai.MysekaiSecretShopPresenter.PlayCloseAnimationAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B4:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        Mysekai.MysekaiSecretShopPresenter.Dispose(/* … */);
        if (w8 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiUtility.SetMysekaiCommonEnable);

    B5:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.SetMysekaiCommonEnable);

    B6:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if (x0 == 0) goto B3;
        Mysekai.MysekaiSecretShopPresenter.RefreshItemListView(/* … */);
        if (x0 == 0) goto B3;
        Mysekai.MysekaiSecretShopPresenter.StartupProcessAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B3:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

}
