// Sekai.ScreenLayerMysekaiHarvestSummary
namespace Sekai;

class ScreenLayerMysekaiHarvestSummary
{
    public ScreenLayerMysekaiHarvestSummary()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;
        // cmp x8, x1
        if (ArmCondition.NE) goto B8;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        ScreenLayer.ScreenBootDone(/* … */);
        TailCall(Sekai.ScreenLayerMysekaiHarvestSummary.Initialize);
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
        return;
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public void Play(int rankExpCount, int eventId, int eventPointCount, int badgeCount)
    {
        // Generated implementations: 1, 156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        if (x23 == 0) goto B12;
        CallIndirect(x9);
        ScreenLayerMysekaiHarvestSummary.SetupEventPoint(/* … */);
        ScreenLayerMysekaiHarvestSummary.SetupEventBadge(/* … */);
        ScreenLayerMysekaiHarvestSummary.Initialize(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        // cmp x9, x8
        if (x0 == 0) goto B7;

    B6:
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions46.DOAnchorPosY(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        DG.Tweening.ShortcutExtensions46.DOAnchorPosY(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        return;

    B10:
        if (x0 != 0) goto B6;
        goto B7;

    B12:
        UnresolvedCall();
    }

    private void SetupEventBadge(int eventId, int badge)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B11;
        // cmp w21, #0
        if (ArmCondition.GT) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B11;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterEvent(/* … */);
        Utility.EventItemUtility.GetMasterEventItem(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.EventUtility.GetIconTextureLoader);

    B15:
        // cmp w21, #0
        if (ArmCondition.LE) goto B9;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B11;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterEvent(/* … */);
        Utility.EventItemUtility.GetMasterEventItem(/* … */);
        if (x0 == 0) goto B8;
        EventUtility.GetIconTextureLoader(/* … */);

    B8:
        return;

    B9:
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

    private void SetupEventPoint(int point)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B6;
        // cmp w20, #0
        if (ArmCondition.GT) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        TailJumpIndirect(x3);

    B11:
        // cmp w20, #0
        if (ArmCondition.LE) goto B4;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B6;
        CallIndirect(x9);
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

}
