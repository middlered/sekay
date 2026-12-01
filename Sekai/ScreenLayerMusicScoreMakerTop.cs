// Sekai.ScreenLayerMusicScoreMakerTop
namespace Sekai;

class ScreenLayerMusicScoreMakerTop
{
    public ScreenLayerMusicScoreMakerTop()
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
        ScreenLayerMusicScoreMakerTopPresenter.Setup(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B4:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        if (x8 == 0) goto B3;
        if (x20 == 0) goto B4;
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);

    B3:
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if (x8 == 0) goto B3;
        if (x20 == 0) goto B4;
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);

    B3:
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.ScreenManager.AddScreen);

    B12:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp w9, #1
        if (ArmCondition.EQ) goto B8;
        if (w8 == 0) goto B11;

    B6:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B12;
        goto B17;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;

    B12:
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #4
        if (ArmCondition.NE) goto B14;
        return;

    B14:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        TailCall(Sekai.ScreenLayerMusicScoreMakerTopView.PlayCellPhoneSlideUp);

    B17:
        UnresolvedCall();
    }

    protected override void PlayExitAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B6:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #4
        if (ArmCondition.NE) goto B11;
        if (x20 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.ContinueWith(/* … */);
        return;

    B11:
        // cmn w8, #3
        if (ArmCondition.HS) goto B13;
        TailCall(Sekai.ScreenLayer.ExitAnimationDone);

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    private UniTask PlayIntoMusicScoreMakerTransitionAsync()
    {
        // Async MoveNext: 1300 bytes, 75 blocks, 31 conditional branches.
        // Async call: Sekai.ScreenLayer.ExitAnimationDone x1
        // Async call: Sekai.ScreenLayerLive2DCharacter.FadeInScreen x1
        // Async call: Sekai.ScreenLayerLive2DCharacter.FadeOutScreen x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Generated implementations: 2, 1312 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void PlayStartAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B6:
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #4
        if (ArmCondition.NE) goto B11;
        if (x20 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.ContinueWith(/* … */);
        return;

    B11:
        if (x20 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        ScreenLayer.StartAnimationDone(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

}
