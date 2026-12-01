// Sekai.UI.UIPartsWorldBloomTypeBonusTargetSwitchGroup
namespace Sekai.UI;

class UIPartsWorldBloomTypeBonusTargetSwitchGroup
{
    static UIPartsWorldBloomTypeBonusTargetSwitchGroup()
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

    public UIPartsWorldBloomTypeBonusTargetSwitchGroup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnDestroy()
    {
        TailCall(Sekai.UI.UIPartsWorldBloomTypeBonusTargetSwitchGroup.StopAutoSwitch);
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

    public void Setup(IReadOnlyList<int> bonusCharacterIds)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B7;
        UI.CustomTextMesh.SetWordingText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UI.UIPartsWorldBloomTypeBonusTargetSwitchGroup.SetupCharacterIcons(/* … */);
        if (w0 == 0) goto B6;
        TailCall(Sekai.UI.UIPartsWorldBloomTypeBonusTargetSwitchGroup.StartAutoSwitch);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private bool SetupCharacterIcons(IReadOnlyList<int> bonusCharacterIds)
    {
        // Generated implementations: 4, 520 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x1 == 0) goto B7;

    B3:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 != 0) goto B10;
        goto B105;

    B5:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x1 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B105;

    B10:
        if (x21 == 0) goto B105;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        // cmp w0, w24
        if (ArmCondition.GT) goto B21;
        if (w8 == 0) goto B27;
        if (x22 != 0) goto B31;
        goto B28;

    B21:
        if (x8 == 0) goto B105;
        UnresolvedCall();
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B52;

    B27:
        UnresolvedCall();
        if (x22 != 0) goto B31;

    B28:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B34;
        if (x22 != 0) goto B38;
        goto B35;

    B34:
        UnresolvedCall();
        if (x22 != 0) goto B38;

    B35:
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B41;
        if (x22 != 0) goto B45;
        goto B42;

    B41:
        UnresolvedCall();
        if (x22 != 0) goto B45;

    B42:
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B45:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B105;
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B64;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B65;

    B51:

    B52:
        CallIndirect(x8);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B60;
        if ((w8 & (1UL << 0)) == 0) goto B61;

    B54:
        if (w8 == 0) goto B62;

    B55:
        if ((w8 & (1UL << 0)) != 0) goto B57;

    B56:
        UnresolvedCall();

    B57:
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        CP.LogUtility.LogError(/* … */);
        goto B97;

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B54;

    B61:
        UnresolvedCall();
        if (w8 != 0) goto B55;

    B62:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B56;
        goto B57;

    B64:

    B65:
        CallIndirect(x9);

    B66:
        if (x21 == 0) goto B98;
        if (x9 == 0) goto B71;

    B69:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B72;
        if (ArmCondition.NE) goto B69;

    B71:
        UnresolvedCall();
        goto B73;

    B72:

    B73:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        if (x21 == 0) goto B101;
        if (x9 == 0) goto B79;

    B77:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B80;
        if (ArmCondition.NE) goto B77;

    B79:
        UnresolvedCall();
        goto B81;

    B80:

    B81:
        CallIndirect(x8);
        if (x8 == 0) goto B102;
        // cmp w1, w9
        if (ArmCondition.HS) goto B99;
        if (w8 != 0) goto B85;
        UnresolvedCall();

    B85:
        UnitUtility.GetUnitColor(/* … */);
        if (x22 == 0) goto B100;
        UIPartsCharacterIcon.Setup(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B103;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B66;

    B88:
        if (x21 == 0) goto B96;

    B89:
        if (x9 == 0) goto B93;

    B91:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B94;
        if (ArmCondition.NE) goto B91;

    B93:
        UnresolvedCall();
        goto B95;

    B94:

    B95:
        CallIndirect(x8);

    B96:
        if (x20 != 0) goto B106;

    B97:
        // cmp w19, w24
        return Result();

    B98:
        UnresolvedCall();
        goto B104;

    B99:
        UnresolvedCall();
        goto B104;

    B100:
        UnresolvedCall();
        goto B104;

    B101:
        UnresolvedCall();
        goto B104;

    B102:
        UnresolvedCall();
        goto B104;

    B103:
        UnresolvedCall();

    B104:

    B105:
        UnresolvedCall();

    B106:
        UnresolvedCall();
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;

    B117:
        // cmp w1, #1
        if (ArmCondition.NE) goto B120;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B89;
        goto B96;

    B120:
        UnresolvedCall();
        UnresolvedCall();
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
        UI.UIPartsWorldBloomTypeBonusTargetSwitchGroup.StopAutoSwitch(/* … */);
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
