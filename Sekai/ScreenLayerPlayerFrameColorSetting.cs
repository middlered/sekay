// Sekai.ScreenLayerPlayerFrameColorSetting
namespace Sekai;

class ScreenLayerPlayerFrameColorSetting
{
    public ScreenLayerPlayerFrameColorSetting()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private UniTask ExitDoneAsync()
    {
        // Async MoveNext: 1460 bytes, 86 blocks, 35 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.ScreenLayer.ScreenWillExitDone x1
        // Generated implementations: 2, 1472 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B16;

    B5:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogError);

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        goto B8;

    B16:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        ScreenLayerPlayerFrameColorSettingPresenter.Setup(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B18:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        if (x8 == 0) goto B2;
        ScreenLayerPlayerFrameColorSettingPresenter.Dispose(/* … */);

    B2:
        TailCall(Unresolved);
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if (x8 == 0) goto B2;
        ScreenLayerPlayerFrameColorSettingPresenter.Dispose(/* … */);

    B2:
        TailCall(Unresolved);
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if (x19 == 0) goto B6;
        if (x8 == 0) goto B6;
        ScreenLayerPlayerFrameColorSettingView.ShouldPlayMemorialMovie(/* … */);
        if (w0 == 0) goto B5;
        TailCall(Sekai.ScreenLayerPlayerFrameColorSettingView.PlayMemorialMovie);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        // Generated implementations: 3, 552 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayer.ScreenWillExitDone(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScreenLayerPlayerFrameColorSettingPresenter.OnWillExit);

    B4:
        return;
    }

}
