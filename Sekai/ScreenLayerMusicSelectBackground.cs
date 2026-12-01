// Sekai.ScreenLayerMusicSelectBackground
namespace Sekai;

class ScreenLayerMusicSelectBackground
{
    public ScreenLayerMusicSelectBackground()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public void ChangeDifficulty(MusicDifficulty difficultyType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B12:
        MusicUtility.GetDifficultyString(/* … */);
        if (w9 == 0) goto B17;

    B13:
        ColorUtility.GetDifficultyColor(/* … */);
        if (x0 != 0) goto B7;
        goto B9;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B16:
        UnresolvedCall();
        MusicUtility.GetDifficultyString(/* … */);
        if (w9 != 0) goto B13;

    B17:
        UnresolvedCall();
        ColorUtility.GetDifficultyColor(/* … */);
        if (x0 == 0) goto B9;

    B7:
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    public void ChangeJacket(MasterMusicAllModel masterMusicAll)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsBlurMusicJacket.Change);

    B5:
        UnresolvedCall();
    }

    public void HideDifficulty()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void HideJacket()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B3:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 != 0) goto B11;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B9:
        UnresolvedCall();

    B10:

    B11:
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnChangeUILayer(MenuScreenType screenType)
    {
        return;
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B3:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B9:
        UnresolvedCall();

    B10:
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsBlurMusicJacket.Release);

    B5:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsBlurMusicJacket.Initialize);

    B5:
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

    public void ShowDifficulty()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void ShowJacket()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

}
