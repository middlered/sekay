// Sekai.Mysekai.ScreenLayerMysekaiSketch
namespace Sekai.Mysekai;

class ScreenLayerMysekaiSketch
{
    public ScreenLayerMysekaiSketch()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void BootProcess(ScreenLayer.BootArgBase _)
    {
        if (x0 == 0) goto B2;
        Mysekai.ScreenLayerMysekaiSketchView.LoadSketchLogoImage(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B2:
        UnresolvedCall();
    }

    private void OnBackKey()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArgBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        Mysekai.ScreenLayerMysekaiSketchView.LoadSketchLogoImage(/* … */);
        ScreenLayer.ScreenBootDone(/* … */);
        if (w8 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiUtility.HideMysekaiMultiplayUI);

    B5:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.HideMysekaiMultiplayUI);

    B6:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiSketchPresenter.Dispose);

    B5:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        Mysekai.ScreenLayerMysekaiSketchPresenter.Dispose(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B25;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;

    B6:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B10;
        // cmp x9, x1
        if (ArmCondition.NE) goto B9;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B11;

    B9:
        UnresolvedCall();

    B10:

    B11:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B25;
        Mysekai.ScreenLayerMysekaiSketchPresenter.Setup(/* … */);
        Mysekai.SketchUtility.HasSketchAbleFixtureAtCurrentSite(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        Mysekai.SketchUtility.ShowBluePrintEmptyDialogIfNeed(/* … */);
        goto B22;

    B14:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w8 == 0) goto B20;

    B17:
        WordingManager.Get(/* … */);
        if (x20 != 0) goto B21;
        goto B25;

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B20:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B25;

    B21:
        Mysekai.ScreenLayerMysekaiSketchView.OpenSketchResultSubWindowDialog(/* … */);

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        if (x0 == 0) goto B25;
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.ChangeSubState);

    B25:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayer.ScreenWillExitDone(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B9;
        // cmp x9, x1
        if (ArmCondition.NE) goto B8;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B10;

    B8:
        UnresolvedCall();

    B9:

    B10:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        Mysekai.GameStateManager.ChangeState(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x0 == 0) goto B18;
        Mysekai.PlayerAvatarPresenter.ChangeState(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x0 == 0) goto B18;
        Mysekai.PlayerAvatarPresenter.ChangeSubState(/* … */);
        if (w8 == 0) goto B17;
        TailCall(Sekai.Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI);

    B17:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI);

    B18:
        UnresolvedCall();
    }

    private void Update()
    {
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.ActionButton.SelectFixtureHeadUpDisplayPresenter.Update);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

}
