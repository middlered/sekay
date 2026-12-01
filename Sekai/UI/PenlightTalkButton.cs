// Sekai.UI.PenlightTalkButton
namespace Sekai.UI;

class PenlightTalkButton
{
    static PenlightTalkButton()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public PenlightTalkButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.UI.Button..ctor);
    }

    public void CloseButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);

    B4:
        if (x0 == 0) goto B18;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x0 == 0) goto B18;
        UnityEngine.Transform.set_localScale(/* … */);
        UI.PenlightTalkButton.SetupCloseButtonSeq(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.ParticleSystem.Stop(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B18:
        UnresolvedCall();
    }

    public void HideButton()
    {
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Transform.set_localScale);

    B4:
        UnresolvedCall();
    }

    public void OnCancel()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        DG.Tweening.TweenExtensions.IsPlaying(/* … */);
        if (w0 != 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        DG.Tweening.TweenExtensions.IsPlaying(/* … */);
        if (w0 == 0) goto B2;

    B5:
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);
        if (x0 == 0) goto B9;

    B6:
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.ParticleSystem.Stop);

    B9:
        UnresolvedCall();
    }

    protected override void OnDestroy()
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.EventSystems.UIBehaviour.OnDestroy(/* … */);
        if (w8 == 0) goto B9;
        if (x21 == 0) goto B10;

    B4:
        if (x20 == 0) goto B13;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (x0 == 0) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B7:
        if (x0 == 0) goto B14;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B4;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B5;

    B13:
        UnresolvedCall();

    B14:
        return;
    }

    private void OnFocus()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        DG.Tweening.TweenExtensions.Restart(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.ParticleSystem.Play(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        return;

    B4:
        UnresolvedCall();
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        if (x0 == 0) goto B6;
        _ = UnityEngine.CanvasGroup.interactable;
        if (w0 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B5;

    B4:
        UnityEngine.UI.Selectable.OnPointerDown(/* … */);
        DG.Tweening.TweenExtensions.Restart(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        if (x0 == 0) goto B7;
        _ = UnityEngine.CanvasGroup.interactable;
        if (w0 == 0) goto B6;
        UnityEngine.UI.Selectable.OnPointerExit(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        CP.NativePlugin.Haptic.Light(/* … */);
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Restart);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        if (x0 == 0) goto B20;
        _ = UnityEngine.CanvasGroup.interactable;
        if (w0 == 0) goto B14;
        UnityEngine.UI.Selectable.OnPointerUp(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B8;
        CallIndirect(x9);

    B8:
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B11:
        UnresolvedCall();

    B23:
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        CP.NativePlugin.Haptic.Light(/* … */);
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);
        DG.Tweening.TweenExtensions.Restart(/* … */);

    B14:
        return;

    B15:
        if (x8 == 0) goto B17;
        CallIndirect(x9);

    B17:
        DG.Tweening.TweenExtensions.Restart(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.ParticleSystem.Play(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B23;

    B20:
        UnresolvedCall();
    }

    private void OnSelect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.ParticleSystem.Stop(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void OpenButton(MasterPenlightColor penlightColor, RectTransform closeRect, RectTransform openRect)
    {
        // Generated implementations: 1, 68 bytes total.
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
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B7:
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B9:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(CP.LogUtility.LogError);

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        goto B12;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B21:
        UnresolvedCall();
        if (x0 == 0) goto B23;
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);

    B23:
        if (x21 == 0) goto B43;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x22 == 0) goto B43;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B43;
        UnityEngine.Transform.set_localScale(/* … */);
        // cmp w8, #0x18
        if (ArmCondition.NE) goto B30;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        goto B31;

    B30:
        _ = MasterPenlightColor.Color;

    B31:
        if (x21 == 0) goto B43;
        CallIndirect(x9);
        if (w8 == 0) goto B35;
        if (x8 != 0) goto B36;
        goto B41;

    B35:
        UnresolvedCall();
        if (x8 == 0) goto B41;

    B36:
        if (w9 != 0) goto B38;
        UnresolvedCall();
        if (x8 == 0) goto B43;

    B38:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B41;
        if (x0 == 0) goto B43;
        AtlasImage.set_SpriteName(/* … */);

    B41:
        UI.PenlightTalkButton.SetupOpenButtonSeq(/* … */);
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);
        if (x0 == 0) goto B43;
        UnityEngine.ParticleSystem.Stop(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        return;

    B43:
        UnresolvedCall();
    }

    private void ReleaseButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        CP.NativePlugin.Haptic.Light(/* … */);
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Restart);

    B4:
        return;
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = UnityEngine.Transform.localScale;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Transform.localScale;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Transform.localScale;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Transform.localScale;
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x0 == 0) goto B21;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        UI.PenlightTalkButton.SetupTweens(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    private void SetupCloseButtonSeq()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        DG.Tweening.DOTween.Sequence(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetAutoKill<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendCallback(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Pause<object>);
    }

    private void SetupOpenButtonSeq()
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DG.Tweening.DOTween.Sequence(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetAutoKill<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendCallback(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.anchoredPosition;
        DG.Tweening.ShortcutExtensions46.DOJumpAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Pause<object>);

    B14:
        UnresolvedCall();
    }

    private void SetupTweens()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DG.Tweening.DOTween.Sequence(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetAutoKill<object>(/* … */);
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.DOTween.Sequence(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetAutoKill<object>(/* … */);
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        DG.Tweening.ShortcutExtensions.DOPunchScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetLoops<object>(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        TailCall(Unresolved);

    B19:
        UnresolvedCall();
    }

    private void Update()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s2
        if (ArmCondition.LT) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        CP.NativePlugin.Haptic.Light(/* … */);
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Restart);

    B6:
        return;
    }

    public RectTransform get_OpenRect()
    {
        return Result();
    }

    private void set_OpenRect(RectTransform value)
    {
        TailCall(Unresolved);
    }

}
