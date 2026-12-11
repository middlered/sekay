// Sekai.GachaMemorialAnimationPreviewDialog
namespace Sekai;

class GachaMemorialAnimationPreviewDialog
{
    public GachaMemorialAnimationPreviewDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CardIllustZoomAnimator>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.DialogBase..ctor);
    }

    private void ApplyMovieDisplaySize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        // cmp x8, x1
        if (ArmCondition.NE) goto B14;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B11;
        // fcmp s1, #0.0
        if (ArmCondition.LS) goto B11;
        // fcmp s2, #0.0
        if (ArmCondition.LS) goto B11;
        // fcmp s3, #0.0
        if (ArmCondition.LS) goto B11;
        if (w8 == 0) goto B12;

    B11:
        return;

    B12:
        TailCall(UnityEngine.Transform.set_localScale);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DialogBase.Awake(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B4:
        if (w8 == 0) goto B13;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B6:
        if (w9 == 0) goto B16;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B8:
        TailCall(Sekai.GachaMemorialAnimationPreviewDialog.CreateBackgroundEffect);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B10:
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B20;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (w8 != 0) goto B5;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B14:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B20;
        UIPartsZoomButton.SetOnClick(/* … */);
        if (w9 != 0) goto B7;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B17:
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B20;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        GachaMemorialAnimationPreviewDialog.SetZoomOutButtonRaycast(/* … */);
        TailCall(Sekai.GachaMemorialAnimationPreviewDialog.CreateBackgroundEffect);

    B20:
        UnresolvedCall();
    }

    protected override void CloseAnimation()
    {
        // Generated implementations: 1, 292 bytes total.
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
        Extensions.CancellationTokenSourceExtensions.SafeCancel(/* … */);
        if (x0 == 0) goto B24;
        CardIllustZoomAnimator.KillFrontAlpha(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B5:
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);

    B6:
        GachaMemorialAnimationPreviewDialog.SetZoomOutButtonRaycast(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B15;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;
        goto B6;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B14:
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);

    B15:
        GachaMemorialAnimationPreviewDialog.FadeHeader(/* … */);
        GachaMemorialAnimationPreviewDialog.FadeBackground(/* … */);
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;

    B17:
        return;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B19:
        if (x8 == 0) goto B24;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x19 == 0) goto B24;
        ColorFader.Play(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    private void CreateBackgroundEffect()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B10;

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
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B11;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B12;

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B10:
        return;

    B11:
        if (w8 != 0) goto B9;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B13:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B16;
        Coffee.UIExtensions.UIParticle.RefreshParticles(/* … */);
        TailCall(Sekai.GachaMemorialAnimationPreviewDialog.FillBackgroundEffectParticles);

    B16:
        UnresolvedCall();
    }

    private UniTask DisposeMovieAndDestroyAsync()
    {
        // Async MoveNext: 1472 bytes, 98 blocks, 40 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.DialogBase.Destroy x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.LoopMoviePlayer.Deactivate x1
        // Async call: Sekai.LoopMoviePlayer.DisposeAsync x1
        // Async call: Sekai.LoopMoviePlayer.get_CurrentLoadStatus x1
        // Generated implementations: 2, 1484 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void FadeBackground(float backgroundAlpha, float effectAlpha, Ease ease)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B7:
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B8:
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B10:
        return;
    }

    private void FadeHeader(float targetAlpha)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);
    }

    private void FadeZoomButton(bool isShow)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        // cmp w19, #0
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if (w19 == 0) goto B8;
        TailCall(DG.Tweening.TweenSettingsExtensions.SetDelay<object>);

    B8:
        return;
    }

    private static void FillBackgroundEffectParticles(GameObject effect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B6:
        if (x0 == 0) goto B13;
        _ = UnityEngine.ParticleSystem.main;
        _ = UnityEngine.ParticleSystem.MainModule.startLifetime;
        _ = UnityEngine.ParticleSystem.MinMaxCurve.constantMax;
        // fcmp s8, s0
        // cmp w20, w8
        if (ArmCondition.LT) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        if (x20 == 0) goto B13;
        UnityEngine.ParticleSystem.Simulate(/* … */);
        UnityEngine.ParticleSystem.Play(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B10;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private float GetBackgroundEffectBaseScale()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        _ = UnityEngine.UI.Graphic.canvas;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x19 == 0) goto B14;
        _ = UnityEngine.Canvas.rootCanvas;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.localScale;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        // fcmp s0, s2
        // fcmp s1, s0
        if (ArmCondition.MI) goto B5;
        return Result();

    B14:
        UnresolvedCall();
    }

    private CanvasGroup GetOrAddWindowCanvasGroup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:

    B4:
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Equality(/* … */);
        if (w8 == 0) goto B4;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        return Result();

    B16:
        UnresolvedCall();
    }

    protected override void InitializeAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        GachaMemorialAnimationPreviewDialog.ResetZoomState(/* … */);
        GachaMemorialAnimationPreviewDialog.GetOrAddWindowCanvasGroup(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;

    B4:
        if (w8 == 0) goto B17;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B6:
        if (w9 == 0) goto B23;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;

    B8:
        if (w9 == 0) goto B26;

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B27;

    B10:
        if (w9 == 0) goto B29;

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B12:
        if (x0 == 0) goto B31;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B15:
        if (x0 == 0) goto B31;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (w8 != 0) goto B5;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B18:
        if (x0 == 0) goto B31;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x0 == 0) goto B31;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w9 != 0) goto B7;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B24:
        if (x0 == 0) goto B31;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (w9 != 0) goto B9;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B27:
        if (x0 == 0) goto B31;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (w9 != 0) goto B11;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B30:
        return;

    B31:
        UnresolvedCall();
    }

    private bool IsZoomOutAcceptable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        // cmp w8, #2
        return Result();
    }

    private void OnClickZoomIn()
    {
        // Generated implementations: 1, 208 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        GachaMemorialAnimationPreviewDialog.SetFrontBlocksRaycasts(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        goto B14;

    B9:
        return;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B12:
        if (x0 == 0) goto B16;
        UnityEngine.UI.Selectable.set_interactable(/* … */);

    B14:
        GachaMemorialAnimationPreviewDialog.SetZoomOutButtonRaycast(/* … */);
        GachaMemorialAnimationPreviewDialog.FadeZoomButton(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        if (x20 == 0) goto B16;
        CardIllustZoomAnimator.TweenFrontAlpha(/* … */);
        TailCall(Sekai.CardIllustZoomAnimator.TweenMemorialMovie);

    B16:
        UnresolvedCall();
    }

    private void OnClickZoomOut()
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.HI) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B13;

    B8:
        return;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B11:
        if (x0 == 0) goto B15;
        UnityEngine.UI.Selectable.set_interactable(/* … */);

    B13:
        GachaMemorialAnimationPreviewDialog.FadeZoomButton(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        if (x20 == 0) goto B15;
        CardIllustZoomAnimator.TweenFrontAlpha(/* … */);
        TailCall(Sekai.CardIllustZoomAnimator.TweenMemorialMovie);

    B15:
        UnresolvedCall();
    }

    protected override void OnCloseExternal()
    {
        if (w8 == 0) goto B2;
        TailCall(Sekai.GachaMemorialAnimationPreviewDialog.OnClickZoomOut);

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        TailJumpIndirect(x2);
    }

    private void OnDestroy()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.AssetManager.Dispose);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnFinishOpenAnimation()
    {
        TailCall(Sekai.DialogBase.OnFinishOpenAnimation);
    }

    protected override void OnHardwareBackKeyProcess()
    {
        if (w8 == 0) goto B2;
        TailCall(Sekai.GachaMemorialAnimationPreviewDialog.OnClickZoomOut);

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        TailJumpIndirect(x2);
    }

    protected override void OpenAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        GachaMemorialAnimationPreviewDialog.GetOrAddWindowCanvasGroup(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B4:
        CallIndirect(x9);
        goto B7;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B4;

    B6:
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);

    B7:
        GachaMemorialAnimationPreviewDialog.FadeHeader(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B13;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B11:
        GachaMemorialAnimationPreviewDialog.GetBackgroundEffectBaseScale(/* … */);
        if (x20 == 0) goto B22;
        Coffee.UIExtensions.UIParticle.set_scale(/* … */);

    B13:
        GachaMemorialAnimationPreviewDialog.FadeBackground(/* … */);
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B15:
        if (x8 == 0) goto B22;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x19 == 0) goto B22;
        TailCall(Sekai.ColorFader.Play);

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    private UniTask PlayAsync(int cardId, CancellationToken ct)
    {
        // Async MoveNext: 5232 bytes, 326 blocks, 126 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.AssetManager.Dispose x1
        // Async call: Sekai.CardMemorialMovieDataCreator..ctor x1
        // Async call: Sekai.CardMemorialMovieDataCreator.Create x1
        // Async call: Sekai.CardMemorialUtility.TryLoadLoopStartFrameAsync x1
        // Async call: Sekai.GachaMemorialAnimationPreviewDialog.ApplyMovieDisplaySize x2
        // Async call: Sekai.LoopMoviePlayer..ctor x1
        // Async call: Sekai.LoopMoviePlayer.FadeIn x1
        // Async call: Sekai.LoopMoviePlayer.Load x1
        // Async call: Sekai.LoopMoviePlayer.PauseAtFrameAsync x1
        // Async call: Sekai.LoopMoviePlayer.ResumePausedPlaybackAsync x1
        // Async call: Sekai.LoopMoviePlayer.SetupRenderTexture x1
        // Async call: Sekai.LoopMoviePlayer.get_CurrentLoadStatus x1
        // Async call: Sekai.MasterDataManager.GetMasterCard x1
        // Async call: Sekai.UIPartsCardIllustMemorialAnimation.Activate x1
        // Async call: Sekai.UIPartsCardIllustMemorialAnimation.RefreshRenderLayout x1
        // Async call: Sekai.UIPartsCardIllustMemorialAnimation.Setup x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Format x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x3
        // Async call: UnityEngine.Object.op_Equality x2
        // Generated implementations: 3, 5252 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ReleaseBackgroundEffectAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.AssetManager.Dispose);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void RequestClose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailJumpIndirect(x2);
    }

    private void ResetZoomState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        GachaMemorialAnimationPreviewDialog.SetZoomOutButtonRaycast(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B10;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B8:
        if (x0 == 0) goto B16;
        UnityEngine.UI.Selectable.set_interactable(/* … */);

    B10:
        GachaMemorialAnimationPreviewDialog.SetFrontBlocksRaycasts(/* … */);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B12:
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void SetFrontAlpha(float alpha)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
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

    private void SetFrontBlocksRaycasts(bool blocksRaycasts)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B3:
        if (w8 == 0) goto B11;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B5:
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B9:
        if (x0 == 0) goto B13;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void SetZoomOutButtonInteractable(bool interactable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B8:
        UnresolvedCall();
    }

    private void SetZoomOutButtonRaycast(bool isEnabled)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x8 == 0) goto B14;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B9:
        return;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B11:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        TailJumpIndirect(x3);

    B14:
        UnresolvedCall();
    }

    public void Setup(int cardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B14;
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        UnresolvedCall();
        _ = UnityEngine.MonoBehaviour.destroyCancellationToken;
        if (x21 == 0) goto B29;
        if (w8 == 0) goto B30;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        System.Threading.CancellationTokenSource.CreateLinkedTokenSource(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B29;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        goto B22;

    B14:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B16:
        if (w8 == 0) goto B25;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 == 0) goto B27;
        CP.LogUtility.LogError(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        CallIndirect(x9);

    B22:
        return;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B27:
        UnresolvedCall();
        CP.LogUtility.LogError(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
    }

}
