// Sekai.Mysekai.MysekaiDeliveryGaugeContents
namespace Sekai.Mysekai;

class MysekaiDeliveryGaugeContents
{
    public MysekaiDeliveryGaugeContents()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        if (x0 == 0) goto B6;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B6:
        return;
    }

    public void HideAddDeliveryText()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.Hide);

    B5:
        UnresolvedCall();
    }

    public void SetActive(bool isActive)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void SetActiveMemberBonusBalloon(bool isActive)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void Setup(float currentGaugeFill, int remainingPoint, int memberBonus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        if (x0 == 0) goto B8;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B8:
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        Mysekai.MysekaiDeliveryGaugeContents.UpdateMemberBonusAmount(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B16;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B12:
        if (w8 == 0) goto B17;
        UnresolvedCall();
        if (x21 == 0) goto B16;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B16;
        UI.CustomTextMesh.Hide(/* … */);
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupFill(float fillAmount)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public void UpdateAddedDeliveryPoint(int startPoint, int endPoint, float animationTime)
    {
        // Generated implementations: 3, 288 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B14;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B6:
        if (w8 == 0) goto B15;
        UnresolvedCall();
        if (x22 == 0) goto B14;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B10;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B10:
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.Show(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnUpdate<object>(/* … */);
        UnresolvedCall();
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateFill(float endValue, float animationTime)
    {
        // Generated implementations: 3, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        // fcmp s0, s1
        // fcmp s0, s1
        // fcmp s1, s0
        if (ArmCondition.PL) goto B6;
        return;

    B6:
        if (x0 == 0) goto B30;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B29:
        if (w8 == 0) goto B31;

    B13:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B25;
        _ = UIPartsGauge.Progress;
        // fcmp s0, s9
        if (ArmCondition.LE) goto B21;
        if (x0 == 0) goto B25;
        _ = UIPartsGauge.Progress;
        // fcmp s0, s1
        // fcmp s0, #0.0
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B25;
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);

    B21:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B25;
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.Append);

    B30:
        if (w8 != 0) goto B13;

    B31:
        UnresolvedCall();
        goto B13;

    B25:
        UnresolvedCall();
    }

    private void UpdateMemberBonusAmount(int amount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w22, #0
        if (ArmCondition.LE) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B16;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B6:
        if (w8 == 0) goto B17;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.GetFormat(/* … */);
        if (x20 == 0) goto B16;
        UIPartsBalloon.set_MessageText(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B13:
        if (x20 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.GameObject.SetActive);

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateRemainingPoint(int startPoint, int endPoint, float animationTime)
    {
        // Generated implementations: 3, 288 bytes total.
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
        if (x21 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnUpdate<object>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

}
