// Sekai.ScreenLayerMysekaiMysekaiCutScene
namespace Sekai;

class ScreenLayerMysekaiMysekaiCutScene
{
    public ScreenLayerMysekaiMysekaiCutScene()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public UniTask FadeIn(CancellationToken cancellationToken, bool forceFadeFrom0Value = false, float duration = 0.5, Color color)
    {
        // Async MoveNext: 1040 bytes, 58 blocks, 19 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOColor x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x2
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x2
        // Async call: Sekai.UI.CustomImage.set_Alpha x1
        // Generated implementations: 2, 1052 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask FadeOut(CancellationToken cancellationToken, bool forceFadeFrom1Value = false, float duration = 0.5, Color color)
    {
        // Async MoveNext: 844 bytes, 47 blocks, 17 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: Sekai.UI.CustomImage.set_Alpha x1
        // Generated implementations: 2, 856 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool GetIsShowAllText()
    {
        return Result();
    }

    public void HideUI()
    {
        if (x0 == 0) goto B4;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.ScreenLayerMysekaiMysekaiCutScene.SetUIActive);

    B4:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnClickScreenShotButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B6:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B8:
        if (w8 == 0) goto B18;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.LogUtility.LogError);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B15:
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        TailCall(Sekai.MysekaiScreenShotUtility.OnClickScreenShotButton);

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B20:
        UnresolvedCall();
    }

    public void OnCutSceneEndAsync()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        ScreenLayerMysekaiMysekaiCutScene.HideUI(/* … */);
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
        ScreenLayerMysekaiMysekaiCutScene.HideUI(/* … */);
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(DG.Tweening.DOTween.Kill);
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
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 2, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B4:
        UnresolvedCall();
    }

    private void OnNextButtonAction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.CutSceneNextSituationEventData>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B4:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        ScreenLayer.OnScreenStart(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        TalkWindow.SetText(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.TalkWindow.SetLabel);

    B5:
        UnresolvedCall();
    }

    private void OnSkip(Action onSkip)
    {
        if (x1 == 0) goto B2;
        ScreenLayerMysekaiMysekaiCutScene.HideUI(/* … */);
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public void ResetText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.TalkWindow.SetText);

    B4:
        UnresolvedCall();
    }

    private void ResetTexts()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        TalkWindow.SetText(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.TalkWindow.SetLabel);

    B5:
        UnresolvedCall();
    }

    public void SetAlpha(float value, Color color)
    {
        // fcmp s0, s5
        if (ArmCondition.PL) goto B2;

    B2:
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomImage.set_Alpha);

    B5:
        UnresolvedCall();
    }

    public void SetIsShowAllText(bool show)
    {
        return;
    }

    public void SetTalkWindowAlpha(float value)
    {
        if (x0 == 0) goto B5;
        // fcmp s0, s1
        // fcmp s0, #0.0
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

    private void SetUIActive(bool active)
    {
        // Generated implementations: 2, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DG.Tweening.DOTween.Kill(/* … */);
        // cmp w19, #0
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B8:
        UnresolvedCall();
    }

    public void SetupSkipEvent(Action onSkip)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B4:
        UnresolvedCall();
    }

    public void ShowLabel(string label)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.TalkWindow.SetLabel);

    B5:
        UnresolvedCall();
    }

    private void ShowSkipConfirmDialog(Action onSkip)
    {
        // Generated implementations: 1, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public void ShowText(string text, int showCount)
    {
        if (x1 == 0) goto B3;
        System.String.Substring(/* … */);
        if (x19 == 0) goto B3;
        TailCall(Sekai.TalkWindow.SetText);

    B3:
        UnresolvedCall();
    }

    public void ShowUI()
    {
        if (x0 == 0) goto B4;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.ScreenLayerMysekaiMysekaiCutScene.SetUIActive);

    B4:
        UnresolvedCall();
    }

    public GameObject get_GameObject()
    {
        TailCall(UnityEngine.Component.get_gameObject);
    }

}
