// Sekai.GachaBonusItemReceivableDoubleGauge
namespace Sekai;

class GachaBonusItemReceivableDoubleGauge
{
    public GachaBonusItemReceivableDoubleGauge()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private GachaBonusItemReceivableGaugeItem CreateBonusItem(MasterGachaBonusItemReceivableRewardGroup rewardGroup, Transform instantiateRoot, float itemPositionX, bool isSimplified)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 != 0) goto B11;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B9;

    B11:
        GachaBonusItemReceivableGaugeItem.Setup(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        // cmp x8, x1
        if (ArmCondition.NE) goto B10;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        return Result();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    private Tween GetSwitchEnableTween(int prevIndex, int nextIndex, float duration)
    {
        // Generated implementations: 2, 316 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<GachaBonusItemReceivableDoubleGauge.<>c__DisplayClass27_0>(/* … */);
        if (x19 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B6:
        UnresolvedCall();
    }

    private Tween GetSwitchFadeBonusItemTween(int prevIndex, int nextIndex, float duration)
    {
        // Generated implementations: 2, 364 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<GachaBonusItemReceivableDoubleGauge.<>c__DisplayClass26_0>(/* … */);
        if (x19 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B6:
        UnresolvedCall();
    }

    private int GetTargetGaugeIndex(float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #0
        // fcmp s1, s0
        return Result();
    }

    private Tween GetUpdateGaugeValueTween(float startValue, float endValue, float duration)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<GachaBonusItemReceivableDoubleGauge.<>c__DisplayClass25_0>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B6:
        UnresolvedCall();
    }

    private void OnClickGaugeInfo()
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
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.CommonPhaseRewardDetailDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void OnClickSwitch()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<GachaBonusItemReceivableDoubleGauge.<>c__DisplayClass30_0>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        // cmp w8, #0
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.GachaBonusItemReceivableDoubleGauge.SwitchGauge);

    B4:
        UnresolvedCall();
    }

    public void Setup(int gachaId, bool isSimplified = false)
    {
        // Generated implementations: 1, 24 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        MasterDataManager.GetMasterGacha(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B6;
        if (x0 != 0) goto B7;
        goto B44;

    B6:
        if (x0 == 0) goto B44;

    B7:
        MasterDataManager.GetMasterGachaBonusItemReceivableRewardGroups(/* … */);
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        if (x1 != 0) goto B51;
        if (w9 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B51:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        UserDataManager.GetGachaBonusPoint(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B30;
        if (x8 == 0) goto B44;
        if (x9 == 0) goto B45;
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B44;
        if (w9 == 0) goto B45;
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B44;
        // cmp x8, x1
        if (ArmCondition.NE) goto B46;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B44;
        if ((w8 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();

    B54:
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        // cmp w8, #0
        // fcmp s0, s1
        if ((w8 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();

    B58:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        // fcmp s0, s1
        // cmp w8, #2
        if (ArmCondition.NE) goto B60;
        GachaBonusItemReceivableDoubleGauge.SetupInnerGauge(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B30:
        if (x19 == 0) goto B44;
        // cmp w8, #1
        if (ArmCondition.LT) goto B39;

    B33:
        if (x0 == 0) goto B44;
        GachaBonusItemReceivableInnerGauge.Empty(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B33;
        goto B39;

    B60:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnityEngine.Debug.LogError(/* … */);

    B39:
        return;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
    }

    public void SetupAnimation(int gachaId, int spinCount, float delay, bool isOnce)
    {
        // Generated implementations: 2, 364 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B65;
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

    B65:
        UnresolvedCall();
        CallConstructor<GachaBonusItemReceivableDoubleGauge.<>c__DisplayClass17_0>(/* … */);
        if (x21 == 0) goto B50;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        UserDataManager.GetGachaBonusPoint(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B55;
        UnresolvedCall();

    B55:
        if (x0 == 0) goto B50;
        UserDataManager.TryGetTemporaryCache<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<GachaBonusItemReceivableDoubleGauge.<>c__DisplayClass17_1>(/* … */);
        if (x0 == 0) goto B50;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B50;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x8 == 0) goto B50;
        UnresolvedCall();
        if (x19 == 0) goto B50;
        UnresolvedCall();
        GachaBonusItemReceivableDoubleGauge.UpdateGaugeView(/* … */);
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();

    B59:
        if (w9 != 0) goto B61;
        UnresolvedCall();

    B61:
        // cmp w9, #0
        // fcmp s1, s0
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        // cmp w8, #0
        // fcmp s1, s0
        // cmp w24, w25
        if (ArmCondition.NE) goto B37;
        GachaBonusItemReceivableDoubleGauge.GetUpdateGaugeValueTween(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        goto B44;

    B21:
        if (x19 == 0) goto B50;
        // cmp w8, #1
        if (ArmCondition.LT) goto B49;

    B24:
        if (x0 == 0) goto B50;
        GachaBonusItemReceivableInnerGauge.Empty(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B24;
        goto B49;

    B27:
        if (x8 == 0) goto B50;
        UnresolvedCall();
        GachaBonusItemReceivableDoubleGauge.UpdateGaugeView(/* … */);
        goto B49;

    B37:
        if (x8 == 0) goto B50;
        // cmp w24, w9
        if (ArmCondition.HS) goto B51;
        // cmp w25, w9
        if (ArmCondition.HS) goto B51;
        if (x9 == 0) goto B50;
        if (x27 == 0) goto B50;
        GachaBonusItemReceivableDoubleGauge.GetUpdateGaugeValueTween(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        GachaBonusItemReceivableInnerGauge.GetGaugePositionTween(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x26 == 0) goto B50;
        GachaBonusItemReceivableInnerGauge.GetGaugePositionTween(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        GachaBonusItemReceivableDoubleGauge.GetSwitchEnableTween(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        GachaBonusItemReceivableDoubleGauge.GetSwitchFadeBonusItemTween(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        GachaBonusItemReceivableDoubleGauge.GetUpdateGaugeValueTween(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);

    B44:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        SoundManager.PlaySE(/* … */);
        if (x23 == 0) goto B50;
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        // fcmp s0, s1
        // fcmp s0, s2
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CP.SystemUtility.DelayCall(/* … */);

    B49:
        return;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
    }

    private void SetupBonusItems(int index, MasterGachaBonusItemReceivableRewardGroup[] targetRewardGroups, bool enable, bool isSimplified)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B12;
        if (x9 == 0) goto B12;
        // cmp w8, w23
        if (ArmCondition.LS) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        if (x23 == 0) goto B12;

    B8:
        _ = UnityEngine.Component.transform;
        GachaBonusItemReceivableDoubleGauge.CreateBonusItem(/* … */);
        if (x24 == 0) goto B12;
        UnresolvedCall();
        // cmp x26, x8
        if (ArmCondition.LT) goto B8;

    B10:
        if (x23 == 0) goto B12;
        // cmp w19, #0
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    private void SetupInnerGauge(bool isSimplified)
    {
        // Generated implementations: 1, 60 bytes total.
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
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:
        UnityEngine.Object.Destroy(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x21 == 0) goto B32;
        UnresolvedCall();
        if (w0 == 0) goto B19;
        // cmp w2, #1
        if (ArmCondition.LT) goto B45;
        System.Array.Clear(/* … */);
        goto B45;

    B19:

    B45:
        UnresolvedCall();
        CallConstructor<GachaBonusItemReceivableDoubleGauge.<>c__DisplayClass19_0>(/* … */);
        if (x8 == 0) goto B32;
        if (w9 == 0) goto B33;
        if (x21 == 0) goto B32;
        // fcmp s0, s1
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B32;
        if (x22 == 0) goto B32;
        // cmp w9, #0
        GachaBonusItemReceivableInnerGauge.Setup(/* … */);
        GachaBonusItemReceivableDoubleGauge.SetupBonusItems(/* … */);
        UnresolvedCall();
        CallConstructor<GachaBonusItemReceivableDoubleGauge.<>c__DisplayClass19_0>(/* … */);
        if (x8 == 0) goto B32;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B33;
        if (x21 == 0) goto B32;
        // fcmp s0, s1
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B32;
        if (x22 == 0) goto B32;
        // cmp w9, #1
        GachaBonusItemReceivableInnerGauge.Setup(/* … */);
        GachaBonusItemReceivableDoubleGauge.SetupBonusItems(/* … */);
        return;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        goto B41;
        goto B41;
        goto B41;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void StopAnimation(bool complete = false)
    {
        if (x8 == 0) goto B7;
        // cmp w9, #1
        if (ArmCondition.NE) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B7:
        TailCall(Unresolved);
    }

    private void SwitchGauge(int prevIndex, int nextIndex, bool immediate = false, Action onComplete)
    {
        // Generated implementations: 1, 108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<GachaBonusItemReceivableDoubleGauge.<>c__DisplayClass24_0>(/* … */);
        if (x22 == 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        if (w23 == 0) goto B25;
        if (x8 == 0) goto B39;
        // cmp w9, w21
        if (ArmCondition.LS) goto B40;
        if (x0 == 0) goto B39;
        GachaBonusItemReceivableInnerGauge.SetEnable(/* … */);
        if (x8 == 0) goto B39;
        // cmp w9, w20
        if (ArmCondition.LS) goto B40;
        if (x0 == 0) goto B39;
        GachaBonusItemReceivableInnerGauge.SetEnable(/* … */);
        if (x8 == 0) goto B39;
        // cmp w9, w21
        if (ArmCondition.LS) goto B40;
        if (x0 == 0) goto B39;
        GachaBonusItemReceivableInnerGauge.SetAnchorPosition(/* … */);
        if (x8 == 0) goto B39;
        // cmp w9, w20
        if (ArmCondition.LS) goto B40;
        if (x0 == 0) goto B39;
        GachaBonusItemReceivableInnerGauge.SetAnchorPosition(/* … */);
        if (x8 == 0) goto B39;
        // cmp w9, w21
        if (ArmCondition.LS) goto B40;
        if (x0 == 0) goto B39;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x8 == 0) goto B39;
        // cmp w9, w20
        if (ArmCondition.LS) goto B40;
        if (x0 == 0) goto B39;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B25:
        if (x0 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B28:
        UnresolvedCall();
        if (x0 == 0) goto B39;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B39;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B39;
        // cmp w9, w21
        if (ArmCondition.LS) goto B40;
        if (x0 == 0) goto B39;
        GachaBonusItemReceivableInnerGauge.GetGaugePositionTween(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x8 == 0) goto B39;
        // cmp w9, w20
        if (ArmCondition.LS) goto B40;
        if (x0 == 0) goto B39;
        GachaBonusItemReceivableInnerGauge.GetGaugePositionTween(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        GachaBonusItemReceivableDoubleGauge.GetSwitchEnableTween(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        GachaBonusItemReceivableDoubleGauge.GetSwitchFadeBonusItemTween(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
    }

    private void UpdateGaugeValue(float value)
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        GachaBonusItemReceivableInnerGauge.UpdateGauge(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void UpdateGaugeView(float value)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<GachaBonusItemReceivableDoubleGauge.<>c__DisplayClass22_0>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        // cmp w8, #0
        // fcmp s1, s0
        if (x21 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B8:
        if (x0 == 0) goto B15;
        GachaBonusItemReceivableInnerGauge.UpdateGauge(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B8;
        goto B14;

    B13:

    B14:
        // cmp w9, #2
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.GachaBonusItemReceivableDoubleGauge.SwitchGauge);

    B15:
        UnresolvedCall();
    }

}
