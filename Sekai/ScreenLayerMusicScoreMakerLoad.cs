// Sekai.ScreenLayerMusicScoreMakerLoad
namespace Sekai;

class ScreenLayerMusicScoreMakerLoad
{
    public ScreenLayerMusicScoreMakerLoad()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerMusicScoreMakerLoadPresenter.Dispose);

    B2:
        return;
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayerMusicScoreMakerLoadPresenter>(/* … */);
        UnresolvedCall();
        ScreenLayer.ScreenBootDone(/* … */);
        return;
        // cmp w1, #1
        if (ArmCondition.NE) goto B13;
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
        ScreenLayer.ScreenBootDone(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.ScreenManager.ForceBackUIScreen);

    B11:
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerMusicScoreMakerLoadPresenter.Dispose);

    B2:
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerMusicScoreMakerLoadPresenter.Dispose);

    B2:
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if (x0 == 0) goto B6;
        ScreenLayerMusicScoreMakerLoadPresenter.SetOnBackUIScreenOverride(/* … */);
        if (x0 == 0) goto B6;
        ScreenLayerMusicScoreMakerLoadPresenter.SetupCategoryTab(/* … */);
        _ = UnityEngine.MonoBehaviour.destroyCancellationToken;
        if (x19 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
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
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

}
