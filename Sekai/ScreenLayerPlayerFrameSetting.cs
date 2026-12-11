// Sekai.ScreenLayerPlayerFrameSetting
namespace Sekai;

class ScreenLayerPlayerFrameSetting
{
    public ScreenLayerPlayerFrameSetting()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        ScreenLayerPlayerFrameSettingPresenter.Setup(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B4:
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
        TailCall(Sekai.ScreenLayerPlayerFrameSettingPresenter.Dispose);

    B5:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if (x19 == 0) goto B6;
        if (x8 == 0) goto B6;
        ScreenLayerPlayerFrameSettingView.ShouldPlayMemorialMovie(/* … */);
        if (w0 == 0) goto B5;
        TailCall(Sekai.ScreenLayerPlayerFrameSettingView.PlayMemorialMovie);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);

    B5:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        // Generated implementations: 1, 136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B8;
        if (x21 != 0) goto B12;
        goto B9;

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask WillExitAsync()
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

}
