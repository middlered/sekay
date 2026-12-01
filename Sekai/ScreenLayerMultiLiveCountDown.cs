// Sekai.ScreenLayerMultiLiveCountDown
namespace Sekai;

class ScreenLayerMultiLiveCountDown
{
    public ScreenLayerMultiLiveCountDown()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private IEnumerator ExecuteFallbackCountDown()
    {
        // Generated implementations: 6, 340 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    protected override void OnExitScene()
    {
        if (x1 == 0) goto B3;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        TailCall(Unresolved);

    B3:
        return;
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B9;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B9:
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        return;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerHeader.ShowBackUIScreen);

    B8:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if (x1 == 0) goto B3;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        TailCall(Unresolved);

    B3:
        return;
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
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerHeader.HideBackUIScreen);

    B8:
        UnresolvedCall();
    }

    public void OnUpdateCountDownTimer(int sec)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        // cmp w1, #1
        if (ArmCondition.LT) goto B0;
        if ((w8 & (1UL << 0)) == 0) goto B0;
        _ = UnityEngine.Time.realtimeSinceStartup;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        // fcmp s1, s0
        goto B10;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        UnresolvedCall();

    B10:

    B0:
        TailCall(Sekai.ScreenLayerMultiLiveCountDown.SetTimeDisplay);
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void PlayGaugeAnim(float sec)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.MathUtility.ClampMin(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFillAmount(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);
    }

    private void SetGauge(float sec)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Image.set_fillAmount);

    B5:
        UnresolvedCall();
    }

    private void SetTimeDisplay(int sec, bool playAnim)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B28;
        UnityEngine.UI.Image.set_fillAmount(/* … */);
        if (w21 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        CP.MathUtility.ClampMin(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFillAmount(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);

    B7:
        // cmp w20, #5
        if (ArmCondition.GT) goto B15;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x21 == 0) goto B28;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B28;
        UI.CustomTextMesh.SetText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        SoundManager.PlaySEOneShot(/* … */);
        // cmp w8, #0
        if (ArmCondition.GT) goto B27;
        goto B20;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x21 == 0) goto B28;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B28;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w8, #0
        if (ArmCondition.GT) goto B27;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x20 == 0) goto B28;
        CallIndirect(x9);
        CP.SystemUtility.SafeCallback(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        ScreenManager.RemoveScreen(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();
    }

    public void Setup(int initializeSec)
    {
        TailCall(Sekai.ScreenLayerMultiLiveCountDown.SetTimeDisplay);
    }

    public void StartCountdown()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.MathUtility.ClampMin(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFillAmount(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);
    }

    public void StartCountdown(int initializeSec, Action onFinished, bool enableFallback = false)
    {
        UnresolvedCall();
        ScreenLayerMultiLiveCountDown.SetTimeDisplay(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CP.MathUtility.ClampMin(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFillAmount(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if (x1 == 0) goto B6;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B6:
        if (w20 == 0) goto B9;
        _ = ClientConfig.MultiLive.EnabledCountDownFallbackTimer;
        if (w0 == 0) goto B9;
        _ = ClientConfig.MultiLive.CountDownFallbackTimerMarginSec;
        // fcmp s0, #0.0

    B9:
        return;
    }

    private void StopFallbackCountDown()
    {
        if (x1 == 0) goto B2;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        TailCall(Unresolved);

    B2:
        return;
    }

    public bool get_FinishedCountDown()
    {
        return Result();
    }

}
