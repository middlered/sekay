// Sekai.UI.TimeEventButton
namespace Sekai.UI;

class TimeEventButton
{
    public TimeEventButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        CallConstructor<UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.UI.Button..ctor);
    }

    public void CloseButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);

    B5:
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        DG.Tweening.TweenExtensions.IsInitialized(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        CallIndirect(x9);

    B12:
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Restart);

    B13:
        return;

    B14:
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
        if (w8 == 0) goto B6;
        if (x21 == 0) goto B7;

    B4:
        if (x20 == 0) goto B10;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B4;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B5;

    B10:
        UnresolvedCall();
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.UI.Selectable.OnPointerDown(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B12;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke(/* … */);
        CP.NativePlugin.Haptic.Light(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        UnityEngine.Transform.set_localScale(/* … */);
        DG.Tweening.TweenExtensions.Restart(/* … */);

    B10:
        return;

    B11:
        DG.Tweening.TweenExtensions.Restart(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        return;

    B12:
        UnresolvedCall();
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        UnityEngine.UI.Selectable.OnPointerExit(/* … */);
        TailCall(Sekai.UI.TimeEventButton.ReleaseButton);
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        UnityEngine.UI.Selectable.OnPointerUp(/* … */);
        TailCall(Sekai.UI.TimeEventButton.ReleaseButton);
    }

    public void OpenButton(TimeEventType timeEvent, string textAssetName = "", bool isPressExecute = false, bool withoutParticles = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);

    B4:
        // cmp w8, #2
        if (ArmCondition.LO) goto B14;
        // cmp w21, #3
        if (ArmCondition.EQ) goto B16;
        // cmp w21, #4
        if (ArmCondition.NE) goto B36;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        AssetBundleNames.GetStampBundleName(/* … */);
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        UnresolvedCall();
        System.String.op_Equality(/* … */);
        // cmp w0, #0
        if (x0 == 0) goto B32;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 != 0) goto B18;
        goto B32;

    B14:
        UnresolvedCall();
        if (x0 != 0) goto B17;
        goto B32;

    B16:
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B17:
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B32;

    B18:
        UnityEngine.Behaviour.set_enabled(/* … */);

    B36:
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        if (x0 == 0) goto B32;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x20 == 0) goto B32;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B32;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        TailCall(DG.Tweening.TweenExtensions.Restart);

    B26:
        if (x0 == 0) goto B32;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x20 == 0) goto B32;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B32;
        UnityEngine.Transform.set_localScale(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        DG.Tweening.TweenExtensions.Restart(/* … */);
        if (x8 == 0) goto B32;
        TailJumpIndirect(x2);

    B32:
        UnresolvedCall();
    }

    private void ReleaseButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x0 == 0) goto B6;
        // fcmp s0, s2
        // fcmp s0, s1
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke(/* … */);
        CP.NativePlugin.Haptic.Light(/* … */);
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);
        DG.Tweening.TweenExtensions.Restart(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void Setup()
    {
        // Generated implementations: 1, 172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x20 == 0) goto B20;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Transform.localScale;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Transform.localScale;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Transform.localScale;
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x0 == 0) goto B20;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        UnresolvedCall();
        UI.TimeEventButton.SetupTweens(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    private void SetupTweens()
    {
        // Generated implementations: 3, 76 bytes total.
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DG.Tweening.DOTween.Sequence(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetAutoKill<object>(/* … */);
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B29;
        _ = UnityEngine.RectTransform.anchoredPosition;
        DG.Tweening.ShortcutExtensions46.DOJumpAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendCallback(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.DOTween.Sequence(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetAutoKill<object>(/* … */);
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);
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
        DG.Tweening.DOTween.Sequence(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetAutoKill<object>(/* … */);
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.TweenSettingsExtensions.InsertCallback(/* … */);
        DG.Tweening.DOTween.Sequence(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetAutoKill<object>(/* … */);
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.DOTween.Sequence(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetAutoKill<object>(/* … */);
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendCallback(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        DG.Tweening.ShortcutExtensions.DOPunchScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetLoops<object>(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        DG.Tweening.ShortcutExtensions.DOPunchScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetLoops<object>(/* … */);
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B29;
        TailCall(Unresolved);

    B29:
        UnresolvedCall();
    }

    private void Update()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s2
        if (ArmCondition.GE) goto B3;

    B2:
        return;

    B3:
        TailCall(Sekai.UI.TimeEventButton.ReleaseButton);
    }

    public OnClickTimeEventButton get_OnClickButton()
    {
        return Result();
    }

}
