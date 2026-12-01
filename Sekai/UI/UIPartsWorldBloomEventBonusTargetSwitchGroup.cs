// Sekai.UI.UIPartsWorldBloomEventBonusTargetSwitchGroup
namespace Sekai.UI;

class UIPartsWorldBloomEventBonusTargetSwitchGroup
{
    static UIPartsWorldBloomEventBonusTargetSwitchGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public UIPartsWorldBloomEventBonusTargetSwitchGroup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnDestroy()
    {
        TailCall(Sekai.UI.UIPartsWorldBloomEventBonusTargetSwitchGroup.StopAutoSwitch);
    }

    private void OnDisable()
    {
        TailCall(Sekai.UI.UIPartsWorldBloomEventBonusTargetSwitchGroup.StopAutoSwitch);
    }

    private void OnFinishFadeOut(CanvasGroup fadeOutGroup, CanvasGroup fadeInGroup)
    {
        // Generated implementations: 3, 84 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B10;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B7:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B10:
        UnresolvedCall();
    }

    public void SetActive(bool active)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetOnClickInfoButton(Action action)
    {
        TailCall(Unresolved);
    }

    public void Setup()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UI.UIPartsWorldBloomEventBonusTargetSwitchGroup.SetupUnitIcons(/* … */);
        if (w0 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        TailCall(Sekai.UI.UIPartsWorldBloomEventBonusTargetSwitchGroup.StartAutoSwitch);

    B4:
        return;
    }

    private bool SetupUnitIcons()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B61;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x19 == 0) goto B61;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);
        // cmp w0, w24
        if (ArmCondition.GT) goto B38;
        if (w8 != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (x22 == 0) goto B61;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.LT) goto B23;
        goto B56;

    B22:
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.GE) goto B56;

    B23:
        if (x8 == 0) goto B61;
        // cmp w21, w9
        if (ArmCondition.HS) goto B62;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x23 == 0) goto B61;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B35;
        goto B61;

    B34:
        CallIndirect(x8);
        if (x22 == 0) goto B61;

    B35:
        UI.UIPartsUnitIcon.Setup(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B61;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B15;
        goto B14;

    B38:
        if (x8 == 0) goto B61;
        UnresolvedCall();
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x21 == 0) goto B61;
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        goto B48;

    B47:

    B48:
        CallIndirect(x8);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B57;
        if ((w8 & (1UL << 0)) == 0) goto B58;

    B50:
        if (w8 == 0) goto B59;

    B51:
        if ((w8 & (1UL << 0)) != 0) goto B53;

    B52:
        UnresolvedCall();

    B53:
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        CP.LogUtility.LogError(/* … */);

    B56:
        // cmp w19, w24
        return Result();

    B57:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B50;

    B58:
        UnresolvedCall();
        if (w8 != 0) goto B51;

    B59:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B52;
        goto B53;

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();
    }

    private void StartAutoSwitch()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UI.UIPartsWorldBloomEventBonusTargetSwitchGroup.StopAutoSwitch(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DG.Tweening.DOTween.Sequence(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendCallback(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetLoops<object>(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    private void StopAutoSwitch()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        UnresolvedCall();
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        TailCall(Unresolved);
    }

    private void SwitchDisplay()
    {
        // Generated implementations: 3, 92 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        // cmp w8, #0
        UnresolvedCall();
        // cmp w8, #0
        UnresolvedCall();
        if (x0 == 0) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B7:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B10:
        UnresolvedCall();
    }

}
